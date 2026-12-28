using System.Collections.Generic;
using UnityEngine;

namespace Aviao.Voxels
{
    /// <summary>
    /// Dados puros de um modelo em voxel: tamanho do voxel (m) e lista de voxels
    /// (posicao inteira, cor e nome da parte). O voxel (x,y,z) ocupa o cubo
    /// [x*size, (x+1)*size] em cada eixo (origem no canto do voxel).
    /// </summary>
    public class VoxelModel
    {
        public struct Voxel
        {
            public Vector3Int Position;
            public Color32 Color;
            public string PartName;
        }

        public float VoxelSize;
        public readonly List<Voxel> Voxels = new List<Voxel>();
        private readonly Dictionary<Vector3Int, int> _index = new Dictionary<Vector3Int, int>();

        public VoxelModel(float voxelSize = 0.12f) { VoxelSize = voxelSize; }

        public int Count => Voxels.Count;

        /// <summary>Coloca um voxel (substitui se ja existir na posicao).</summary>
        public void Set(int x, int y, int z, Color32 color, string partName)
        {
            var p = new Vector3Int(x, y, z);
            var v = new Voxel { Position = p, Color = color, PartName = partName };
            if (_index.TryGetValue(p, out int i)) Voxels[i] = v;
            else { _index[p] = Voxels.Count; Voxels.Add(v); }
        }

        public void SetIfEmpty(int x, int y, int z, Color32 color, string partName)
        {
            if (!_index.ContainsKey(new Vector3Int(x, y, z))) Set(x, y, z, color, partName);
        }

        public bool Has(int x, int y, int z) => _index.ContainsKey(new Vector3Int(x, y, z));

        /// <summary>Le o voxel de uma posicao (false se estiver vazia).</summary>
        public bool TryGet(int x, int y, int z, out Voxel voxel)
        {
            if (_index.TryGetValue(new Vector3Int(x, y, z), out int i)) { voxel = Voxels[i]; return true; }
            voxel = default(Voxel);
            return false;
        }

        /// <summary>Apaga o voxel de uma posicao (usado para abrir janelas e entradas de ar). A ordem da lista pode mudar.</summary>
        public bool Remove(int x, int y, int z)
        {
            var p = new Vector3Int(x, y, z);
            if (!_index.TryGetValue(p, out int i)) return false;
            int last = Voxels.Count - 1;
            if (i != last)
            {
                Voxels[i] = Voxels[last];
                _index[Voxels[i].Position] = i;
            }
            Voxels.RemoveAt(last);
            _index.Remove(p);
            return true;
        }

        /// <summary>Voxels de uma parte.</summary>
        public List<Voxel> GetPart(string partName)
        {
            var list = new List<Voxel>();
            foreach (var v in Voxels) if (v.PartName == partName) list.Add(v);
            return list;
        }

        /// <summary>Cria uma textura de paleta 1 linha (filtro Point) com as cores distintas do modelo.</summary>
        public static Texture2D CreatePaletteTexture(IEnumerable<Color32> colors)
        {
            var distinct = new List<Color32>();
            var seen = new HashSet<uint>();
            foreach (var c in colors) if (seen.Add(Pack(c))) distinct.Add(c);
            if (distinct.Count == 0) distinct.Add(new Color32(255, 255, 255, 255));
            var tex = new Texture2D(distinct.Count, 1, TextureFormat.RGBA32, false, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
                name = "VoxelPalette"
            };
            tex.SetPixels32(distinct.ToArray());
            tex.Apply(false, false);
            return tex;
        }

        public Texture2D CreatePaletteTexture()
        {
            var cols = new List<Color32>(Voxels.Count > 0 ? 16 : 1);
            foreach (var v in Voxels) cols.Add(v.Color);
            return CreatePaletteTexture(cols);
        }

        internal static uint Pack(Color32 c) => ((uint)c.r << 24) | ((uint)c.g << 16) | ((uint)c.b << 8) | c.a;
    }
}
