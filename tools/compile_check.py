"""Confere se todos os scripts do projeto compilam, SEM precisar fechar a Unity.

Usa o compilador C# (Roslyn) que vem junto com a Unity e as referencias dos
arquivos .csproj que a propria Unity gera. Compila na ordem:
  Aviao.Core -> Assembly-CSharp -> Assembly-CSharp-Editor -> Aviao.Tests.EditMode

Uso (na pasta do projeto):
    python tools/compile_check.py

Saida: lista de erros/avisos de cada assembly e "OK" ou "FALHOU" no final.
Nao altera nada no projeto (a saida vai para uma pasta temporaria).
"""
import glob
import os
import re
import subprocess
import sys
import tempfile

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
UNITY = os.environ.get(
    "UNITY_EDITOR_DATA",
    r"C:\Program Files\Unity\Hub\Editor\6000.7.1f1\Editor\Data",
)
DOTNET = os.path.join(UNITY, "DotNetSdk", "dotnet.exe")
CSC = (glob.glob(os.path.join(UNITY, "DotNetSdk", "sdk", "*", "Roslyn", "bincore", "csc.dll")) or [None])[0]

# Avisos que a propria Unity tambem ignora (campos serializados pelo Inspector).
NOWARN = "0169,0649,0414,1701,1702"


def asmdef_dirs():
    """Pastas que tem .asmdef proprio (nao fazem parte do Assembly-CSharp)."""
    return [os.path.dirname(p) for p in glob.glob(os.path.join(ROOT, "Assets", "**", "*.asmdef"), recursive=True)]


def under(path, folder):
    path, folder = os.path.normcase(os.path.abspath(path)), os.path.normcase(os.path.abspath(folder))
    return path == folder or path.startswith(folder + os.sep)


def sources(name):
    all_cs = glob.glob(os.path.join(ROOT, "Assets", "**", "*.cs"), recursive=True)
    owned = asmdef_dirs()
    if name == "Aviao.Core":
        return [f for f in all_cs if under(f, os.path.join(ROOT, "Assets", "Scripts", "Core"))]
    if name == "Aviao.Tests.EditMode":
        return [f for f in all_cs if under(f, os.path.join(ROOT, "Assets", "Tests", "EditMode"))]
    loose = [f for f in all_cs if not any(under(f, d) for d in owned)]
    is_editor = lambda f: (os.sep + "editor" + os.sep) in os.path.normcase(os.path.relpath(f, ROOT))
    if name == "Assembly-CSharp-Editor":
        return [f for f in loose if is_editor(f)]
    return [f for f in loose if not is_editor(f)]


def compile_one(name, built, outdir):
    proj = os.path.join(ROOT, name + ".csproj")
    if not os.path.exists(proj):
        print(f"[{name}] {name}.csproj nao existe: abra o projeto na Unity uma vez para gera-lo.")
        return False
    x = open(proj, encoding="utf-8").read()
    refs = re.findall(r"<HintPath>(.*?)</HintPath>", x) + re.findall(r'<Reference Include="([^"]+\.dll)"', x)
    # Troca referencias aos nossos assemblies pelas versoes recem-compiladas.
    ours = {"Aviao.Core", "Assembly-CSharp", "Assembly-CSharp-Editor", "Aviao.Tests.EditMode"}
    refs = [r for r in refs if os.path.splitext(os.path.basename(r))[0] not in ours]
    for dep in re.findall(r'<ProjectReference Include="([^"]+)\.csproj"', x):
        if dep in built:
            refs.append(built[dep])
    defines = (re.findall(r"<DefineConstants>(.*?)</DefineConstants>", x) or [""])[0]
    langv = (re.findall(r"<LangVersion>(.*?)</LangVersion>", x) or ["9.0"])[0]
    srcs = sources(name)
    out = os.path.join(outdir, name + ".dll")
    rsp = os.path.join(outdir, name + ".rsp")
    with open(rsp, "w", encoding="utf-8") as f:
        f.write(f"-nologo -target:library -nostdlib+ -noconfig -langversion:{langv} -nowarn:{NOWARN}\n")
        f.write(f'-out:"{out}"\n')
        if defines:
            f.write(f"-define:{defines}\n")
        for r in dict.fromkeys(refs):
            f.write(f'-r:"{r}"\n')
        for s in srcs:
            f.write(f'"{s}"\n')
    res = subprocess.run([DOTNET, CSC, "@" + rsp], capture_output=True, text=True, encoding="utf-8", errors="replace")
    lines = [l.replace(ROOT + os.sep, "") for l in (res.stdout + res.stderr).splitlines() if l.strip()]
    errors = [l for l in lines if ": error " in l]
    warns = [l for l in lines if ": warning " in l]
    status = "OK" if res.returncode == 0 else "FALHOU"
    print(f"[{name}] {len(srcs)} arquivos -> {status} ({len(errors)} erros, {len(warns)} avisos)")
    for l in errors + warns:
        print("   " + l)
    if res.returncode == 0:
        built[name] = out
    return res.returncode == 0 and not warns


def main():
    if not (os.path.exists(DOTNET) and CSC):
        print("Compilador da Unity nao encontrado. Ajuste UNITY_EDITOR_DATA.")
        return 2
    built = {}
    ok = True
    with tempfile.TemporaryDirectory(prefix="aviao_check_") as outdir:
        for name in ["Aviao.Core", "Assembly-CSharp", "Assembly-CSharp-Editor", "Aviao.Tests.EditMode"]:
            ok = compile_one(name, built, outdir) and ok
    print("RESULTADO:", "OK (0 erros, 0 avisos)" if ok else "FALHOU")
    return 0 if ok else 1


if __name__ == "__main__":
    sys.exit(main())
