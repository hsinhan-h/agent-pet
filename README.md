# Agent Pet · Windows 像素工作室

Agent Pet 是住在 Windows 桌面角落的像素工作室。你可以看到成員工作、散步、聊天，也能點角色查看本機任務進度。

[開啟與操作](#開啟) · [工作室截圖](artifacts/main-0.2.1.png) · [動態預覽](artifacts/room-tour.mp4) · [設計草案](docs/agent-pet-design.md) · [角色美術製作紀錄](docs/character-art-021.md)

工作室成員
----------

四位角色、六個座位。沙發上的「火箭哥」是 Grok 的分身，左下角的「小測」是 Codex 的分身。點角色名看完整設定，點圖片看原圖。

### [Grok](docs/grok.md)｜狂人發明家

| 角色主圖 | 12 格動作圖 |
| :---: | :---: |
| [![穿閃電皮衣、扛著電鑽的 Grok](docs/grok-concept.png)](docs/grok-concept.png) | [![Grok 走路、揮手、工作與翹腳打盹](Assets/Characters/grok.png)](Assets/Characters/grok.png) |

黑皮衣上有道黃閃電，肩上總扛著電鑽。火箭裝完多了一顆螺絲？他說那是下一枚火箭的第一個零件。

> 「槌子歸我了。還有扳手嗎？」

### [Claude](docs/claude.md)｜霸氣執行長

| 角色主圖 | 12 格動作圖 |
| :---: | :---: |
| [![戴方框眼鏡、繫橘領帶的 Claude](docs/claude-concept.png)](docs/claude-concept.png) | [![Claude 走路、審閱文件、思考與午睡](Assets/Characters/claude.png)](Assets/Characters/claude.png) |

灰鬢捲髮、方框眼鏡，橘色領帶一絲不苟。他十秒就能翻到報告最關鍵的一頁，連午睡都抱著文件夾。

> 「剛才是閉門會議。你為什麼帶槌子進來？」

### [Codex](docs/codex.md)｜妖媚天才

| 角色主圖 | 12 格動作圖 |
| :---: | :---: |
| [![戴青綠耳機、穿深色西裝的 Codex](docs/codex-concept.png)](docs/codex-concept.png) | [![Codex 走路、操作筆電、照鏡子與休息](Assets/Characters/codex.png)](Assets/Characters/codex.png) |

Codex 把青綠耳機掛在頸上，敲下最後一個鍵前，總要抬眼對你笑。穿白外套的小測在等你確認時會舉手。

> 「在看螢幕，還是在看我？」

<details>
<summary>看看小測的白外套和兩位 Codex 的桌前動作</summary>

| 小測 · 全身動作 | Codex 和小測 · 打字、托腮與舉手 |
| :---: | :---: |
| [![小測的白外套全身動作圖](Assets/Characters/codex-white.png)](Assets/Characters/codex-white.png) | [![Codex 和小測在桌前的四種坐姿](Assets/Characters/codex-seated.png)](Assets/Characters/codex-seated.png) |

</details>

### [Antigravity](docs/antigravity.md)｜反重力棋士

| 角色主圖 | 12 格動作圖 |
| :---: | :---: |
| [![戴黑框眼鏡、身穿白袍的 Antigravity 與懸浮棋子](docs/antigravity-concept.png)](docs/antigravity-concept.png) | [![Antigravity 走路、吃點心、懸浮冥想與倒掛休息](Assets/Characters/antigravity.png)](Assets/Characters/antigravity.png) |

白袍博士習慣盤腿懸空想棋局，午睡時乾脆倒掛。他記得整盤棋的每一步，卻常忘了咖啡飄到了哪裡。

> 「等我找一下，方糖又飄走了。」

## 開啟

雙擊 `dist\AgentPet\AgentPet.exe`，同一資料夾中的 DLL、JSON 和連線腳本需一併保留。在其他 Windows x64 電腦上使用需先安裝 .NET 10 Desktop Runtime。若以 ZIP 取得，請先解壓縮。

- 初次啟動點「試玩示範」。若已經有本機任務，改從「連線」進入。示範資料不會寫入本機進度，離開示範後金幣與家具回到原本狀態。
- 點人物卡「小測」試試玩具槌、水槍、餵點心和詢問進度。示範工作已結束，可依序確認完成、驗收，再到商店購買家具。選「移動」後點房間中的空位即可放下。
- 點選或右鍵角色開啟人物卡。空地按住拖曳平移，滾輪縮放，點左下角百分比回到全景。拖曳頂欄移動整個視窗。
- 按 M 或右上角的小窗按鈕縮到右下角。迷你模式滾輪調整整間房的大小，點擊可展開，拖曳空地可移動。按 Esc 取消布置、離開人物卡或切換模式。
- 圖釘控制置頂。減號隱藏到系統匣，左鍵點系統匣小屋或再次開啟程式即可還原。右上角叉號會結束程式。

## 自由活動

- 待命幾秒後，角色就會開始散步。到了用餐時段會更常吃點心，晚上偏好休息。到右邊門口上洗手間時會短暫顯示 WC。按成員面板的「暫停」可以停下活動，任務事件仍然接收。
- 選取空閒角色後，右鍵點空地讓他自己走去。也能直接抓起放下，或在人物卡選喝咖啡、找人聊、回座位。休息區有兩個位置，坐滿時可等候或換個地方。請把家具放到不阻擋原有動線的空位。
- 把空閒成員拖到另一位空閒且停下來的同事旁邊，附近空間足夠時就會交談或拌嘴。熟悉度依每對成員分開累積，3 次變成熟人、6 次變成老搭檔。同一對 3 分鐘內只記一次。打開人物卡和日報可以查看紀錄。
- 真實任務優先。收到工作或待處理事件後，成員會回座位。道具只會產生短暫反應，不會核准或重啟任務。縮成迷你視窗仍可自由活動，隱藏到系統匣後則停止模擬。

## 接上本機事件（選用）

啟動時只檢查同名程序，程序數量無法代表任務數。沒有工作事件的角色可以自主生活。實際工作狀態以人物卡和名冊為準。

1. 選定一個固定的解壓縮位置。在「連線」頁複製需要的工具指令貼到 PowerShell，或在執行檔所在資料夾執行下方其中一行。加上 `-WhatIf` 可先看將要修改的路徑。
2. 腳本會合併使用者的 JSON 設定，並在原檔存在時保留帶有 `.agentpet-*.bak` 的備份。它會重排 JSON 格式。使用自訂設定或 JSON 註解時，請先檢查備份。若已登錄，移動或移除 App 前先從**原資料夾**執行移除指令。
3. 重啟對應工具，在 `/hooks` 檢視項目，依工具要求審核或啟用後再開新任務。只會收到之後的事件。支援程度取決於本機工具版本、執行環境與管理員政策。

```powershell
.\Connect.ps1 -Tool Codex
.\Connect.ps1 -Tool Claude
```

移除時只執行對應工具的那一行。

```powershell
.\Connect.ps1 -Tool Codex -Remove
.\Connect.ps1 -Tool Claude -Remove
```

Codex 預設使用 `$HOME\.codex\hooks.json`，Claude 使用 `$HOME\.claude\settings.json`。腳本也會尊重 CODEX_HOME 和 CLAUDE_CONFIG_DIR。參考 [Codex Hooks](https://developers.openai.com/codex/hooks/) 和 [Claude Code Hooks](https://code.claude.com/docs/en/hooks)。

## 資料與限制

- 接收器從標準輸入讀取 Hook JSON，僅將事件時間、工具種類、工作階段 ID、專案資料夾名稱、動作摘要寫入 `%LOCALAPPDATA%\AgentPet\inbox`。不保存對話、指令、檔案內容或工具輸出，不開啟網路服務。App 關閉時已安裝的 Hook 仍會寫入事件，重新啟動後才會匯入。移除 Hook 不會刪除既有進度。
- 成員暱稱、最近 16 筆工作階段事件、獎勵與家具存在同一目錄下的 `studio.json`。本機資料是可讀的 JSON。進行備份時先結束 App。
- 此版以使用者的一輪請求為結算單位。Stop 只代表本輪停止，需人工確認完成才領 10 枚，驗收再領 5 枚。日報按本機時間保留兩筆各自的日期。工作超過 15 分鐘未收到新事件時顯示「狀態未知」。
- Codex CLI 與 Claude Code 使用選用的 Hook。Grok 和 Antigravity 只偵測同名程序。房間有六個固定座位，多餘的工作階段列在相同工具的人物卡中。尚無精準跳回終端機、發送續跑、生成式對話或實際操作其他工具的功能。
- 四位角色的頭像直接取自設定圖，房間內的動作依圖補繪。Codex 和小測分別穿深色及白色外套，回到電腦桌有專屬坐姿。生活依時間和可用位置選擇，台詞為本機腳本。移動中可能短暫交錯。商店提供三款可移動家具。自由換裝與擴建仍是後續項目。

## 開發與驗證

0.2.1 使用 WPF 和 .NET 10。在具備 .NET 10 SDK 的 Windows 使用 PowerShell 執行。

```powershell
dotnet run --project AgentPet.csproj
.\Build.ps1
```

Build.ps1 會編譯、在專案 artifacts 內使用隔離的設定與模擬事件驗證 Hook 安裝和移除、存檔、任務結算、系統匣視窗及渲染，再輸出 ZIP。測試不會修改已安裝工具的設定。實際使用中的 Agent 與雲端功能不在自動測試範圍內。
