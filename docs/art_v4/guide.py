"""가이드의 빨간 느낌표와 메뉴 그림, 그리고 땅 아래의 손잡이 띠.
python3 docs/art_v4/guide.py (프로젝트 폴더에서, Pillow 필요)
땅 그림은 land4.mjs와 scene4.mjs가 구운 140x31의 맨 아랫줄을 되풀이해 늘린다. 여러 번 돌려도 같다."""
from PIL import Image

INK, CREAM, CREAM2, CREAM3, WHITE = (58, 37, 48), (244, 230, 200), (227, 205, 166), (201, 169, 131), (255, 249, 230)
RED, REDL, REDD = (226, 48, 44), (255, 122, 96), (160, 28, 44)
GROUND, HANDLE = 31, 5


def draw(path, rows, colors):
    im = Image.new('RGBA', (len(rows[0]), len(rows)))
    for y, r in enumerate(rows):
        for x, k in enumerate(r):
            if k != '.': im.putpixel((x, y), colors[k] + (255,))
    im.save(path)


C = {'#': INK, 'w': WHITE, 'r': RED, 'l': REDL, 'd': REDD, 'c': CREAM2, 's': CREAM3}
draw('Assets/Art/Hud/guide_mark.png', [
    '.######.',
    '#wwwwww#',
    '#wlrrdw#',
    '#wlrrdw#',
    '#wlrrdw#',
    '#wlrrdw#',
    '#wwrrww#',
    '.#wrrw#.',
    '#wwwwww#',
    '#wlrrdw#',
    '#wrrrdw#',
    '#wwwwww#',
    '.######.'], C)
draw('Assets/Art/Hud/hud_guide.png', [
    '.########.',
    '#wwwwwwww#',
    '#cccrrccc#',
    '#cccrrccc#',
    '#cccrrccc#',
    '#cccrrccc#',
    '#cccccccc#',
    '#cccrrccc#',
    '#sssrrsss#',
    '.########.'], C)

for name in 'ground', 'World2/w2_ground', 'World3/w3_ground', 'World4/w4_ground':
    for kind in '', '_n':
        path = f'Assets/Art/Pond/{name}{kind}.png'
        old = Image.open(path)
        tall = Image.new(old.mode, (old.width, GROUND + HANDLE))
        tall.paste(old.crop((0, 0, old.width, GROUND)), (0, 0))
        # 노멀맵은 맨 아랫줄이 아래를 향한 가장자리이므로, 그 위의 평평한 줄을 되풀이하고 가장자리를 다시 붙인다
        for y in range(HANDLE): tall.paste(old.crop((0, GROUND - 3, old.width, GROUND - 2)), (0, GROUND - 1 + y))
        tall.paste(old.crop((0, old.height - 1, old.width, old.height)), (0, GROUND + HANDLE - 1))
        tall.save(path)
