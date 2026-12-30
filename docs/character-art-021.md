# 像素工作室 0.2.1｜角色與動作

四張設定圖是角色外觀的依據。成員列表和人物卡直接顯示設定圖左側的肖像。房間沿用 [0.2.0 空景](animation-art.md)，行走與生活動作由內建 imagegen 依照設定圖補繪，動作之間的細節可能略有差異。所有圖檔都隨程式內嵌，執行時不必連網。

| 設定圖 | 動作圖集 | 辨識特徵 |
| --- | --- | --- |
| [Grok](grok-concept.png) | [全身](../Assets/Characters/grok.png) | 向後梳的頭髮、咧嘴笑、閃電皮衣與電鑽 |
| [Claude](claude-concept.png) | [全身](../Assets/Characters/claude.png) | 深色捲髮、灰鬢、方框眼鏡、橘領帶與文件夾 |
| [Antigravity](antigravity-concept.png) | [全身](../Assets/Characters/antigravity.png) | 高額頭、黑框眼鏡、紫毛衣、白袍與懸浮冥想 |
| [Codex](codex-concept.png) | [深色外套](../Assets/Characters/codex.png) · [白外套](../Assets/Characters/codex-white.png) · [坐姿](../Assets/Characters/codex-seated.png) | 棕色捲髮、微笑、青綠襯衫與耳機 |

## 更換素材時的檢查

全身圖集有四欄三排，格子順序見 [Actor.Frame](../Life.cs)。Codex 在自己的電腦桌工作或等待時使用兩欄兩排的坐姿圖集，離開座位或被拖起時恢復對應外套的全身動作。裁切位置見 [RoomView.cs](../RoomView.cs) 的 `LoadFrames`。如果更換圖集，請確認分隔線都在透明區內，尤其要避開小測舉起的手。

執行 `.\Build.ps1` 後，對照 `artifacts/main.png`、`mini.png`、`walk.png` 和 `details.png`，檢查五官、衣著、名牌與上下兩張電腦桌的位置。

## 製作提示詞

### claude.png

```text
Adapt the uploaded image into one complete game-ready transparent PNG sprite atlas, 4 evenly spaced columns × 3 evenly spaced rows, 4:3 landscape. The user specifically wants the exact original character design. Focus on the miniature full-body sprites on the RIGHT half of the uploaded sheet and copy those designs faithfully including face, hair, age, proportions, clothing, accessories, palette, detailed high-resolution pixel rendering, and expression. The EXACT CLAUDE boss from the right-hand miniatures. Mature broad masculine man, very thick dark brown nearly BLACK CURLS with visible SILVER STREAK AT BOTH TEMPLES, full top of dark curly hair, angular BLACK rectangular glasses, very strong dark brows. Clean shaven. His exact dark brown double-breasted jacket with gold buttons, ivory shirt, vivid orange tie, dark trousers and polished shoes, brick-orange folder. Stern, powerful with chin lifted. No facial hair, no white pompadour. Use the same adult proportions as the reference small sprites, roughly 3.4 heads high, clearly recognizable facial details and distinctive expressions, rich crisp hand-placed pixel clusters, dark ink contours, sharp stepped edges. Zero redesign. 
Output exactly 12 separate full-body sprites of this ONE consistent man. Each figure in its own evenly sized invisible tile with transparent space on all sides and between poses. Keep hair and feet fully inside tile. Use an exact rectangular GRID. One entire man centered per tile, same head size throughout. No labels, portraits, text, names, frames, backdrops, chairs, desks, scenery, floors, shadows or other people. ALL pixels outside figures must be fully transparent alpha. Keep only handheld props.
Row 1: FOUR side-view frames of a walking cycle to the RIGHT, arms swinging naturally opposite feet and hands empty. 1 long stride right foot forward, 2 passing pose with feet close and one foot lifted, 3 long stride left foot forward, 4 passing other foot lifted.
Row 2: four standing poses, facing viewer. 1 identical to the upper middle arms folded standing sprite in the supplied sheet, chin raised, orange folder tucked under one arm. 2 raises a document for attention. 3 sipping coffee from a little cup. 4 eating a small sandwich.
Row 3: four more distinct full-body poses. 1 inspecting a sheet of paperwork, holding his red stamp. 2 fingers steepled in front of chest, head up exactly like his whiteboard sprite. 3 surprised to be picked up, both arms raised and feet dangling apart. 4 eyes closed napping hugging his orange portfolio as in the provided sheet. Include legs, complete silhouettes. Independent figures, no backgrounds. Clear even gutters between all figures.
```

### codex.png

```text
Adapt the uploaded image into one complete game-ready transparent PNG sprite atlas, 4 evenly spaced columns × 3 evenly spaced rows, 4:3 landscape. The user specifically wants the exact original character design. Focus on the miniature full-body sprites on the RIGHT half of the uploaded sheet and copy those designs faithfully including face, hair, age, proportions, clothing, accessories, palette, detailed high-resolution pixel rendering, and expression. The EXACT CODEX male from the reference's right-hand miniatures. Slim handsome adult, tousled short curly brown hair, defined cheekbones and chin, half-lidded blue eyes, one brow raised, sly and teasing lopsided smile. EXACT elegant outfit: dark tailored black blazer with turquoise rolled cuffs over low open-neck teal silk shirt, thin silver chain on bare neck, black trousers and black dress shoes, glowing cyan turquoise headphones resting AROUND NECK throughout. No other hair colors. Use the same adult proportions as the reference small sprites, roughly 3.4 heads high, clearly recognizable facial details and distinctive expressions, rich crisp hand-placed pixel clusters, dark ink contours, sharp stepped edges. Zero redesign. 
Output exactly 12 separate full-body sprites of this ONE consistent man. Each figure in its own evenly sized invisible tile with transparent space on all sides and between poses. Keep hair and feet fully inside tile. Use an exact rectangular GRID. One entire man centered per tile, same head size throughout. No labels, portraits, text, names, frames, backdrops, chairs, desks, scenery, floors, shadows or other people. ALL pixels outside figures must be fully transparent alpha. Keep only handheld props.
Row 1: FOUR side-view frames of a walking cycle to the RIGHT, arms swinging naturally opposite feet and hands empty. 1 long stride right foot forward, 2 passing pose with feet close and one foot lifted, 3 long stride left foot forward, 4 passing other foot lifted.
Row 2: four standing poses, facing viewer. 1 exactly copy the top left of the little poses, crossed legs, hand in pocket, silver laptop under other arm, tilted head and smirk. 2 winking with one hand on headphones and one raised as in the reference. 3 sipping coffee from a little cup. 4 eating a small sandwich.
Row 3: four more distinct full-body poses. 1 typing on an open laptop in his lap, looking over shoulder with a smirk. 2 preening while holding a tiny hand mirror as in reference. 3 surprised to be picked up, both arms raised and feet dangling apart. 4 dozing off with eyes closed and one hand propping his cheek. Include legs, complete silhouettes. Independent figures, no backgrounds. Clear even gutters between all figures.
```

### grok.png

```text
Adapt the uploaded image into one complete game-ready transparent PNG sprite atlas, 4 evenly spaced columns × 3 evenly spaced rows, 4:3 landscape. The user specifically wants the exact original character design. Focus on the miniature full-body sprites on the RIGHT half of the uploaded sheet and copy those designs faithfully including face, hair, age, proportions, clothing, accessories, palette, detailed high-resolution pixel rendering, and expression. The EXACT GROK from the reference right-hand miniatures. Stocky adult male with dark brown swept-back tousled quiff with one gold rim highlight, arched eyebrows, STUBBLED SQUARE JAW, extremely cheeky wide TOOTHY grin. Broad-shouldered strong physique. His exact black biker leather jacket with popped collar, bright yellow lightning patch on chest, black T-shirt, black cargo trousers, heavy black boots. Dark brown hair. Never add goggles or headgear. Use the same adult proportions as the reference small sprites, roughly 3.4 heads high, clearly recognizable facial details and distinctive expressions, rich crisp hand-placed pixel clusters, dark ink contours, sharp stepped edges. Zero redesign. 
Output exactly 12 separate full-body sprites of this ONE consistent man. Each figure in its own evenly sized invisible tile with transparent space on all sides and between poses. Keep hair and feet fully inside tile. Use an exact rectangular GRID. One entire man centered per tile, same head size throughout. No labels, portraits, text, names, frames, backdrops, chairs, desks, scenery, floors, shadows or other people. ALL pixels outside figures must be fully transparent alpha. Keep only handheld props.
Row 1: FOUR side-view frames of a walking cycle to the RIGHT, arms swinging naturally opposite feet and hands empty. 1 long stride right foot forward, 2 passing pose with feet close and one foot lifted, 3 long stride left foot forward, 4 passing other foot lifted.
Row 2: four standing poses, facing viewer. 1 copy the confident standing miniature with a big yellow power drill over a shoulder, hand in pocket and raised chin. 2 pumps one fist and grins. 3 sipping coffee from a little cup. 4 eating a small sandwich.
Row 3: four more distinct full-body poses. 1 bent forward energetically fixing his small red tipped model rocket with a wrench. 2 scratches jaw looking up and plotting. 3 surprised to be picked up, both arms raised and feet dangling apart. 4 leaning back, both hands behind his head, eyes closed, legs out, boots up, grinning, same pose as napping on reference. Include legs, complete silhouettes. Independent figures, no backgrounds. Clear even gutters between all figures.
```

### antigravity.png

```text
Adapt the uploaded image into one complete game-ready transparent PNG sprite atlas, 4 evenly spaced columns × 3 evenly spaced rows, 4:3 landscape. The user specifically wants the exact original character design. Focus on the miniature full-body sprites on the RIGHT half of the uploaded sheet and copy those designs faithfully including face, hair, age, proportions, clothing, accessories, palette, detailed high-resolution pixel rendering, and expression. The EXACT ANTIGRAVITY from the reference right-hand miniatures. Middle-aged male scientist with high BALD forehead and receding VERY SHORT CROPPED black hair, rectangular black glasses, warm olive skin, faint stubble, knowing closed-mouth smile and lifted chin. Keep his exact long open white lab coat with lavender inner lining, purple orbit pin, dark purple sweater, black trousers, polished black shoes. No fluffy hair or colored hair. Use the same adult proportions as the reference small sprites, roughly 3.4 heads high, clearly recognizable facial details and distinctive expressions, rich crisp hand-placed pixel clusters, dark ink contours, sharp stepped edges. Zero redesign. 
Output exactly 12 separate full-body sprites of this ONE consistent man. Each figure in its own evenly sized invisible tile with transparent space on all sides and between poses. Keep hair and feet fully inside tile. Use an exact rectangular GRID. One entire man centered per tile, same head size throughout. No labels, portraits, text, names, frames, backdrops, chairs, desks, scenery, floors, shadows or other people. ALL pixels outside figures must be fully transparent alpha. Keep only handheld props.
Row 1: FOUR side-view frames of a walking cycle to the RIGHT, arms swinging naturally opposite feet and hands empty. 1 long stride right foot forward, 2 passing pose with feet close and one foot lifted, 3 long stride left foot forward, 4 passing other foot lifted.
Row 2: four standing poses, facing viewer. 1 the exact hands-in-pockets standing miniature from the reference. 2 waves one hand with a smile. 3 sipping coffee from a little cup. 4 eating a small sandwich.
Row 3: four more distinct full-body poses. 1 leaning forward thoughtfully, adjusting glasses with one hand, holding an ivory chess knight in the other. 2 EXACTLY like the happily levitating cross-legged pose on reference, closed eyes, hands in pockets, jacket tails floating out. No orbit lines.. 3 surprised to be picked up, both arms raised and feet dangling apart. 4 EXACT reference UPSIDE-DOWN floating asleep, head at bottom and feet at top, arms behind his head. Include legs, complete silhouettes. Independent figures, no backgrounds. Clear even gutters between all figures.
```

### codex-white.png

```text
Make precisely ONE wardrobe recolor edit on the supplied transparent twelve-frame sprite sheet. In EVERY frame of this same character, change ONLY his tailored blazer outer cloth and sleeves from deep navy to ivory WHITE with light grey shadows as in a white dinner jacket. Keep his dark trousers, dark shoes, open teal shirt, teal cuffs, silver chain, laptop, coffee cup, glowing turquoise headphones, brown curly hair, EXACT original angular face, expressions, blue eyes, props, outlines, size, placement, spacing, poses, transparent gutters and pixel artwork identical. Do not move figures. FOUR columns and THREE rows. Same 4:3 aspect ratio. Preserve every character pixel except the blazer color. All negative space and all backdrop pixels must be FULLY transparent RGBA, no gradient, no shadows. No text.
```

### codex-seated.png

```text
Create an additional transparent sprite sheet just for the man's two desk seats. Use the exact CODEX from my supplied model sheet, matching the full-body miniature character art on the right side. Consistent brown tousled curls, distinctly adult male, half-lidded sly blue eyes, silver chain, crooked smirk, open teal shirt, bright cyan headphones around his NECK. Precise, detailed 32-bit pixel clusters. No change to face. Four discrete isolated seated sprites, a 2 x 2 square grid, equal spacing, no overlap. ALL four face front, torso turned slightly toward viewer's LEFT, like a man seated in an office chair at a workstation seen from a slightly high angle. Each must have exactly the same proportions, scale, eye level and hands at keyboard level. Show from very top of hair to lap only. No chair, NO computer, NO keyboard, NO desk, no scenery or ground, no backdrop. Isolated waist-up cutouts with completely transparent alpha PNG, no white halo. Keep arms and hands within each quadrant and ample margin. 
TOP LEFT: fitted black blazer, typing both hands extended in front as if typing on an invisible keyboard (hands are the lowest point in frame) face slightly up, seductive knowing smile.
TOP RIGHT: fitted black blazer, one hand on his cheek, the other at the invisible keyboard, teasing wink.
BOTTOM LEFT: his identical twin in WHITE ivory blazer with same teal shirt, same pose as top left typing with both hands. 
BOTTOM RIGHT: same twin in WHITE ivory blazer, right hand raised in a celebratory fist clearly ABOVE HIS HEAD, other hand extended as if typing, sly smile, looking up. 
Make sure all four heads are exactly the same character with the same brown curly hair. No other objects or effects, letters, marks, framing lines, emblems or shadows. Clear generous transparent gutters separating the four figures.
```
