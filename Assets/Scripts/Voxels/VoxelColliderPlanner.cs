using System.Collections.Generic;
using UnityEngine;

namespace Aviao.Voxels
{
    /// <summary>
    /// Decide quais BoxColliders uma parte do aviao precisa. Em vez de um colisor por voxel (milhares),
    /// comeca com UMA caixa em volta da parte e vai dividindo ao meio a caixa mais "vazia"
    /// ate ficar justa ou chegar no limite de caixas. Funcao pura (nao usa a Unity).
    /// </summary>
    public static class VoxelColliderPlanner
    {
        /// <summary>Caixa em coordenadas de voxel; Lo e Hi sao INCLUSIVOS.</summary>
        public struct Box
        {
            public Vector3Int Lo, Hi;
            public int Count; // quantos voxels estao dentro
            public long Volume { get { return (long)(Hi.x - Lo.x + 1) * (Hi.y - Lo.y + 1) * (Hi.z - Lo.z + 1); } }
            public long Waste { get { return Volume - Count; } }
        }

        /// <param name="maxBoxes">No maximo quantas caixas.</param>
        /// <param name="goodFill">Parar de dividir quando a caixa estiver pelo menos tao cheia (0..1).</param>
        public static List<Box> Plan(IList<Vector3Int> positions, int maxBoxes, float goodFill = 0.7f)
        {
            var result = new List<Box>();
            if (positions.Count == 0) return result;

            var groups = new List<List<Vector3Int>> { new List<Vector3Int>(positions) };
            var done = new List<bool> { false };

            while (groups.Count < maxBoxes)
            {
                // escolhe o grupo com mais espaco vazio que ainda pode ser dividido
                int best = -1; long bestWaste = 0;
                for (int i = 0; i < groups.Count; i++)
                {
                    if (done[i]) continue;
                    Box b = Tight(groups[i]);
                    if ((float)b.Count / b.Volume >= goodFill) { done[i] = true; continue; }
                    if (b.Waste > bestWaste) { bestWaste = b.Waste; best = i; }
                }
                if (best < 0) break;

                int axis, cut;
                if (!BestCut(groups[best], out axis, out cut)) { done[best] = true; continue; }

                var a = new List<Vector3Int>();
                var c = new List<Vector3Int>();
                foreach (var p in groups[best]) (p[axis] < cut ? a : c).Add(p);
                groups[best] = a; done[best] = false;
                groups.Add(c); done.Add(false);
            }

            foreach (var g in groups) result.Add(Tight(g));
            return result;
        }

        /// <summary>
        /// Acha o melhor corte: testa todos os planos em X, Y e Z e escolhe o que deixa as duas metades
        /// com o MENOR volume total de caixa. false se nenhum corte melhora (ou nao ha como cortar).
        /// </summary>
        static bool BestCut(List<Vector3Int> g, out int bestAxis, out int bestCutAt)
        {
            bestAxis = 0; bestCutAt = 0;
            Box whole = Tight(g);
            long bestCost = whole.Volume;
            bool found = false;
            for (int axis = 0; axis < 3; axis++)
            {
                int lo = whole.Lo[axis], n = whole.Hi[axis] - lo + 1;
                if (n < 2) continue;
                // limites justos de cada "fatia" perpendicular ao eixo
                var sLo = new Vector3Int[n]; var sHi = new Vector3Int[n]; var sCount = new int[n];
                foreach (var p in g)
                {
                    int i = p[axis] - lo;
                    if (sCount[i] == 0) { sLo[i] = p; sHi[i] = p; }
                    else { sLo[i] = Vector3Int.Min(sLo[i], p); sHi[i] = Vector3Int.Max(sHi[i], p); }
                    sCount[i]++;
                }
                // volume acumulado da esquerda (fatias 0..i) e da direita (i..n-1)
                var left = new long[n]; var right = new long[n];
                bool has = false; Vector3Int l0 = default(Vector3Int), h0 = default(Vector3Int);
                for (int i = 0; i < n; i++)
                {
                    if (sCount[i] > 0) { if (!has) { l0 = sLo[i]; h0 = sHi[i]; has = true; } else { l0 = Vector3Int.Min(l0, sLo[i]); h0 = Vector3Int.Max(h0, sHi[i]); } }
                    left[i] = has ? Vol(l0, h0) : 0;
                }
                has = false;
                for (int i = n - 1; i >= 0; i--)
                {
                    if (sCount[i] > 0) { if (!has) { l0 = sLo[i]; h0 = sHi[i]; has = true; } else { l0 = Vector3Int.Min(l0, sLo[i]); h0 = Vector3Int.Max(h0, sHi[i]); } }
                    right[i] = has ? Vol(l0, h0) : 0;
                }
                for (int cut = 1; cut < n; cut++) // esquerda = fatias < cut
                {
                    long cost = left[cut - 1] + right[cut];
                    if (left[cut - 1] == 0 || right[cut] == 0) continue;
                    if (cost < bestCost) { bestCost = cost; bestAxis = axis; bestCutAt = lo + cut; found = true; }
                }
            }
            return found;
        }

        static long Vol(Vector3Int lo, Vector3Int hi)
        {
            return (long)(hi.x - lo.x + 1) * (hi.y - lo.y + 1) * (hi.z - lo.z + 1);
        }

        static Box Tight(List<Vector3Int> g)
        {
            Vector3Int lo = g[0], hi = g[0];
            for (int i = 1; i < g.Count; i++) { lo = Vector3Int.Min(lo, g[i]); hi = Vector3Int.Max(hi, g[i]); }
            return new Box { Lo = lo, Hi = hi, Count = g.Count };
        }
    }
}
