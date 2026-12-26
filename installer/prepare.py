"""Prepare a public payload from a verified local release; never republish private notes."""
import hashlib, json, sys, zipfile
from pathlib import Path

source = Path(sys.argv[1])
with source.open("rb") as f:
    if hashlib.file_digest(f,"sha256").hexdigest() != "1a48f0ebb460dbf6d1a5c294e85187801151bc737bfd8bf52de3d4a9dd37e3fc":
        raise ValueError("Wrong source release")
with zipfile.ZipFile(source) as z, zipfile.ZipFile(sys.argv[2],"x",zipfile.ZIP_DEFLATED,compresslevel=1) as target:
    entries = []
    for name in z.namelist():
        if name in ("LOCAL-CANDIDATE.md","Menu.ps1","SHA256.json"):
            continue
        data = z.read(name)
        if name=="AntigravityPet/notices/CHARACTER.md":
            data=Path("packaging/CHARACTER.md").read_bytes()
        if name.startswith("AntigravityPet/"):
            entries.append(dict(file=name.split("/",1)[1],sha256=hashlib.sha256(data).hexdigest().upper()))
        target.writestr(name,data)
    for filename in ("LICENSE",):
        data=Path(filename).read_bytes()
        target.writestr("AntigravityPet/notices/"+filename,data)
        entries.append(dict(file="notices/"+filename,sha256=hashlib.sha256(data).hexdigest().upper()))
    target.writestr("SHA256.json",json.dumps(entries))
