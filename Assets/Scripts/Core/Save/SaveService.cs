using System;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

namespace Aviao.Save
{
    /// <summary>De onde os dados foram carregados.</summary>
    public enum LoadSource
    {
        /// <summary>Arquivo principal valido.</summary>
        Main,
        /// <summary>Principal ausente/corrompido; recuperado da copia de seguranca (.bak).</summary>
        Backup,
        /// <summary>Nada utilizavel: dados novos (padrao).</summary>
        NewData
    }

    /// <summary>Envelope gravado no disco: versao do envelope + checksum SHA-256 do conteudo + conteudo (JSON).</summary>
    [Serializable]
    class SaveEnvelope
    {
        public int envelopeVersion = 1;
        public string checksum = "";
        public string payload = "";
    }

    /// <summary>
    /// Salvamento seguro (RNF-11), em C# puro:
    ///  - grava em arquivo temporario, confere, e so entao troca o arquivo definitivo;
    ///  - guarda copia de seguranca (.bak) do ultimo arquivo valido;
    ///  - checksum SHA-256 detecta arquivo corrompido; se o principal falhar, usa o .bak;
    ///  - se tudo falhar, abre com dados novos, sem travar nem lancar excecao.
    /// Nao salva nenhum dado pessoal.
    /// </summary>
    public class SaveService
    {
        readonly IFileStore _store;
        readonly string _mainPath;
        readonly string _tempPath;
        readonly string _backupPath;

        /// <summary>Dados atuais em memoria.</summary>
        public SaveData Data { get; private set; } = new SaveData();
        /// <summary>De onde veio o ultimo Load().</summary>
        public LoadSource LastLoadSource { get; private set; } = LoadSource.NewData;
        /// <summary>
        /// Motivo da ultima gravacao que falhou (so o tipo do erro, ex.: "IOException"; sem caminho,
        /// que contem o nome do usuario do Windows). Vazio = a ultima gravacao deu certo.
        /// </summary>
        public string LastSaveError { get; private set; } = "";

        /// <param name="store">Acesso a arquivos (disco ou memoria).</param>
        /// <param name="mainPath">Caminho do arquivo principal, ex.: ".../save.json".</param>
        public SaveService(IFileStore store, string mainPath)
        {
            if (store == null) throw new ArgumentNullException("store");
            if (string.IsNullOrEmpty(mainPath)) throw new ArgumentException("caminho vazio", "mainPath");
            _store = store;
            _mainPath = mainPath;
            _tempPath = mainPath + ".tmp";
            _backupPath = mainPath + ".bak";
        }

        /// <summary>Carrega o save. Nunca lanca excecao: no pior caso, devolve dados novos.</summary>
        public SaveData Load()
        {
            SaveData data;
            if (TryRead(_mainPath, out data)) LastLoadSource = LoadSource.Main;
            else if (TryRead(_backupPath, out data)) LastLoadSource = LoadSource.Backup;
            else { data = new SaveData(); LastLoadSource = LoadSource.NewData; }
            Data = data;
            return Data;
        }

        /// <summary>
        /// Grava o save de forma segura. Devolve false se falhar (o arquivo anterior fica intacto).
        /// </summary>
        public bool Save()
        {
            LastSaveError = "";
            try
            {
                Data.version = SaveData.CurrentVersion;
                Data.Sanitize();
                string text = Serialize(Data);

                _store.WriteAllText(_tempPath, text);
                SaveData check;
                if (!TryRead(_tempPath, out check)) { SafeDelete(_tempPath); LastSaveError = "VerifyFailed"; return false; }

                // So guarda copia do principal se ele estiver valido (nao estraga um .bak bom).
                SaveData current;
                if (_store.Exists(_mainPath) && TryRead(_mainPath, out current))
                    _store.Copy(_mainPath, _backupPath);

                _store.Replace(_tempPath, _mainPath);
                return true;
            }
            catch (Exception e)
            {
                LastSaveError = e.GetType().Name;
                SafeDelete(_tempPath);
                return false;
            }
        }

        /// <summary>
        /// Registra o resultado de uma fase e salva, mas so se for melhor que o anterior.
        /// Devolve true se era um novo recorde (nota ou estrelas), mesmo que a gravacao no disco
        /// falhe; nesse caso <see cref="LastSaveError"/> diz o motivo.
        /// </summary>
        public bool RecordResult(string missionId, int score, int stars)
        {
            if (!Data.RecordResult(missionId, score, stars)) return false;
            Save();
            return true;
        }

        // ---------- interno ----------

        static string Serialize(SaveData data)
        {
            string payload = JsonUtility.ToJson(data);
            var env = new SaveEnvelope { checksum = Sha256Hex(payload), payload = payload };
            return JsonUtility.ToJson(env);
        }

        bool TryRead(string path, out SaveData data)
        {
            data = null;
            try
            {
                if (!_store.Exists(path)) return false;
                string text = _store.ReadAllText(path);
                if (string.IsNullOrEmpty(text)) return false;
                SaveEnvelope env = JsonUtility.FromJson<SaveEnvelope>(text);
                if (env == null || string.IsNullOrEmpty(env.payload)) return false;
                if (!string.Equals(env.checksum, Sha256Hex(env.payload), StringComparison.OrdinalIgnoreCase)) return false;
                SaveData parsed = JsonUtility.FromJson<SaveData>(env.payload);
                if (parsed == null) return false;
                SaveMigrator.Migrate(parsed);
                parsed.Sanitize();
                data = parsed;
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        void SafeDelete(string path)
        {
            try { _store.Delete(path); } catch (Exception) { }
        }

        /// <summary>SHA-256 do texto, em hexadecimal minusculo.</summary>
        public static string Sha256Hex(string text)
        {
            using (var sha = SHA256.Create())
            {
                byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(text));
                var sb = new StringBuilder(hash.Length * 2);
                for (int i = 0; i < hash.Length; i++) sb.Append(hash[i].ToString("x2"));
                return sb.ToString();
            }
        }
    }
}
