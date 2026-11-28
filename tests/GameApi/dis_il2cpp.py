"""Disassemble IL2CPP methods of GameAssembly.dll, naming the call targets (28/11: how the mini-event,
guardian rarity and Forbidden Knowledge checks were read).

usage: python dis_il2cpp.py <il2cpp.json> <GameAssembly.dll> <Type.Method>...
il2cpp.json is REA's evidence with method addresses (from PowerShell, outside the repo):
  rea inspect-il2cpp-metadata "$G/Firestone_Data/il2cpp_data/Metadata/global-metadata.dat" --binary "$G/GameAssembly.dll" --detail summary --evidence_output <abs>/il2cpp.json
needs `pip install capstone pefile` (a venv in the scratchpad is enough). A nested iterator is
"<Method>d__NN.MoveNext". Field offsets aren't in the metadata: read them off the getters (a plain
`mov rax, [rcx+0x10]; ret` is an auto-property's backing field).
"""
import json, sys, pefile, capstone
ev, G = sys.argv[1], sys.argv[2]
sys.argv = [sys.argv[0]] + sys.argv[3:]
r = json.load(open(ev, encoding="utf-8"))["records"][0]["normalized_result"]
types, methods, addrs = r["types"], r["methods"], r["method_addresses"]
byaddr, byname = {}, {}
for i, m in enumerate(methods):
    a = addrs[i]["address"]
    if not a: continue
    n = f'{types[m["declaring_type"]]["name"]}.{m["name"]}'
    byaddr.setdefault(int(a, 16), n)
    byname.setdefault(n, []).append(int(a, 16))
starts = sorted(byaddr)
pe = pefile.PE(G, fast_load=True)
base = pe.OPTIONAL_HEADER.ImageBase
md = capstone.Cs(capstone.CS_ARCH_X86, capstone.CS_MODE_64)
import bisect
for want in sys.argv[1:]:
    for a in byname.get(want, []):
        nxt = starts[bisect.bisect_right(starts, a)]
        size = min(nxt - a, 0x1800)
        data = pe.get_data(a - base, size)
        print(f"==== {want} @ {a:#x} ({size:#x} bytes)")
        for ins in md.disasm(data, a):
            extra = ""
            if ins.mnemonic in ("call", "jmp") and ins.op_str.startswith("0x"):
                t = int(ins.op_str, 16)
                extra = "   ; " + byaddr.get(t, "?")
            print(f"  {ins.address:#x}: {ins.mnemonic} {ins.op_str}{extra}")
            if ins.mnemonic == "int3": break
