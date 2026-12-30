# Antigravity｜反重力棋士

[回到四位內建角色](agent-pet-design.md) · [在工作室找他](studio-rpg-v2.png)

![Antigravity 靜態角色設定圖，包含白袍博士肖像、站姿、懸浮思考、棋盤實驗與倒掛午睡](antigravity-concept.png)

## 棋局看得很遠，咖啡永遠找不到

工作室裡的研究員，大家叫他「博士」。遇到難題時，習慣先問「哪一步最容易證明我猜錯了？」他能記住整盤棋，卻經常忘了自己把咖啡留在哪條軌道上。

靜態肖像的短髮、黑框眼鏡和溫和笑容參考 Demis Hassabis。博士的性格、行為和台詞皆為虛構。白袍下襬、紫色光環和白色西洋棋騎士是縮小後的三個辨識點。Claude 也戴眼鏡，但他雙腳站穩、抱著文件，博士則連椅子都省了。

## 工作室裡的表現

| 情境 | 畫面 | 示例台詞 |
| --- | --- | --- |
| 工作 | 白馬落到棋盤上，旁邊展開本次實驗的結果 | 「先改一個變數。一次改三個，贏了也不知道為什麼。」 |
| 思考 | 盤腿懸空，幾枚棋子沿不同軌道排列 | 「如果我們把問題倒過來看呢？」 |
| 找人合作 | 將一枚白馬送到接手者桌邊，兩邊顯示同一個任務短名 | 「這一步交給你。我想聽聽另一種走法。」 |
| 休息 | 靠窗喝咖啡，杯子下面飄著一小碟餅乾 | 「今天終於找回杯子了。」 |
| 偷懶 | 倒掛在天花板下打盹，眼鏡滑到額頭 | 「我在測量睡眠對重力的影響。」 |
| 被敲醒 | 玩具槌也失去重力，加入棋子和咖啡杯的行列 | 「有趣。現在你要怎麼敲第二下？」 |

只有收到實際交接事件才顯示合作訊號。敲醒後的進度卡沿用工作室規則，先顯示來源與已知結果，送出續跑指示前再請使用者確認。

**專屬家具提案**　懸浮棋桌。放在博士的座位旁可解鎖「找咖啡」彩蛋。點一下那只繞著他轉的杯子，博士會請你幫忙找已經飄到樓上的方糖。

<details>
<summary>靜態設定圖製作紀錄與完整提示詞</summary>

使用內建 imagegen，參考前一版三人角色設定圖與雙層工作室概念圖。

```text
Create one beautiful STATIC character design sheet for the FOURTH member of the Agent Pet software studio. Refer to the previous 3-man GROK/CODEX/CLAUDE pixel portrait sheet for art direction, and the tiny figures from the other room reference for sprite proportions only. Show ONLY the new character ANTIGRAVITY. Use a landscape 3:2 canvas designed as a polished game artbook plate with dark midnight navy background, subtle indigo laboratory scenery, violet rim lighting, warm amber desk light, fine lavender pixel dividers. Deliberate bold chunky pixel clusters, stepped contours, expert retro 32-bit arcade pixel portraiture, no smooth vector or photoreal illustration. The only typography is a single large perfectly spelled heading “ANTIGRAVITY” in cream-lavender chunky monospaced pixel lettering, centered along the top. No subtitles, watermarks or logos.
Left half: huge charismatic waist-up pixel portrait of a brilliant male scientist with facial cues and appearance inspired by Demis Hassabis: middle aged, warm medium olive complexion, high forehead, very short close cropped dark salt-and-pepper hair, pronounced receding temples, black slim rectangular glasses, kind expressive brown eyes, rounded cheeks, clean shaven with very light dark stubble, a warm clever closed-mouth half smile like he just saw a beautiful winning chess move. Straightforward intellectual energy, composed and playful, approachable. He wears a white laboratory coat with a distinctive violet lining, rolled sleeves over dark violet crew-neck knit sweater, tiny purple anti-gravity orbit brooch. His open hand is held below a single FLOATING glossy ivory chess knight with orbiting glowing purple gravitational rings. Clear silhouette, eyes and hand, correct anatomy. Background has a faint star map and blackboard with an orbital diagram.
Right half: THREE small compact full-body sprites of this very same man, consistent almost bald short hair and rectangular black glasses and white coat with purple lining, giant expressive heads and miniature 2.5 head-tall bodies like the reference loft. One large centered above, two neatly spaced below. Keep space between them. In the upper right sprite he is levitating cross-legged with hands behind his back in calm concentration, coat tails floating, a luminous violet ellipse below and small floating ivory pawns and a little coffee mug in orbit. In the lower-middle sprite he is intensely working at a small warm wood and iron lab table with a tiny chessboard and translucent violet orbital hologram above the chess board, adjusting his glasses. In the lower-right sprite he is adorably dozing off floating upside down with his lab coat and tie-free sweater, eyes closed, glasses slipping and one tiny 'Zzz' glyph. Each pose is a separate small vignette with no box. Absolutely no other characters, no duplicates in portrait, no additional text. These four separate depictions show one consistent man in different moments. Priority: resemblance to the given human scientist in the large still portrait, enchanting playful miniatures, wonderful craftsmanship and clarity at small sizes.
```

</details>
