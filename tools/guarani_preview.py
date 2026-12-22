"""Gera as imagens de previa e o arquivo .vox do Guarani G-180, SEM abrir a Unity.

Como funciona (em 3 passos):
  1. Compila o gerador de voxels (os mesmos .cs que a Unity usa) junto com tools/guarani_preview/Program.cs
     usando o compilador que vem com a Unity.
  2. Roda o programinha, que conta triangulos/colliders e despeja os voxels num arquivo de texto.
  3. Desenha as imagens (PNG) com Python + Pillow e escreve o arquivo .vox (MagicaVoxel).

Uso (na pasta do projeto):   python tools/guarani_preview.py
Saida: Assets/Art/Voxels/Avioes/Guarani/  (previa-*.png e guarani-gerado.vox)
Precisa de: Unity 6000.7 instalada (ajuste UNITY_EDITOR_DATA se estiver em outro lugar), .NET 8 e Pillow.
"""
import math
import os
import shutil
import subprocess
import sys
import tempfile

from PIL import Image, ImageDraw

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
UNITY = os.environ.get("UNITY_EDITOR_DATA", r"C:\Program Files\Unity\Hub\Editor\6000.7.1f1\Editor\Data")
DOTNET_SDK = os.path.join(UNITY, "DotNetSdk", "dotnet.exe")
OUT = os.path.join(ROOT, "Assets", "Art", "Voxels", "Avioes", "Guarani")
VOXEL_SIZE = 0.08

SOURCES = [
    "Assets/Scripts/Voxels/VoxelModel.cs",
    "Assets/Scripts/Voxels/VoxelMeshBuilder.cs",
    "Assets/Scripts/Voxels/VoxelColliderPlanner.cs",
    "Assets/Scripts/Voxels/PlaneParts.cs",
    "Assets/Scripts/Voxels/GuaraniVoxelGenerator.cs",
    "tools/guarani_preview/Program.cs",
]


def compile_and_run(work, dump):
    import glob
    csc = glob.glob(os.path.join(UNITY, "DotNetSdk", "sdk", "*", "Roslyn", "bincore", "csc.dll"))[0]
    netstd = os.path.join(UNITY, "NetStandard", "ref", "2.1.0", "netstandard.dll")
    core = os.path.join(UNITY, "Managed", "UnityEngine", "UnityEngine.CoreModule.dll")
    kernel = os.path.join(UNITY, "Managed", "UnityEngine", "UnityEngine.ManagedKernelModule.dll")
    scripting = os.path.join(UNITY, "Managed", "UnityEngine", "Unity.Scripting.dll")
    shutil.copy(scripting, work)
    shutil.copy(core, work)
    shutil.copy(kernel, work)
    exe = os.path.join(work, "Harness.dll")
    rsp = os.path.join(work, "h.rsp")
    with open(rsp, "w", encoding="utf-8") as f:
        f.write(f'-nologo -target:exe -nostdlib+ -noconfig -langversion:9.0 -nowarn:0169,0649,0414\n-out:"{exe}"\n')
        f.write(f'-r:"{netstd}"\n-r:"{core}"\n-r:"{kernel}"\n-r:"{scripting}"\n')
        for s in SOURCES:
            f.write(f'"{os.path.join(ROOT, s)}"\n')
    r = subprocess.run([DOTNET_SDK, csc, "@" + rsp], capture_output=True, text=True)
    if r.returncode != 0:
        print(r.stdout, r.stderr)
        sys.exit("Erro ao compilar o gerador.")
    with open(os.path.join(work, "Harness.runtimeconfig.json"), "w") as f:
        f.write('{"runtimeOptions":{"tfm":"net8.0","framework":{"name":"Microsoft.NETCore.App","version":"8.0.0"}}}')
    r = subprocess.run(["dotnet", exe, dump], capture_output=True, text=True)
    print(r.stdout)
    if r.returncode != 0:
        print(r.stderr)
        sys.exit("Erro ao rodar o gerador.")
    return r.stdout


def check(vox, stdout):
    """Autoteste do modelo (roteiro de teste automatico): medidas da ficha, partes, simetria e limites de desempenho."""
    import re
    erros = []
    xs = [k[0] for k in vox]; ys = [k[1] for k in vox]; zs = [k[2] for k in vox]
    span = (max(xs) - min(xs) + 1) * VOXEL_SIZE
    length = (max(zs) - min(zs) + 1) * VOXEL_SIZE
    top = (max(ys) + 1) * VOXEL_SIZE
    bottom = min(ys) * VOXEL_SIZE
    print(f"Envergadura {span:.2f} m (ficha 10,8) | comprimento {length:.2f} m (ficha 7,6) | topo {top:.2f} m | rodas {bottom:.2f} m")
    if abs(span - 10.88) > 0.2: erros.append("envergadura fora da ficha")
    if not 7.4 <= length <= 7.9: erros.append("comprimento fora da ficha")
    if abs(bottom - (-1.12)) > 1e-6: erros.append("rodas nao estao em y = -1,12")
    if not 1.1 <= top <= 1.3: erros.append("topo da deriva fora de 1,2 m")
    partes = {}
    for (x, y, z), (r, g, b, p) in vox.items():
        partes[p] = partes.get(p, 0) + 1
    for nome in ["Fuselage", "WingLeft", "WingRight", "Tail", "Engine", "GearFront", "GearLeft", "GearRight", "Propeller"]:
        if partes.get(nome, 0) == 0: erros.append("parte vazia: " + nome)
    # simetria: tudo que existe em x deve existir em -1-x (so as letras do registro e as cores podem diferir)
    assim = sum(1 for (x, y, z) in vox if (-1 - x, y, z) not in vox)
    print(f"Voxels sem par simetrico: {assim}")
    if assim > 40: erros.append("modelo assimetrico demais")
    # cada parte do trem deve tocar o chao (y = -1,12)
    for g in ("GearFront", "GearLeft", "GearRight"):
        if min(k[1] for k, v in vox.items() if v[3] == g) != -14: erros.append(g + " nao toca o chao")
    if "MALHA GULOSA: area dos retangulos = faces expostas (OK)" not in stdout: erros.append("malha gulosa perde/duplica faces")
    tris = int(re.search(r"TOTAL triangulos[^:]*: (\d+)", stdout).group(1))
    boxes = int(re.search(r"TOTAL BoxColliders: (\d+)", stdout).group(1))
    if tris >= 40000: erros.append("triangulos acima da meta (40 mil)")
    if boxes > 40: erros.append("BoxColliders demais")
    print("AUTOTESTE:", "OK" if not erros else "FALHOU -> " + "; ".join(erros))
    return not erros


def load(dump):
    vox = {}
    for line in open(dump, encoding="utf-8"):
        if line.startswith("#") or not line.strip():
            continue
        x, y, z, r, g, b, part = line.split()
        vox[(int(x), int(y), int(z))] = (int(r), int(g), int(b), part)
    return vox


FACES = [((1, 0, 0), [(1, 0, 0), (1, 1, 0), (1, 1, 1), (1, 0, 1)]),
         ((-1, 0, 0), [(0, 0, 0), (0, 0, 1), (0, 1, 1), (0, 1, 0)]),
         ((0, 1, 0), [(0, 1, 0), (0, 1, 1), (1, 1, 1), (1, 1, 0)]),
         ((0, -1, 0), [(0, 0, 0), (1, 0, 0), (1, 0, 1), (0, 0, 1)]),
         ((0, 0, 1), [(0, 0, 1), (1, 0, 1), (1, 1, 1), (0, 1, 1)]),
         ((0, 0, -1), [(0, 0, 0), (0, 1, 0), (1, 1, 0), (1, 0, 0)])]


def cross(a, b):
    return (a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0])


def norm(a):
    l = math.sqrt(sum(c * c for c in a))
    return tuple(c / l for c in a)


def dot(a, b):
    return sum(x * y for x, y in zip(a, b))


def render(vox, cam_from, size, px, bg=(214, 224, 236), center=(0, 0, 0)):
    """Desenho ortografico: cam_from = direcao (do aviao ate a camera). Convencao da Unity: x direita, y cima, z frente."""
    f = norm(tuple(-c for c in cam_from))            # direcao em que a camera olha
    up = (0, 1, 0) if abs(f[1]) < 0.99 else (0, 0, 1)
    right = norm(cross(up, f))
    cup = cross(f, right)
    light = norm((0.35, 0.80, 0.45))
    w, h = size
    img = Image.new("RGB", (w, h), bg)
    d = ImageDraw.Draw(img)
    items = []
    for (x, y, z), (r, g, b, part) in vox.items():
        for n, quad in FACES:
            if dot(n, f) >= 0:
                continue
            if (x + n[0], y + n[1], z + n[2]) in vox:
                continue
            c = (x + .5 + n[0] * .5, y + .5 + n[1] * .5, z + .5 + n[2] * .5)
            items.append((dot(c, f), x, y, z, n, quad, (r, g, b)))
    items.sort(key=lambda t: -t[0])                   # longe primeiro
    cx, cy = w / 2, h / 2
    for _, x, y, z, n, quad, (r, g, b) in items:
        k = 0.50 + 0.50 * max(0.0, dot(n, light))
        col = (int(r * k), int(g * k), int(b * k))
        pts = []
        for q in quad:
            p = (x + q[0], y + q[1], z + q[2])
            pts.append((cx + (dot(p, right) - dot(center, right)) * px, cy - (dot(p, cup) - dot(center, cup)) * px))
        d.polygon(pts, fill=col)
    return img


def write_vox(vox, path):
    """Escreve um .vox (MagicaVoxel): nosso Y (cima) vira o Z do MagicaVoxel e nosso Z (frente) vira o Y."""
    import struct
    colors = []
    cidx = {}
    for (x, y, z), (r, g, b, part) in vox.items():
        if (r, g, b) not in cidx:
            cidx[(r, g, b)] = len(colors) + 1
            colors.append((r, g, b))
    xs = [k[0] for k in vox]; ys = [k[1] for k in vox]; zs = [k[2] for k in vox]
    mx, my, mz = min(xs), min(ys), min(zs)
    sx, sy, sz = max(xs) - mx + 1, max(zs) - mz + 1, max(ys) - my + 1
    xyzi = struct.pack("<I", len(vox))
    for (x, y, z), (r, g, b, part) in vox.items():
        xyzi += bytes([x - mx, z - mz, y - my, cidx[(r, g, b)]])
    pal = b"".join(bytes([r, g, b, 255]) for r, g, b in colors) + bytes(4) * (256 - len(colors))

    def chunk(cid, data, children=b""):
        return cid + struct.pack("<II", len(data), len(children)) + data + children
    main = chunk(b"MAIN", b"", chunk(b"SIZE", struct.pack("<III", sx, sy, sz)) + chunk(b"XYZI", xyzi) + chunk(b"RGBA", pal))
    with open(path, "wb") as f:
        f.write(b"VOX " + struct.pack("<I", 150) + main)


def main():
    os.makedirs(OUT, exist_ok=True)
    with tempfile.TemporaryDirectory(prefix="guarani_") as work:
        dump = os.path.join(work, "guarani_voxels.txt")
        out = compile_and_run(work, dump)
        vox = load(dump)
    ok = check(vox, out)
    px = 9
    views = {
        "previa-3-4-frente.png": ((0.75, 0.50, 0.85), (1500, 1000), px),
        "previa-3-4-tras.png": ((-0.80, 0.45, -0.85), (1500, 1000), px),
        "previa-lado.png": ((1, 0.0, 0), (1500, 640), px),
        "previa-topo.png": ((0.0, 1, 0.0), (1500, 1250), px),
        "previa-frente.png": ((0, 0.0, 1), (1300, 640), px),
        "previa-baixo.png": ((0.0, -1, 0.0), (1500, 1250), px),
    }
    shots = {}
    for name, (cam, size, p) in views.items():
        shots[name] = render(vox, cam, size, p)
        shots[name].save(os.path.join(OUT, name))
    # detalhe da cabine e do nariz (centro em voxels: x=0, y=0, z=10)
    render(vox, (0.85, 0.45, 0.70), (1500, 1000), 30, center=(0, 2, 8)).save(os.path.join(OUT, "previa-detalhe-cabine.png"))
    render(vox, (0.55, 0.35, 1.0), (1500, 1000), 34, center=(0, -3, 30)).save(os.path.join(OUT, "previa-detalhe-nariz.png"))
    render(vox, (-0.7, 0.40, -1.0), (1500, 1000), 28, center=(0, 3, -42)).save(os.path.join(OUT, "previa-detalhe-cauda.png"))
    sheet = Image.new("RGB", (3000, 2000), (214, 224, 236))
    sheet.paste(shots["previa-3-4-frente.png"], (0, 0))
    sheet.paste(shots["previa-3-4-tras.png"], (1500, 0))
    sheet.paste(shots["previa-lado.png"], (0, 1000))
    sheet.paste(shots["previa-frente.png"].resize((1300, 640)), (1500, 1000))
    sheet.resize((1500, 1000)).save(os.path.join(OUT, "previa-geral.png"))
    write_vox(vox, os.path.join(OUT, "guarani-gerado.vox"))
    print("Imagens e guarani-gerado.vox gravados em", OUT)
    return 0 if ok else 1


if __name__ == "__main__":
    sys.exit(main())
