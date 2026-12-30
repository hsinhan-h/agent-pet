# Agent Pet｜像素工作室

產品設計草案 v0.3 · Windows 桌面 App

## 四位內建角色

點選名字查看角色設定，點圖片開啟原尺寸設定圖。

| [Claude](claude.md) | [Codex](codex.md) | [Grok](grok.md) | [Antigravity](antigravity.md) |
| --- | --- | --- | --- |
| [![Claude](claude-concept.png)](claude-concept.png) | [![Codex](codex-concept.png)](codex-concept.png) | [![Grok](grok-concept.png)](grok-concept.png) | [![Antigravity](antigravity-concept.png)](antigravity-concept.png) |
| 上方中央 · 橘領帶 | 左下兩席 · 青綠耳機 | 左上工具桌、右下沙發 · 黃黑外套 | 右上實驗室 · 白袍紫光環 |

## 工作室總覽

在原本的工具裡工作，從桌面右下角看見團隊的動態。每次完成任務，工作室都能多一點屬於你的樣子。

![俯視像素工作室，五位成員工作中，一位休班成員正在沙發打盹](studio-rpg-v2.png)

左下穿白西裝的 Codex 正在等你回覆。右下穿閃電皮衣的 Grok 分身今天休班。兩人都能互動，只有前者有待處理的工作。

[新版原圖](studio-rpg-v2.png) · [對照舊版](studio-rpg.png)

## 已選定的體驗

| 面向 | 設計 |
| --- | --- |
| 常駐視窗 | 縮小後保留俯視像素房間、家具及所有在勤分身。休班成員隨機出現。 |
| 自由探索 | 俯視 RPG 地圖。展開後以滑鼠拖曳地圖、直接操作物件，沒有玩家化身。 |
| 任務來源 | 使用者從原工具啟動任務。桌寵顯示進度，點角色可跳回對應工作位置。 |
| 同時執行 | 每個獨立任務有自己的分身。分身下班後永久保留，可個別命名、換裝、指定座位。 |
| 角色互動 | 工作、思考、休息、偷懶及合作都有不同表現。敲醒會顯示進度，續跑前由使用者確認。 |
| 成員關係 | 每對分身可發展自己的關係，影響合照、碰面台詞與共同休閒活動。 |
| 角色素材 | 使用內建角色，個別換裝。衣櫃不提供外部角色匯入或照片生成功能。 |
| 輕度養成 | 完成工作自動入帳，使用者驗收後再發額外獎勵。自己購買家具和服裝、布置並決定何時擴建。 |
| 對話 | AI 依據真實工作內容及角色個性產生台詞。預設只用本機事件摘要，取得更多細節前需由使用者授權。 |
| 經營規模 | 從單間工作室起步，逐步擴建成一整間公司。由玩家決定房間用途和擴建順序。 |
| 自主生活 | 成員會自行吃飯、上廁所、喝咖啡、吵架與休息。房間依早晚與節慶變化。 |
| 聲音 | 第一版全程靜音，包含道具、通知、語音及背景音樂。 |
| 每日工作報告 | 在桌寵內回顧當天成果、待處理事項、金幣收支與工作室趣聞。 |

## 一次完整的使用情境

以下使用虛構的專案事件與示例金額，正式版依資料來源能提供的內容呈現。

1. 你在 VS Code 開三個 Codex 任務。三位分身進門，依序坐到 API、UI、TEST 工作桌。即使任務更新，座位也維持不變。
2. TEST 舉起黃牌。滑過角色可見「登入測試 · 已通過 8 項 · 1 項失敗 · 3 項未執行」。點任務標籤跳回對應的終端機，點對話泡泡則留在桌寵內。
3. 你問「哪裡出問題？」本機摘要只記載第 9 項失敗。你同意這次讀取該項錯誤輸出後，他補充「第 9 項預期 401，實際拿到 200。原因我還沒查到。」下方附上對應的事件時間。
4. 若該任務已停下且可以接收指示，敲醒後可預覽「請查明第 9 項失敗原因並重跑登入測試」。確認目標和文字後才送出。若仍在執行，只顯示狀態。
5. 收到任務成功的事件，先入帳 10 金幣。你查看報告並按「驗收成果」，再領 5 金幣。加上原有的 5 枚，剛好能為這位分身買一盞黃銅桌燈。入夜後它會自動亮起。

## 分身是長期成員

角色檔案記住名字、造型、偏好座位及完成紀錄。任務另存工具來源、專案、工作階段和當前狀態。改名、換裝或移動座位都不影響任務跳轉。

例如三位 Codex 可以分別叫「阿墨」「青」「小測」。小測戴黃帽，坐在一樓窗邊。任務結束後他收工休息，黃帽和窗邊座位仍然屬於他。隔天接手另一個專案時，他保留外觀，對話只使用當前任務獲准的資料。

建議同一任務重連時找回原分身。新任務優先安排同工具、同專案的空閒成員，可手動改派空閒成員或建立新分身。這只調整桌寵顯示，不會把工作轉交給其他模型。

### 誰會出現在房間

- 所有在勤分身必定出現，包含執行中、等你回覆、等授權及尚未處理的卡關任務。五人是示例，第六人上工時也立即入場。
- 休班成員從名冊隨機出現。建議依空間餘裕安排，優先使用沙發、咖啡機等休閒區。正在對話或被提起的人，等互動結束後才離場。離場只影響畫面，角色檔案、關係、服裝與指定座位都保留。
- 展開時拖到別處不會把角色拉回鏡頭。建議在畫面邊緣保留待處理任務提示，點一下定位對應角色。縮回時恢復全室總覽。

## 俯視工作室與滑鼠操作

從上方看進同一個平面，中央討論桌周圍保留環形走道。向右擴建可直接拖曳到相鄰房間。若購買其他樓層，建議點樓梯或樓層標籤切換。沒有需要跟隨或走到指定位置的玩家角色。

### 操作提案

| 滑鼠操作 | 結果 |
| --- | --- |
| 按住空地拖曳 | 平移地圖。拖曳窗框把手才會移動桌寵視窗。 |
| 滾輪／點總覽 | 以游標位置縮放／回到全室視角。 |
| 輕點角色 | 直接回到原任務。休班角色則打開人物卡。 |
| 點對話泡泡／右鍵角色 | 留在桌寵內聊天／開啟互動選單。 |
| 按住角色並拖動 | 提起該分身。超過拖動距離後，放開滑鼠不會觸發跳轉。 |
| 布置模式拖家具 | 移動家具並標出占用格。擋住出入口或唯一通道時提示調整。 |

### 七種互動

| 玩法 | 房間裡的反應 |
| --- | --- |
| 提起角色 | 抓起時雙腳懸空，地上顯示可落地的位置。 |
| 丟到家具上 | 落在沙發會彈一下，落在床上鑽進被窩，落到別人的座位會被主人盯著看。 |
| 玩具槌 | 觸發專屬反應和進度卡。休班角色只有玩笑，沒有續跑按鈕。 |
| 水槍 | 被噴到的角色撐傘、閃避或拿毛巾擦眼鏡。 |
| 餵食 | 把點心拖給角色。熟識的搭檔在附近時，可能會分一半給對方。 |
| 抓回工位 | 放回自己的桌前，角色坐好並顯示最新狀態。暫停的任務仍維持暫停。 |
| 角色碰撞 | 把一人放在另一人身旁，依兩人關係觸發對話。一般擦肩而過時偶爾打招呼。 |

拖放只改變當下演出，指定座位要在人物卡另行變更。放到牆外或無效位置會回到最近可站立的地板。所有道具都不會直接執行指令、代表使用者授權或改派任務。

## 分身之間的關係

關係記在兩位具名成員之間。例如「阿墨」和「火箭哥」可以是歡喜冤家，另一位 Codex「小測」和同一位火箭哥可以是默契搭檔。改名換裝不會洗掉共同回憶。

建議把熟悉程度和相處方式分開。從「初識」到「熟人」再到「老搭檔」，可以一路互虧，也可以一起安靜下棋。關係卡顯示最近共同經歷與已解鎖的互動。

| 共同經歷 | 可以解鎖的演出 |
| --- | --- |
| 第一次有紀錄的任務交接 | 在中央桌傳遞文件，留下「第一次交棒」回憶 |
| 休息時多次碰面、分享點心 | 見面幫對方留一杯咖啡 |
| 一起完成多次有紀錄的合作 | 專屬擊掌、雙人合照或聯手捉弄第三位同事 |

角色交情只影響演出。社交台詞不寫進工作紀錄，關係升級也不會讓分身讀取對方的任務內容。建議同一對角色的碰撞台詞設冷卻，避免反覆拖放洗關係。

## 房間與輕度養成

### 平時與裝潢分開操作

- **常駐模式**保留在勤成員、當下來訪的休班成員與家具，平時只顯示需要注意的符號。滑過才顯示任務短名和最近動作。房間外的透明區域讓滑鼠穿透。
- **展開模式**從房間側邊打開工作紀錄、角色對話或衣櫃。縮回去時保留原座位與工作狀態。
- **布置模式**顯示地板格線。從商店或倉庫拖曳家具，可以旋轉、收回、復原及預覽日夜效果。按下「套用」才儲存。布置期間仍會接收任務提醒。
- **擴建模式**由玩家挑選可購買的空間。先預覽可用面積、金額及原有家具位置，確認後擴建。空間不足時提供臨時工作桌，不以金幣限制能監看的任務數。

### 從小房間到一間公司

下表為建議的成長路線。玩家可以先打造喜歡的空間，沒有強制的員工人數或房間解鎖順序。

| 階段 | 空間 | 新增的生活場景 |
| --- | --- | --- |
| 單間工作室 | 共用長桌、咖啡壺、簡易餐桌、休息椅、通往共用洗手間的門 | 成員輪用咖啡壺，在同一張桌子吃飯、討論和拌嘴 |
| 分區辦公室 | 購買相鄰房間，隔出工程區、茶水間和會議室 | 同事在茶水間碰面，真正有交接任務時能相約到白板前 |
| 完整公司 | 擴建樓層，自由安排主管室、實驗室、員工餐廳及休息區 | 不同部門的成員共進午餐，晚上能到主管室翻閱日報 |

建議各樓層共用一份任務名冊。縮小後若有多層，顯示目前樓層及跨樓層的在勤成員列。點選成員可定位，其他樓層需要回覆時也會顯示提示。買房、移動家具或拆除隔間都不會中斷工作。

### 輕度養成的試算

建議先用簡單價格測試節奏。每個完成的任務自動入帳 10 金幣，第一次驗收通過另加 5。桌燈 20、耳機 40、工作桌 80、擴建 200。若從零開始、不先消費，最快完成並驗收 14 個任務可擴建一次。金額都可調整。

每個任務分別記錄「完成獎勵」和「驗收獎勵」，各最多發放一次。重送完成通知、反覆驗收或重新開啟 App 都不重複入帳。選「需要修改」時保留已入帳金額，改完驗收後再給加成。來源只回報「本輪結束」時，先讓使用者確認是否完成。驗收與執行權限分開，領獎不會送出任何工作指令。

衣物與家具改變外觀、台詞及休息動作。提案中沒有飢餓值、連續登入懲罰或影響真實工作的能力加成。

## 角色與衣櫃

以成年男性的美式工業像素風為目前提案。縮小時靠剪影、配色和道具辨識，展開時用頭像表現眼神及表情。以下為原創人物設定。

| 角色 | 小尺寸辨識點 | 個性與工作習慣 | 被敲醒時的反應 |
| --- | --- | --- | --- |
| [Grok](grok.md) | 黃黑皮衣、閃電、工具箱 | 叛逆發明家，喜歡把問題拆開來看 | 從椅背彈起，伸手搶槌子 |
| [Codex](codex.md) | 青綠耳機、開領襯衫、側坐 | 妖媚、自信、說話帶點戲謔 | 摘下一側耳機，挑眉示意你看結果 |
| [Claude](claude.md) | 琥珀色領帶、方框眼鏡、文件夾 | 沉著的主管，先講結論再列風險 | 慢慢摘下眼鏡，指向等你決定的文件 |
| [Antigravity](antigravity.md) | 白袍、紫色軌道、懸浮白馬 | 反重力棋士，擅長用小實驗排除假設，說話溫和又愛開冷玩笑 | 倒掛著扶正眼鏡，認真指著飄走的槌子 |

衣櫃可調整髮型、上衣、配件、手持道具與色系。保留可開關的工具徽章與任務短名，避免換裝後認錯分身。預覽時同時顯示角色近照和桌面實際尺寸。

## 對話與任務控制

**日常台詞**可以很有個性。**工作回報**要能回到原始事件。相同的工作紀錄可以有三種口吻。

### 資料授權

1. 預設在本機整理事件類型、時間、任務狀態和已知結果統計。預設不讀取完整對話、程式碼或終端機原文，也不自動把摘要送到雲端。建議有本機模型時用它產生台詞，沒有時先用事件模板回報。
2. 摘要不足時先告知缺少什麼。要求授權的卡片列出任務、資料範圍、用途與處理位置，提供「僅允許這次」和「維持摘要」。拒絕後仍可查看原摘要或回原工具。
3. 讀取本機細節與傳送資料至外部服務分別取得同意。一次性資料不寫進永久角色檔案，也不沿用到其他任務或分身。查詢進度不觸發續跑。

### 角色口吻示例

> 已知紀錄：12 項測試通過，沒有部署事件。
>
> Grok「十二個全過。火箭點火前，還差部署這一步。」
>
> Codex「十二個全綠。想看我再表演一次，還是先看報告？」
>
> Claude「十二項通過。部署狀態尚未確認。」

- 對話預設綁定選中的分身，頁首顯示專案、任務和最後更新時間。其他分身即使在同一資料夾，也不混用紀錄。
- 「正在做什麼」「卡在哪裡」「改了哪些檔案」優先用已知事件回答，並可展開查看依據。沒有總數就不畫百分比，無法確認時標記未知。
- 「思考」使用來源提供的狀態或對外可見的規劃摘要。沒有更新時顯示最後事件時間，不能據此判定偷懶、失敗或需要續跑。
- 合作動作只代表有來源可查的委派或交接。休息時的閒聊屬於角色演出，不寫入工作紀錄。
- 點擊槌子只觸發演出和進度卡。確認續跑前，再核對工具、專案、任務、目前狀態及待送文字。若狀態已變或找不到原工作階段，取消傳送並提供回到原工具的入口。權限核准留在原工具處理。

## 角色的一天

角色能自己安排活動，不需要玩家餵食或照顧。下列是可能發生的一天，實際時間與同伴依工作狀態、場地和彼此關係而變化。

| 時機 | 自主行為示例 |
| --- | --- |
| 到班 | Codex 先去倒咖啡，順手替熟悉的同事留一杯。咖啡機有人使用時會等候或改做別的事。 |
| 午休 | 空閒成員找座位吃飯。有人獨處，有人揪朋友併桌。 |
| 短暫離席 | 角色上廁所時走到洗手間，門牌切換為使用中。原座位留有可點擊的狀態牌，回來後恢復。 |
| 碰面 | Grok 和 Claude 為了最後一塊披薩吵架。博士默默把它切成兩半。 |
| 收工 | 有人伸懶腰、睡沙發或相約下棋，休班成員依出勤規則輪替。 |

**真實工作優先。** 執行中的任務保留工作標記，長時間休閒優先安排給空閒成員。若角色正在吃飯或離席時收到待回覆事件，立即顯示可點擊的任務提示，無須等演出結束。吵架不會導致工作失敗，休息不扣金幣，也不新增照護負擔。

**靜音提示。** 等待回覆時舉起問號牌，等待授權時顯示鎖頭，失敗時顯示驚嘆號和原因，完成時打勾。滑過符號可讀取文字，重要提示保留到處理完畢。角色對話使用短氣泡，遇到工作提示時讓出位置。

## 日夜與節慶

依電腦當地時間切換光線。早晨拉開百葉窗，傍晚打開桌燈，深夜只保留工作中的螢幕及走道燈。支援手動固定時段。深夜工作中的角色仍會照實顯示工作狀態。

節慶優先套用窗景、門飾、燈串和角色配件。春節可掛燈籠，中秋可賞月，年底可擺聖誕樹。玩家能關閉主題。節慶結束後還原原有布局，保留已取得的收藏品。

## 每日工作報告

建議由 Claude 主持，點桌邊的帳本即可查看。當天不必有 Claude 任務，也不需要啟動新的 Agent。報告按電腦當地日期彙整，當日可隨時查看，跨日後保留歷史。若 App 關閉，重新開啟時根據本機已有的事件補算。沒有可用紀錄的時段明確標示，避免誤報為沒有工作。

### 日報示例（模擬資料）

> **Claude 的下班簡報**
>
> 今天完成了 8 件，6 件已驗收。下班前先看一下小測的登入測試，他正在等你選擇測試環境。

| 工作紀錄 | 今日摘要 |
| --- | --- |
| 需要你處理 | 1 件等待回覆 · 小測／登入測試 · 可跳回原工具 |
| 今日完成 | Codex 4 件、Claude 2 件、Grok 1 件、Antigravity 1 件 |
| 驗收 | 今日完成的 8 件中，已驗收 6 件，待驗收 2 件 |
| 金幣 | 完成 +80、驗收 +30、購買桌燈 −20，今日淨增加 90 枚 |

**工作室趣聞（遊戲事件）**　Grok 和 Claude 今天第一次一起吃午餐。他們花了十分鐘決定誰洗盤子。

### 報告計算規則提案

- 以任務識別碼搭配來源去重，完成算在完成日，驗收加成算在首次驗收日。昨天完成、今天驗收的任務列為「補驗收」，不重複算入今日完成數。金幣收支直接核對帳本。
- 工作數字只取自本機事件摘要。點選項目可查來源，查看額外內容沿用單次授權。沒有可靠的檔案統計或總進度時省略該欄。
- 趣聞來自角色生活紀錄，與實際成果分開。不把偷懶、爭吵或休息當成績效。日報預設只在 App 內顯示。

## 建議先驗證的內容

1. 在 VS Code 終端機開三個獨立 Codex 任務。即使兩個使用相同專案，也要各自回到正確的終端機。桌寵仍為獨立 Windows App。
2. 模擬任務執行中、等待回覆、等待授權、失聯與已完成。測試敲醒、取消、確認及原終端機已關閉等情況，確保不會誤送。
3. 以相同完成事件重送兩次、重複驗收並重開 App，確認合計只領 15 枚。給三個分身不同名字、衣服及座位，重開後逐一確認配置。
4. 讓兩個分身同時回答進度問題，核對來源、時間和數字。只授權其中一位讀取單次錯誤，確認另一位無法引用內容。切換夜景和節慶後，確保所有角色與提示仍可辨認。
5. 建立 30 人名冊並讓 5 人上工。反覆輪替休班成員，確認 5 人始終在場。啟動第 6 個任務，確認立即出現；拖遠地圖後能定位等待回覆的人。
6. 分別拖曳地板、角色、家具與窗框，確認四者互不干擾。逐一試玩七種互動，確認沒有誤跳視窗或送出指令。讓兩位 Codex 分別與同一位 Grok 互動，確認關係各自保存。

<details>
<summary>新版工作室人物調整與完整提示詞</summary>

使用內建 imagegen 編輯原工作室圖，依序附上 Claude、Codex、Grok、Antigravity 的設定圖。保留人物所在區域，放大人物並依設定圖修正臉型、神情、衣著與姿勢。

```text
Edit the first image (the square overhead cozy pixel office) for character fidelity. Static pixel art concept still, square. Keep that exact room composition, near-top-down camera, floor, lighting, architecture, furniture and six positions. REPLACE the six generic little people with meticulously accurate, much more expressive and detailed mini characters taken directly from the FOUR model sheets in images 2–5. Match the ADULT facial features and poses of the full-body little pixel men on the RIGHT halves of those sheets especially. Allow about 35% LARGER characters than the original room so their likeness reads. Faces should have detailed brows, visible noses, smiles, eyelids, cheek highlights and shadows like the reference sprites. No dot eyes, no generic children's faces. Cohesive refined high-res 32-bit pixel art with sharply stepped pixel clusters. Make each character look almost copied from their own reference sheet and fully integrated into this single overhead floorplan at the workstations; heads roughly 1/3 of body height, each standing man about 21% of the canvas height. Prioritize face accuracy over tiny details on furniture. 
TOP LEFT: GROK (image 4, use the rocket bench pose). Broad strong man, huge mischievous toothy grin and angled eyebrows, swept up and back brown quiff with golden streak, sturdy square stubbled jaw, flared black leather jacket with big YELLOW lightning emblem, powerful arms and work boots. Wrench in hand, repairing a red-tipped silver model rocket at the workbench. Show his grin clearly.
TOP CENTER: CLAUDE (image 2, copy his full body arms crossed sprite). Stern mature CEO, lifted chin, imperious frown, broad dark curly hair WITH SILVER TEMPLES, black rectangular glasses. Double breasted chocolate brown suit with gold buttons, orange tie, arms folded across chest holding a clearly visible bright orange file under his arm. Standing on the red rug before the whiteboard. Make him look identical to the boss on his character sheet.
TOP RIGHT: ANTIGRAVITY (image 5, copy his levitating cross-legged sprite). Balding short salt and pepper hair, high forehead, black rectangular glasses, mature scientist, eyes closed blissfully, head tipped upwards, long white lab coat, purple sweater, floating cross-legged above his violet ellipse with small white chess pawns in orbit.
LEFT LOWER TWO DESKS: two clones of CODEX (image 3). Slim young adult male, short artfully tousled tight brown curls, half-lidded blue eyes, raised eyebrow, a seductive self-satisfied sideways smirk. Both MUST have big glowing turquoise headphones RESTING ON THEIR NECKS. At upper desk, mirror the sheet's typing sprite, side-sitting turning his face to look at us with that trademark smile. Black fitted blazer, low open TEAL collared shirt and thin silver necklace. At the bottom desk the SAME unmistakable face but a WHITE fitted blazer over teal open shirt and silver necklace. Raise one hand with the little amber exclamation mark. Do NOT cover faces with hair. Both wearing a tailored blazer, no hoodies.
LOWER RIGHT: the other GROK (image 4) napping on mustard sofa, same mature square jaw, unmistakable swept-back quiff and black leather jacket with yellow bolt patch, cheeky satisfied grin, both hands behind head, chunky black boots resting on couch, tiny Zzz.
Preserve central map table, empty walkways, café, plants, bottom exit, chessboard, workshop areas. Keep all six characters visible. No other people, no character panels, borders, titles, captions, floating portraits or names. Output only the edited room scene.
```

</details>

<details>
<summary>舊版俯視工作室概念圖製作紀錄與提示詞</summary>

內建 imagegen，使用初版房間與博士設定圖作為視覺參考。主圖為靜態概念圖。

```text
Static pixel art concept illustration. Revise the last room illustration using the previous Antigravity character sheet for the scientist's design. KEEP the wonderful warm light, six characters, furniture groups, pixel art craft, square framing and floorplan of the room, but REBUILD it from a much steeper overhead RPG map viewpoint. Orthographic camera pointing DOWN at floor at 65 degrees from horizontal. Show predominantly TOP SURFACES of every object, tops of heads, deep tabletops, large visible top of the couch cushions, low cutaway walls all four sides, no tall walls. Windows on north wall should be only a thin strip. Overhead classic 2D tile-map RPG, strictly square grid floor with tile-sized walkable path behind desks, north is up. NOT side view, NOT isometric, no vanishing point. Use the center more, put an angled paper plan and pencils on a small low square wooden collaboration table on the rug, while keeping traversable space all around. 
Keep the same six chibi sprite adults in their areas. Important correction: replace the young purple haired person at the NE with the middle-aged, balding black rectangular glasses, white coat and purple sweater lab scientist with receding closely cropped dark hair from the dedicated character sheet; let him float over his purple ring next to his chessboard. At NW the black and yellow jacket mechanic, north center the serious orange-tied suited boss. At SW two teal headphone programmers, one in black typing and one in white raising a hand with yellow exclamation symbol, and at SE one black and yellow casual hoodie napping on the mustard sofa. Make sure to show all these actions clearly. All six figures at the same miniature scale. Include coffee station, telescope, small rocket, books, plants, and 2 exits, right and bottom. No interface, no lettering or labels except the one exclamation and tiny Zzz.
```

</details>

7. 從單間擴建到多層，讓成員在其他樓層用餐、排隊和休息。模擬離席時收到待回覆事件，確認靜音、縮小狀態下仍可直接找到正確任務。
8. 測試跨日驗收、重複通知、離線後重開與沒有 Claude 任務的日期。核對日報數字和金幣帳本，確認社交演出不會影響統計。

此文件描述產品體驗。各工具能提供的事件、視窗定位及續跑功能尚待實機驗證。
