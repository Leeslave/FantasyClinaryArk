"""Slice the two Scenario atlases; nearest sampling and binary alpha only, without repainting."""
import json
from pathlib import Path
from PIL import Image

SOURCE = Path("ArtTest/Vegetables")
OUTPUT = Path("Assets/RecipeLab/Resources/Vegetables")
OUTPUT.mkdir(parents=True, exist_ok=True)
SPECS = {
    "onion": [("OnionWhole", 54, 38), ("OnionPeeled", 54, 38), ("OnionHalf", 36, 25),
              ("OnionFace", 26, 22), ("OnionSlice", 10, 12), ("OnionChunk", 8, 6),
              ("OnionDicePile", 22, 16), ("OnionQuarter", 25, 22)],
    "scallion": [("ScallionWhole", 100, 38), ("ScallionTrimmed", 86, 34),
                 ("ScallionWhiteTube", 13, 7), ("ScallionGreenTube", 13, 7),
                 ("ScallionWhiteRing", 7, 5), ("ScallionGreenRing", 7, 5),
                 ("ScallionWhiteBias", 12, 7), ("ScallionGreenBias", 12, 7)],
}
report = []
review = Image.new("RGBA", (640, 512), (44, 32, 30, 255))
for row, (kind, specs) in enumerate(SPECS.items()):
    atlas = Image.open(SOURCE / f"{kind}_raw.png").convert("RGBA")
    assert atlas.size == (1536, 768)
    for i, (name, width, height) in enumerate(specs):
        cell = atlas.crop((i % 4 * 384, i // 4 * 384, i % 4 * 384 + 384, i // 4 * 384 + 384))
        cell.putalpha(cell.getchannel("A").point(lambda a: 255 if a >= 128 else 0))
        bounds = cell.getchannel("A").getbbox()
        assert bounds and bounds[0] > 0 and bounds[1] > 0 and bounds[2] < 384 and bounds[3] < 384, name
        trimmed = cell.crop(bounds)
        factor = min(width / trimmed.width, height / trimmed.height)
        size = (max(1, round(trimmed.width * factor)), max(1, round(trimmed.height * factor)))
        sprite = trimmed.resize(size, Image.Resampling.NEAREST)
        sprite.putdata([(r, g, b, 255) if a else (0, 0, 0, 0) for r, g, b, a in sprite.getdata()])
        sprite.save(OUTPUT / f"{name}.png")
        big = sprite.resize((sprite.width * 3, sprite.height * 3), Image.Resampling.NEAREST)
        x, y = i % 4 * 160 + (160 - big.width) // 2, row * 256 + i // 4 * 128 + (128 - big.height) // 2
        # Whole stalks are wider: the review below is a contact sheet, not an engine layout.
        if big.width > 150:
            big = sprite.resize((sprite.width, sprite.height), Image.Resampling.NEAREST)
            x = i % 4 * 160 + (160 - big.width) // 2
        review.alpha_composite(big, (x, y))
        report.append({"name": name, "source_cell": i, "bounds": bounds, "size": size})
        if name == "OnionDicePile":
            # An individual flake from the generated pile, used once per prepared piece.
            mask = trimmed.getchannel("A")
            seen, components = set(), []
            for py in range(mask.height):
                for px in range(mask.width):
                    if (px, py) in seen or not mask.getpixel((px, py)): continue
                    pending, points = [(px, py)], []
                    seen.add((px, py))
                    while pending:
                        p = pending.pop(); points.append(p)
                        for q in [(p[0]-1,p[1]),(p[0]+1,p[1]),(p[0],p[1]-1),(p[0],p[1]+1)]:
                            if q not in seen and 0 <= q[0] < mask.width and 0 <= q[1] < mask.height and mask.getpixel(q):
                                seen.add(q); pending.append(q)
                    components.append(points)
            chosen = max(components, key=len)
            box = (min(p[0] for p in chosen), min(p[1] for p in chosen), max(p[0] for p in chosen)+1, max(p[1] for p in chosen)+1)
            trimmed.crop(box).resize((5, 4), Image.Resampling.NEAREST).save(OUTPUT / "OnionDice.png")
review.save(SOURCE / "sprite-review.png")
(SOURCE / "sprite-extraction.json").write_text(json.dumps(report, indent=2), encoding="utf-8")
print(f"Extracted {len(report)+1} sprites; alpha 0/255, nearest sampling, no palette edits.")
