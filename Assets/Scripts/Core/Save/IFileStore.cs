using System.IO;

namespace Aviao.Save
{
    /// <summary>
    /// Acesso a arquivos por interface: o jogo usa o disco de verdade (<see cref="DiskFileStore"/>)
    /// e os testes usam uma versao em memoria.
    /// </summary>
    public interface IFileStore
    {
        bool Exists(string path);
        /// <summary>Le o arquivo todo. Pode lancar excecao se nao existir.</summary>
        string ReadAllText(string path);
        /// <summary>Cria ou sobrescreve o arquivo (cria a pasta se preciso).</summary>
        void WriteAllText(string path, string text);
        /// <summary>Copia src para dst, sobrescrevendo dst.</summary>
        void Copy(string src, string dst);
        /// <summary>Move src para dst, substituindo dst se existir (troca atomica no disco).</summary>
        void Replace(string src, string dst);
        /// <summary>Apaga se existir.</summary>
        void Delete(string path);
    }

    /// <summary>Implementacao com o disco (System.IO). O caminho vem de quem usa (camada Unity).</summary>
    public class DiskFileStore : IFileStore
    {
        public bool Exists(string path) { return File.Exists(path); }
        public string ReadAllText(string path) { return File.ReadAllText(path); }

        public void WriteAllText(string path, string text)
        {
            string dir = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
            File.WriteAllText(path, text);
        }

        public void Copy(string src, string dst) { File.Copy(src, dst, true); }

        public void Replace(string src, string dst)
        {
            if (File.Exists(dst)) File.Replace(src, dst, null);
            else File.Move(src, dst);
        }

        public void Delete(string path)
        {
            if (File.Exists(path)) File.Delete(path);
        }
    }
}
