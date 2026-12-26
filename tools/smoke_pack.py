"""Build and decode a tiny synthetic motion pack without any character assets."""
import json
from pathlib import Path
import subprocess
import sys
from tempfile import TemporaryDirectory

from PIL import Image

ROOT = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(ROOT))
from tools.build_motion_pack import MEDIA, build


def main():
    with TemporaryDirectory() as folder:
        root = Path(folder)
        frames = [Image.new("RGBA", (32, 32), color) for color in ("navy", "teal")]
        for name in MEDIA.values():
            frames[0].save(root/name, save_all=True, append_images=frames[1:], duration=100)
        (root/"素材清单.json").write_text(json.dumps([{"file": f} for f in MEDIA.values()]), "utf8")
        build(root, root/"pack", 320)
        report = root/"check.json"
        subprocess.run([sys.executable, str(ROOT/"pet_v01.py"), str(root/"pack"),
                        "--self-test-report", str(report)], check=True, cwd=root)
        data = json.loads(report.read_text("utf8"))
        if data["status"] != "ok" or data["frames"] != 2*len(MEDIA):
            raise RuntimeError(data)
        print(data)


if __name__ == "__main__":
    main()
