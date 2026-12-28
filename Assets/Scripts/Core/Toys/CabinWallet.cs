using System.Collections.Generic;

namespace Aviao.Toys
{
    public struct CabinItem
    {
        public readonly string Id, Name, Detail;
        public readonly int Price;
        public CabinItem(string id, string name, string detail, int price) { Id = id; Name = name; Detail = detail; Price = price; }
    }

    /// <summary>Lojinha da cabine: pontos ganhos em pousos, itens comprados e itens em uso. So pontos do jogo.</summary>
    public class CabinWallet
    {
        public static readonly CabinItem[] Catalog =
        {
            new CabinItem("cachorro", "Cachorrinho cabeçudo", "A cabeça balança", 0),
            new CabinItem("havaiana", "Boneca havaiana", "Rebola com o avião", 8000),
            new CabinItem("piloto", "Pilotinho cabeçudo", "Cabeça grande de capitão", 12000),
            new CabinItem("pinheiro", "Pinheirinho", "Pendurado no para-brisa (2D)", 3000),
            new CabinItem("foto", "Foto de viagem", "Presa no painel (2D)", 2000),
        };

        public int Points { get; private set; }
        readonly HashSet<string> _owned = new HashSet<string>();
        readonly HashSet<string> _equipped = new HashSet<string>();

        /// <summary>equipped == null significa "primeira vez": o cachorrinho ja vem colocado.</summary>
        public CabinWallet(int points = 0, string owned = null, string equipped = null)
        {
            Points = points < 0 ? 0 : points;
            foreach (var item in Catalog) if (item.Price == 0) _owned.Add(item.Id);
            foreach (var id in Split(owned)) _owned.Add(id);
            if (equipped == null) _equipped.Add("cachorro");
            foreach (var id in Split(equipped)) if (_owned.Contains(id)) _equipped.Add(id);
        }

        static string[] Split(string s) { return string.IsNullOrEmpty(s) ? new string[0] : s.Split(','); }

        public string OwnedText { get { return string.Join(",", _owned); } }
        public string EquippedText { get { return string.Join(",", _equipped); } }
        public bool Owns(string id) { return _owned.Contains(id); }
        public bool IsEquipped(string id) { return _equipped.Contains(id); }
        public void Earn(int points) { if (points > 0) Points += points; }

        /// <summary>Compra (e ja coloca) ou, se ja for seu, coloca/tira. Falso se faltam pontos.</summary>
        public bool Select(CabinItem item)
        {
            if (!_owned.Contains(item.Id))
            {
                if (Points < item.Price) return false;
                Points -= item.Price;
                _owned.Add(item.Id);
                _equipped.Add(item.Id);
                return true;
            }
            if (!_equipped.Remove(item.Id)) _equipped.Add(item.Id);
            return true;
        }
    }
}
