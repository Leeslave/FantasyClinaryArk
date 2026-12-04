"""Prepare actual-project references and a reproducible Scenario sprite specification."""
from pathlib import Path
import hashlib
import json
from PIL import Image

ROOT = Path(__file__).resolve().parents[2]
OUT = Path(__file__).resolve().parent
refs = [
    'Logs/RecipeLab/RecipeLab_film_A01_1_end.png',
    'Logs/RecipeLab/RecipeLab_film_A03_7_end.png',
    'Logs/RecipeLab/RecipeLab_film_A05_3_end.png',
    'Assets/Resources/Business/Menus/GoldenPotatoPancake.png',
    'Assets/Resources/Business/Menus/GenrokuUdon.png',
    'ArtTest/Vegetables/sprite-review.png',
]
sheet = Image.new('RGB', (960, 540), '#30221f')
record = []
for i, name in enumerate(refs):
    path = ROOT / name
    im = Image.open(path).convert('RGBA')
    im.thumbnail((320, 180), Image.Resampling.NEAREST)
    x, y = (i % 3) * 320 + (320-im.width)//2, (i//3)*180 + (180-im.height)//2
    sheet.paste(im, (x, y), im)
    record.append({'path':name, 'sha256':hashlib.sha256(path.read_bytes()).hexdigest()})
sheet = sheet.crop((0, 0, 960, 360))
sheet.save(OUT / 'actual-project-reference.png')

common = """Create ORIGINAL replacement cooking-stage sprites for Harts' Restaurant, a warm Korean fantasy pixel-art cooking game. The uploaded image is an ACTUAL CURRENT PROJECT STYLE REFERENCE, NOT the layout to reproduce: top row shows old cooking scenes (eggplant, thick soybean stew, egg rice), bottom row shows approved potato pancake, udon menu art and recent onion/scallion sprites. Match their warm natural colors, dark wine-brown outline #2a1719, stepped pixel clusters and upper-left lighting. Improve ingredient recognition and cooking texture without changing this art direction. This is practical small gameplay art for a 320x180 logical canvas, not a glossy menu poster. No photorealism, 3D, smooth painting, vector curves, blur, gradients or tiny decorative noise. Use a coarse virtual pixel grid: each 384px cell represents 64x64 logical pixels enlarged exactly6x, with clear 1-logical-pixel outlines and 4-6 hard shade bands. Elliptical surfaces have height about2/3 width, same overhead three-quarter camera in all cells. Foods need internal shading rather than black outlines around every grain.

EXACT OUTPUT:1536x1536 RGBA PNG, FOUR columns by FOUR rows, SIXTEEN separate cells384x384. Numbering is row-major left-to-right then top-to-bottom; do NOT draw numbers. Each sprite must fit in its OWN cell with at least30px transparent padding, no sprite crossing a cell boundary. Center the sprite on the same invisible ground baseline. True transparent empty space, no checkerboard baked into RGB, no floor or cast shadow outside objects. No text, UI, labels, borders, frames, logos, hands, characters, steam clouds or motion arrows. Keep every cell as a separable isolated object/state. Containers and their contents in cooking-state cells form one separable sprite. The state changes must be unmistakable at64px, with stable vessel design and orientation across states. Do not add ingredients, garnishes or side dishes absent from the specification. Final cell is only the last cooking state/serving asset, not a decorative hero illustration.

"""
recipes = {
'A01': {'name':'가지튀김', 'cells':[
('eggplant_whole','one whole slender East Asian purple eggplant lying horizontally, small green calyx LEFT'),
('eggplant_trimmed','same washed eggplant, calyx removed with pale flat cut at LEFT, same proportions'),
('eggplant_cut','same eggplant shortened by cutting, remaining cylinder LEFT and three separated THICK ROUND slices RIGHT, circular ivory seeded faces and thin purple skin'),
('eggplant_round','one thick raw eggplant round, pale seeded face UP, visible purple cylindrical skin thickness'),
('eggplant_sweating','same raw round with a few sugar/salt granules and small beads of expressed moisture on face, NOT wiped dry'),
('eggplant_starch','same round with uneven clumpy WHITE POTATO STARCH coating, some purple skin and ivory face still visible, no egg batter'),
('starch_slurry','small plain ceramic cup holding milky white water-potato-starch slurry'),
('pan_oil','wide dark iron frying pan with brown wooden handle RIGHT, generous shallow amber oil, empty'),
('pan_raw','same pan/oil holding FIVE starch-coated round eggplant pieces, pale coating'),
('pan_frying','same pan and FIVE same rounds beginning to turn pale golden, restrained small oil bubbles'),
('pan_crisp','same pan and FIVE same rounds golden with delicate irregular fried starch-lace flowers around them, not green leaves'),
('eggplant_fried','one fully fried eggplant round with golden ragged crunchy lace skirt, some purple skin visible'),
('eggplant_under','one same round undercooked, pale powdery coating with raw ivory center and purple rim'),
('eggplant_over','one same round overfried, visibly too-dark brown lace edges, not a black silhouette'),
('draining_rack','small stainless wire rack over plain shallow drip tray with THREE same golden fried rounds draining, no paper covering food'),
('served','plain warm ceramic plate with FIVE golden fried eggplant rounds and delicate fried starch lace, NO sauce, herbs, sesame or salad') ]},
'A02': {'name':'감자전', 'cells':[
('potato_whole','one whole unpeeled brown potato, irregular oval with shallow eyes, not a sphere'),
('potato_peeled','same whole potato fully peeled pale ivory with faceted peeled surface, same orientation'),
('peelings','small loose curled brown potato peel strips, distinct skins not noodles'),
('grater','traditional flat stainless handheld grater, brown handle and perforated sharp grating face, NO hand or potato'),
('grated_potato','plain steel bowl holding wet freshly grated fine ivory potato pulp, fibrous texture, NOT diced potato'),
('strainer','fine mesh sieve sitting on clear bowl, wet grated potato draining naturally into cloudy potato water below, no squeezing cloth'),
('sediment','clear bowl viewed from side and above, cloudy pale potato water and DISTINCT dense white settled starch layer on bottom'),
('starch','same clear bowl with water poured off, only moist WHITE potato starch sediment at bottom, not flour pile'),
('batter','plain steel bowl with mixed drained grated potato and recovered starch, damp ivory fibrous cohesive batter'),
('pan_raw','dark iron frying pan wooden handle RIGHT, thin irregular ivory potato batter disk spreading in oil'),
('pan_edges','same pan same pancake, center still pale and wet, edge becoming set and light golden'),
('pan_golden','same pan same thin pancake after flipping, warm golden mottled face and crisp ragged potato shreds on edges'),
('pancake_under','one same pancake lifted with no pan, pale damp middle and lightly browned rim, visibly undercooked'),
('pancake_over','one same pancake lifted with no pan, dark burnt edge patches, visibly overcooked'),
('spatula','one broad thin stainless turner with brown wooden handle, separate from food, no hand'),
('served','same golden thin irregular potato pancake on plain warm ceramic plate, browned shredded-potato texture matches approved reference, small separate cup of plain soy-vinegar dip inside same cell, no green/red toppings') ]},
'A03': {'name':'강된장', 'cells':[
('zucchini_whole','one whole Korean light-green Aehobak summer squash, elongated smooth pale-green skin, no dark zucchini stripes'),
('zucchini_cut','same light-green aehobak section with a quartered lengthwise cross-section and a small loose pile of small flat-sided chunks, pale seeded flesh and thin green skin, NOT perfect dice'),
('chili_whole','one long slender fresh GREEN Cheongyang chili, small stalk LEFT and pointed tip RIGHT'),
('chili_rings','three small sliced green chili rings, hollow interiors and a few pale seeds, no red chili'),
('onion_diced','small loose pile finely chopped ivory onion flakes with layered edges, no perfect cubes'),
('scallion_rings','small loose pile thin white and green hollow daepa rings, no peas'),
('tofu','one half block of moist ivory tofu, porous cut faces, plus several irregular crumbled tofu pieces beside it'),
('pork_raw','small plain preparation dish holding raw finely MINCED PORK, pink irregular minced strands with small fat flecks, no beef slices'),
('pastes','two SEPARATE short wooden spoons side by side, larger coarse tan-brown doenjang paste mound and smaller muted dark red gochujang mound, not sauces in bottles'),
('pot_pork','dark brown Korean ttukbaegi pot with thick rim, shallow sesame oil and minced pork partially browning, small pink patches still visible'),
('pot_vegetables','SAME pot and pork now mostly opaque, chopped ivory onion and pale-green aehobak added, no liquid soup'),
('pot_pastes','SAME pot pork/onion/aehobak evenly coated with thick brown doenjang and a little red gochujang, dry frying, no broth'),
('pot_water','SAME pot with short shallow brown broth added, visible pork/onion/aehobak pieces and small minced garlic bits'),
('pot_tofu','SAME pot with irregular crumbled ivory tofu folded into brown mixture, simmering, still moist and fairly loose'),
('pot_finished','SAME pot with THICK REDUCED soybean stew, pork and tofu distinct, green scallion/chili rings on top mixed naturally, shallow moisture between chunky ingredients, NOT watery doenjang soup'),
('spoon','one plain wooden stirring spoon holding a small scoop of same thick brown tofu-vegetable-minced-pork stew, ingredients remain readable') ]},
'A04': {'name':'우동', 'cells':[
('scallion_whole','one whole Korean daepa green onion, leaves LEFT white base and small roots RIGHT, no bulb'),
('scallion_trimmed','same washed daepa with roots removed, consistent size and colors'),
('scallion_sections','three thick3-4cm daepa cylinders, pale white and green tubular cross sections, NOT thin rings'),
('scallion_roasted','same three thick daepa pieces with dark brown char patches and tender pale-green centers, no oil coating'),
('udon_block','one unwrapped compact coiled block of thick ivory precooked udon noodles, clearly continuous fat noodle strands'),
('udon_loose','same udon loosened into a small cluster of soft thick ivory curved noodle strands, no thin ramen noodles'),
('water_jug','plain clear measuring jug holding clean water, small unlettered tick marks only, NO words or numbers'),
('tsuyu','small plain transparent pouring cup with dark amber tsuyu concentrate, NO branding'),
('pepper','small plain wooden pepper mill and a few black pepper granules below, no label'),
('pan_dry','wide deep dark iron frying pan with wooden handle RIGHT, dry surface with same three thick uncharred daepa pieces, no oil'),
('pan_roast','SAME pan same three daepa pieces now with charred brown patches, dry surface'),
('pan_water','SAME pan and charred daepa, clear water added, no noodles yet'),
('pan_broth','SAME pan and charred daepa in transparent amber tsuyu broth with noticeable small black pepper flecks, no noodles yet'),
('pan_noodles','SAME pan same amber pepper broth and charred daepa, thick udon block loosening into long visible strands'),
('chopsticks','one matching pair of plain dark wooden chopsticks side by side, no hand'),
('served','simple muted blue ceramic udon bowl inspired by reference, thick ivory udon strands in amber pepper broth with THREE thick charred daepa pieces, NO thin green garnish, no meat, fishcake, tempura, nori or egg') ]},
'A05': {'name':'계란볶음밥', 'cells':[
('scallion_whole','one whole Korean daepa green onion leaves LEFT and white root base RIGHT, no bulb'),
('scallion_trimmed','same washed daepa roots removed, same proportions'),
('scallion_cut','remaining horizontal daepa stalk LEFT, several thin white and green hollow rings RIGHT, NO squash or peas'),
('eggs_whole','THREE uncracked plain pale brown chicken eggs, no bowl'),
('eggs_cracked','shallow plain preparation bowl containing THREE intact orange-yellow yolks in transparent pale egg whites, no whisk'),
('rice','plain small ceramic bowl holding cooked white rice with individual elongated rice grains, no flat white disk'),
('soy','one small plain wooden tablespoon holding dark amber soy sauce, no bottle label'),
('oil','one small plain clear oil pouring bottle with pale gold oil, no label or words'),
('wok_oil','wide dark iron wok with brown wooden handle RIGHT, thin glistening oil pooled at base, no food yet'),
('wok_scallion','SAME wok with sliced white and green daepa lightly sizzling in oil, rings pale green, not brown or burnt'),
('wok_eggs','SAME wok and daepa with THREE eggs just added, yellow yolks partially broken and whites changing from translucent to opaque'),
('wok_scramble','SAME wok containing soft yellow scrambled egg curds and scallion rings, no rice yet'),
('wok_rice','SAME wok with cooked rice added and partially mixed with yellow egg curds/scallions, white rice clumps still visible'),
('wok_soy','SAME wok egg rice pushed into ring around visible bare center, small glossy AMBER-BROWN soy puddle sizzling in center, no black burnt sauce'),
('wok_finished','SAME wok finished lightly golden egg fried rice with distinct elongated rice grains, irregular yellow egg curds and sparse white/green scallion rings, evenly mixed and loosened, no other vegetables or meat'),
('served','plain muted warm ceramic shallow bowl with same loose golden egg fried rice, yellow egg curds and sparse scallion rings, NOT smooth molded dome, NO carrot, peas, ham, sesame, red garnish or fried egg') ]},
}
data = {'scope':{'team_id':'team_fbYDgyjzUAx5z3R8eWxH2Zkv','project_id':'proj_QqUWjtuMKTFZLkKe9Je3xrdP'},
        'model_id':'model_openai-gpt-image-2-5-sunburst','references':record,'recipes':{}}
for rid,r in recipes.items():
    prompt = common + 'Dish: '+rid+' '+r['name']+'. Exact cells:\n' + '\n'.join(f'{i+1}. {desc}.' for i,(_,desc) in enumerate(r['cells']))
    data['recipes'][rid] = {'name':r['name'],'cells':[{'name':n,'description':d} for n,d in r['cells']],
       'parameters':{'prompt':prompt,'referenceImages':[], 'width':1536,'height':1536,'quality':'high','background':'transparent','numOutputs':1}}
(OUT/'manifest.json').write_text(json.dumps(data,ensure_ascii=False,indent=2),encoding='utf-8')
print('Prepared reference PNG and five 16-cell specifications. No generation performed.')
