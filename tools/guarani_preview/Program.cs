// Programinha de linha de comando que roda o gerador de voxels do Guarani FORA da Unity.
// Serve para: contar voxels/triangulos/colliders e despejar os voxels num arquivo de texto,
// que o script tools/guarani_preview.py transforma em imagens PNG de previa e em um arquivo .vox.
// Uso (feito pelo guarani_preview.py): Harness.exe <arquivo-de-saida.txt>
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using Aviao.Voxels;

static class Harness
{
    static int Main(string[] args)
    {
        string outPath = args.Length > 0 ? args[0] : "guarani_voxels.txt";
        VoxelModel m = GuaraniVoxelGenerator.Generate();

        var sb = new StringBuilder();
        sb.AppendLine("# x y z r g b parte  (voxel de " + GuaraniVoxelGenerator.VoxelSize + " m)");
        foreach (var v in m.Voxels)
            sb.AppendLine(v.Position.x + " " + v.Position.y + " " + v.Position.z + " " + v.Color.r + " " + v.Color.g + " " + v.Color.b + " " + v.PartName);
        File.WriteAllText(outPath, sb.ToString());

        string[] parts = { "Fuselage", "WingLeft", "WingRight", "Tail", "Engine", "GearFront", "GearLeft", "GearRight", "Propeller" };
        int[] maxBoxes = { 5, 8, 8, 5, 3, 2, 3, 3, 0 }; // igual ao MaxBoxes de GuaraniModelFactory
        int totalTris = 0, totalBoxes = 0, totalNaive = 0, bad = 0;
        Console.WriteLine("Voxels totais: " + m.Count);
        for (int i = 0; i < parts.Length; i++)
        {
            List<VoxelModel.Voxel> vox = m.GetPart(parts[i]);
            if (vox.Count == 0) { Console.WriteLine(parts[i] + ": VAZIA"); continue; }
            var pos = new List<Vector3Int>(); var col = new List<int>();
            var set = new HashSet<Vector3Int>();
            var dict = new Dictionary<uint, int>();
            foreach (var v in vox)
            {
                pos.Add(v.Position); set.Add(v.Position);
                uint k = ((uint)v.Color.r << 16) | ((uint)v.Color.g << 8) | v.Color.b;
                if (!dict.TryGetValue(k, out int ci)) { ci = dict.Count; dict[k] = ci; }
                col.Add(ci);
            }
            int naive = 0;
            Vector3Int[] n = { new Vector3Int(1,0,0), new Vector3Int(-1,0,0), new Vector3Int(0,1,0), new Vector3Int(0,-1,0), new Vector3Int(0,0,1), new Vector3Int(0,0,-1) };
            foreach (var p in pos) foreach (var d in n) if (!set.Contains(p + d)) naive++;
            var quads = VoxelMeshBuilder.GreedyQuads(pos, col);
            // conferencia exata: a area dos retangulos tem que ser igual ao numero de faces expostas
            long area = 0; foreach (var q in quads) area += (long)q.W * q.H;
            if (area != naive) { Console.WriteLine("ERRO de malha em " + parts[i] + ": area " + area + " != faces " + naive); bad++; }
            int boxes = 0;
            if (maxBoxes[i] > 0)
            {
                var planned = VoxelColliderPlanner.Plan(pos, maxBoxes[i]);
                boxes = planned.Count;
                foreach (var b in planned)
                    Console.WriteLine("    caixa " + parts[i] + ": " + ((b.Hi.x - b.Lo.x + 1) * 0.08f).ToString("0.00") + " x " + ((b.Hi.y - b.Lo.y + 1) * 0.08f).ToString("0.00") + " x " + ((b.Hi.z - b.Lo.z + 1) * 0.08f).ToString("0.00") + " m, cheia " + (100f * b.Count / b.Volume).ToString("0") + "%");
            }
            Console.WriteLine(parts[i].PadRight(10) + " voxels " + vox.Count.ToString().PadLeft(6) + "  faces(simples) " + naive.ToString().PadLeft(6) + "  retangulos " + quads.Count.ToString().PadLeft(5) + "  triangulos " + (quads.Count * 2).ToString().PadLeft(6) + "  colliders " + boxes);
            totalTris += quads.Count * 2; totalBoxes += boxes; totalNaive += naive;
        }
        Console.WriteLine("TOTAL triangulos (malha gulosa): " + totalTris + "   (sem juntar faces seriam " + totalNaive * 2 + ")");
        Console.WriteLine("TOTAL BoxColliders: " + totalBoxes);
        Console.WriteLine(bad == 0 ? "MALHA GULOSA: area dos retangulos = faces expostas (OK)" : "MALHA GULOSA: FALHOU");
        return bad == 0 ? 0 : 2;
    }
}
