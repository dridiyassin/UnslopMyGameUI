"""Crops a region of a capture and scales it up, to look at details.

    python crop.py <src.png> <dst.png> <x> <y> <w> <h> <scale>

Coordinates are in the source image's pixels, from the top left. Needs Pillow (pip install pillow).
"""
import sys

from PIL import Image


def main(argv):
    if len(argv) != 8:
        print(__doc__)
        return 2
    src, dst = argv[1], argv[2]
    x, y, w, h, scale = (int(v) for v in argv[3:8])
    with Image.open(src) as image:
        region = image.crop((x, y, x + w, y + h))
        region.resize((w * scale, h * scale), Image.LANCZOS).save(dst)
    return 0


if __name__ == "__main__":
    sys.exit(main(sys.argv))
