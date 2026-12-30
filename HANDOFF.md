# Giang Hồ Ký — bàn giao phiên phát triển

**Đọc nhanh** · Day 2, đã hoàn thành đến **9G.2B**. Nhiệm vụ tiếp theo là **Product Management** (mục 7). Khi quay lại Unity, tiếp tục từ 9G.2C. Không làm lại hoặc yêu cầu test lại các bước đã đạt.

## 1. Mục tiêu và đầu ra

Bài tập 03 Mini Wuxia RPG, 7 ngày làm việc (56 giờ). Nhãn Day 1/2 là mốc hướng dẫn, chưa có số giờ thực dùng. Unity/C#, game 2D võ hiệp Á Đông ưu tiên thao tác qua UI, tham khảo Tale of Immortal ở mức ý tưởng. Ưu tiên một vòng chơi hoàn chỉnh, dễ hiểu, không cần 3D hay hoạt ảnh phức tạp.

- Vòng chơi đã chốt ở mục 7. README.md là bản nháp, không bắt buộc dùng các nguyên liệu cũ.
- Đề yêu cầu chỉ số, khám phá, chiến đấu, sự kiện, vật phẩm, túi đồ, trang bị, shop và giao dịch, tăng sức mạnh, đánh đổi rủi ro/phần thưởng, độ khó tăng dần, lưu và khôi phục. Giao diện nhất quán, phân cấp rõ, phản hồi khi thao tác bị từ chối, hỗ trợ nhiều độ phân giải và tự hướng dẫn người mới.
- Bàn giao source Git, build Windows, mô tả ngắn gameplay và hệ thống. Dùng placeholder hoặc asset có giấy phép phù hợp. Kiểm tra giấy phép font/asset trước khi phát hành.
- Chấm điểm UI/UX 30%, gameplay 25%, code và mở rộng 25%, ổn định và toàn vẹn dữ liệu 10%, phân tích và giải quyết vấn đề 10%. Người dùng phải hiểu và giải thích được code.

## 2. Quy tắc làm việc bắt buộc

1. Trao đổi **tiếng Việt**, hướng dẫn như người hướng dẫn Unity. Người dùng tự thao tác Editor, nhập code, test và quản lý Git. Chỉ đọc repo để kiểm tra. **Không tự sửa project, scene, script, Git, commit hay push** nếu chưa có yêu cầu riêng. Quyền tạo HANDOFF.md lần này chỉ dành cho file này.
2. Đi từng bước nhỏ, 3–5 thao tác setup hoặc 1–2 script liên quan mỗi lần. Nêu mục tiêu, đường dẫn, phần thay đổi, code, Inspector, test và kết quả mong đợi. Dừng chờ người dùng xác nhận rồi mới sang bước kế. Debug từng lỗi. Không gửi cả lộ trình code trong một lượt.
3. Mỗi lần tạo, sửa hoặc tối ưu, **gửi toàn bộ nội dung hoàn chỉnh của từng script bị tác động trong chat**. Nêu rõ file mới, thay đổi và giữ nguyên. Với file cũ, đánh dấu vùng sửa bằng `// [NEW]`, `// [MODIFIED]`. Đọc bản local mới nhất để giữ thay đổi của người dùng. Không gửi riêng đoạn vá. Gợi ý commit ở mốc đã test, người dùng tự commit.
4. Không tự thay kiến trúc, thông số hay quyết định gameplay. Không đổi tên field serialize, enum đã lưu, namespace, GUID hoặc liên kết prefab tùy tiện. Nếu chưa chắc, kiểm tra code, asset, scene và README trước khi kết luận. Phân biệt kiểm tra tĩnh với kết quả chạy Unity. Không nhận đã chạy test nếu chỉ đọc file.
5. C# theo namespace `GiangHoKy.Character`, `GiangHoKy.Combat`, `GiangHoKy.UI.Common`, `GiangHoKy.UI.Combat`, `GiangHoKy.Testing`. PascalCase cho type, property và method, camelCase cho field private. Dùng [SerializeField] private, property chỉ đọc/private set, chú thích tiếng Việt ngắn cho hàm chính. Hạn chế Singleton, không thêm framework nếu chưa cần.
6. ScriptableObject chứa cấu hình, không ghi HP/MP runtime lên asset. Logic C# tách MonoBehaviour UI. UI dùng event, Bind/Unbind và hủy đăng ký đúng vòng đời, không polling Update để dò chỉ số. Chỉ CombatSystem quyết định lượt và kết quả. UI không tự tính lại công thức hay tự trừ HP. Đăng ký Button bằng C#, tránh gán OnClick trùng trong Inspector.

## 3. Trạng thái repo local khi bàn giao

- Root `C:\Workspace\C#\Wuxia`. Origin https://github.com/stylealilv/Wuxia_RPG_Giang_Ho_Ky.git . Nhánh main, HEAD `b880814` (khung kết quả và thống kê 9G.2B), trước đó `800b85a` (tích hợp Combat UI), trước đó `d39f04a` (layout và prefab), `aa39d7c` (combat và công cụ chơi thử), `a1acbb0` (pattern và intent). Git không báo lệch origin/main local, chưa fetch.
- Commit `800b85a` đã thêm HANDOFF.md, cả 6 script UI trong cây dưới và các .meta, sửa CombatActionButton.prefab, scene và 3 font SDF. Asset Enemy_HuyetLang_01d.asset cũ đã bị xóa trong commit đó.
- Commit `b880814` đã sửa 4 file gồm `Assets/_Project/Scene/GamePlay.unity`, `Assets/_Project/Fonts/BeVietnamPro-Bold SDF.asset`, `Assets/_Project/Fonts/BeVietnamPro-Regular SDF.asset` và `Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Fallback.asset`. Sau commit, Git vẫn báo cả 3 font SDF có thay đổi chưa stage. Scene không còn diff. 9G đến nay chỉ dựng UI, chưa thêm script. Lần bàn giao này chỉ sửa HANDOFF.md, không stage. Kiểm tra lại git status và git log -1 khi tiếp tục vì người dùng tự quản lý Git.
- Unity **6000.6.8f1**, uGUI 2.6.0, TMP, Input System 1.20.1, EventSystem dùng Input System UI Input Module. Build Settings bật MainMenu rồi GamePlay. MainMenu có sẵn một số đối tượng như StartButton, ResumeBtn, chưa xác nhận luồng menu hoàn chỉnh.
- Đường dẫn thực dưới `Assets/_Project/` (thư mục **Scene** số ít). Danh mục 20 file C# hiện có, bỏ đuôi .cs trong cây dưới đây.

```text
Scene/                 MainMenu.unity, GamePlay.unity
Art/                   UI_WhiteSquare.png
Audio/
Fonts/                 BeVietnamPro-Regular và Bold (.ttf và SDF.asset)
Data/Characters/       Player_BaseData.asset
Data/Enemies/          Enemy_HuyetLang.asset, Enemy_ThachYeu.asset
Data/Configs/          CombatConfig.asset
Prefabs/UI/Combat/     CombatActionButton.prefab
Scripts/
  Character/           CharacterDataSO, CharacterStats, EnemyDataSO
  Combat/              CombatConfigSO, CombatTypes, CombatSystem,
                       DamageCalculator, EnemyActionData, EnemyBehavior
  Debug/               CharacterStatsTester, DamageCalculatorTester,
                       EnemyBehaviorTester, CombatSystemTester, CombatPlayground
  UI/Common/           StatBarUI, CharacterInfoUI
  UI/Combat/           EnemyIntentUI, CombatLogUI, CombatActionButtonUI, CombatUIController
```

## 4. Kiến trúc và quyết định gameplay đã áp dụng

- Turn-based 1v1, Player đi trước, một hành động mỗi lượt, không giới hạn thời gian. Intent công khai để người chơi lựa chọn chiến thuật. Pattern cố định dễ cân bằng trong 56 giờ. EnemyDataSO kế thừa CharacterDataSO, lưu actionPattern và orbReward. EnemyBehavior giữ index riêng từng trận, đọc Intent không tăng index. Charge báo trước HeavyAttack kế tiếp, không nhân hệ số lần nữa. Guard của Enemy giảm sát thương Player ngay lượt đó.
- CharacterStats lưu HP, MP, ATK, DEF. OnHPChanged/OnMPChanged truyền current và max, OnDied báo tử trận. Clamp tài nguyên, không hồi sinh bằng Heal. TakeDamage, Heal và RestoreMP trả lượng thực tế. Giữ cùng instance Player giữa các trận, Enemy tạo mới.
- Player_BaseData đang lưu tên **Vô Danh**, HP 100, MP 50, ATK 15, DEF 5. “Lãng Khách” trong ví dụ và test log là chuỗi mẫu, không tự đổi asset. Huyết Lang 45/0/12/2, đánh thường → thường → trọng kích, 15 Orb. Thạch Yêu 65/0/15/12, thủ 60% → thường → tích lực → trọng kích 2.5x, 25 Orb. Orb hiện là dữ liệu, chưa cộng vào ví.
- DamageCalculator dùng ATK × multiplier × K/(K+DEF) × (1−reduction), làm tròn cuối, tối thiểu 1 cho đòn hợp lệ trừ miễn nhiễm. K mặc định 50 trong CombatConfigSO.cs, file CombatConfig.asset đã đọc chưa có dòng defenseConstant riêng. Không kết luận giá trị runtime khác nếu chưa kiểm tra Inspector. Không thêm RNG ở giai đoạn này.
- CombatConfig hiện đánh thường 1x hồi 5 MP, Skill 2x tốn 20 MP, Guard giảm 70%, hồi 10 MP khi thực sự giảm sát thương và còn sống. Thiếu MP không mất lượt. Victory giữ HP và hồi **30% MaxMP** tối đa phần còn thiếu. Escape giữ HP/MP, không thưởng, có thể cấm bằng canEscape. Defeat HP 0. Chưa có cơ chế hồi sinh ngoài reset test.
- CombatTypes gồm CombatState (None, PlayerTurn, EnemyTurn, Victory, Defeat, Escaped), PlayerActionType (NormalAttack=0, Skill=1, Guard=2, Escape=3), CombatActionResult (Success, InvalidState, NotEnoughMP, EscapeNotAllowed, InvalidAction). **Chưa có Item trong enum**.
- new CombatSystem(config) → StartCombat(player, enemyData, canEscape) → TryPerformPlayerAction(action) → chỉ khi State == EnemyTurn mới ResolveEnemyTurn(). Tách hai bước để đọc log và chạy animation. Không phản công sau kết liễu. OnStateChanged và OnTurnStarted thông báo UI. GetEnemyIntentDamage(true) dự báo khi thủ. LastPlayerDamage/LastEnemyDamage là HP thực mất, VictoryMPRecovered tách khỏi LastMPRecovered.

## 5. Scene và giao diện

MainCanvas Screen Space Overlay, Scale With Screen Size 1920×1080, Match 0.5. Các panel cao 18/54/10/18%. Be Vietnam Pro Regular/Bold, nền nâu đen, viền vàng đồng, HP đỏ, MP xanh. Art nhân vật và icon còn placeholder. Giữ DebugTools tắt khi thử UI.

```text
MainCanvas/CombatPanel
  HeaderPanel
    PlayerInfo (CharacterInfoUI) → PlayerNameText, PlayerRealmText, PlayerHPBar, PlayerMPBar
    TurnInfo → TurnLabelText, TurnNumberText
    EnemyInfo (CharacterInfoUI) → EnemyNameText, EnemyRankText, EnemyHPBar
  BattleArea
    BackgroundImage, BackgroundOverlay, PlayerContainer, EnemyContainer, EffectContainer
    EnemyIntentPanel (EnemyIntentUI) → AccentBar, IntentIcon, IntentNameText,
                                     IntentDescriptionText, IntentDetailText
  CombatLogPanel (CombatLogUI) → TopDivider, LogTitleText, LogContentText, BottomDivider
  ActionPanel/ActionButtonGroup (Horizontal Layout Group)
    AttackButton, SkillButton, GuardButton, ItemButton, EscapeButton
    Mỗi instance → ButtonBackground, ActionIcon, ActionNameText, ActionDetailText
  CombatResultPanel (CanvasGroup, cuối Hierarchy)
    ResultOverlay
    ResultWindow (760×720)
      WindowBackground, ResultTitleText, ResultDivider (LeftLine, CenterDiamond, RightLine)
      ResultDescriptionText, ResultStatsPanel, ResultRecoveryText
      ResultStatsPanel chứa StatsBackground và các cặp LabelText/ValueText cho Turn, HP, MP
```

- StatBarUI.SetValueInstant khởi tạo, SetValue animate và cập nhật chữ ngay. HealthFill/DamageFill, ManaFill/ManaDelayFill, ValueText. Player fill từ trái, Enemy từ phải. Debug Animation tắt. CharacterInfoUI.Bind(stats, subtitle) nghe HP/MP, Enemy không cần manaBar. Cảnh giới và phân loại vẫn là placeholder.
- EnemyIntentUI.Bind(combat) nghe lượt, trạng thái và HP Player, cảnh báo nếu damage >= HP kể cả trường hợp Guard vẫn chết. UI này và CharacterInfoUI có bộ test Editor với dữ liệu riêng. Đã nối chung qua CombatUIController. Không chạy test riêng của view khi đang test tích hợp.
- CombatLogUI dùng TMP Rich Text, giữ thông báo gần nhất. Controller chủ động gọi ShowCombatStart, ShowPlayerAction, ShowEnemyAction, ShowActionError, ShowVictory/Defeat/Escape. Không suy ra nguyên nhân từ HP event. Chừa thời gian đọc giữa các thông báo.
- Prefab root có Button, Image viền, Layout Element. Color Tint nhắm ButtonBackground. Giữ override text, icon, màu từng instance. On Click trong prefab trống. ItemButton đang vô hiệu hóa chờ Inventory. Hover/Pressed/Disabled hoạt động, 4 nút hành động đã điều khiển combat qua callback C#.

## 6. Kết quả đã được người dùng xác nhận

Đây là kết quả người dùng chạy trong Unity từ phiên trước. Phiên viết handoff chỉ kiểm tra tĩnh, không chạy lại Editor.

| Mốc | Kết quả |
|---|---|
| 1–5 | Setup, hai nhân vật, config, HP/MP, tử trận, hồi sau thắng. 15 thao tác đúng |
| 6 | DamageCalculatorTester PASS 14/14 |
| 7A–7B | Validate Huyết Lang đạt. EnemyBehaviorTester PASS 14/14 và mô phỏng hai Enemy đúng |
| 8A–8B | Hai bộ 14/14 chạy lại đạt. CombatSystemTester PASS 69/69, gồm sai lượt, thiếu MP, kết thúc, bảo toàn Player |
| 8C | Ba kịch bản CombatPlayground đúng. Hai Skill thắng sói còn 89 HP/25 MP. Hai đánh thường + Skill còn 78 HP/45 MP, giữ sang trận Thạch Yêu |
| 9A–9E.2 | Bố cục, font Việt, stat bar, battle area, Intent, log tĩnh, 5 button prefab đúng ở 1920×1080 và 1280×720. Hover, Pressed, Disabled đạt |
| 9F.1 | Sau sửa StatBarUI, Auto Animation Test xác nhận Heal và Full Heal đều chạy |
| 9F.2 | PlayerInfo và EnemyInfo cập nhật đúng sau Refresh |
| 9F.3 | Cả 4 nhóm test Intent đạt, hiển thị tốt ở hai độ phân giải |
| 9F.4 | CombatLogUI đã test ổn. |
| 9F.5 | CombatActionButtonUI đạt các ca kiểm tra khóa nút, ngưỡng MP, click và hiển thị. |
| 9F.6 | CombatUIController đã test tích hợp qua nút thật, gồm các kịch bản 8C, Guard, MP, rút lui, kết thúc và bật/tắt panel. |
| 9G.1 | Đã sửa nền, khung kết quả hiển thị đúng. |
| 9G.2A | Tiêu đề, đường trang trí và mô tả hiển thị ổn. |
| 9G.2B | Người dùng xác nhận hoàn thành khung thống kê và dòng hồi MP. Nội dung vẫn là mẫu tĩnh. |

### Lỗi từng gặp và cách xử lý

- EnemyBehaviorTester chỉ PASS 7/14 khi gán Thạch Yêu thay Huyết Lang. Gán đúng asset thì PASS 14/14. Test phụ thuộc cấu hình hiện tại. Khi đổi balance cần xem lại dữ liệu test.
- Duplicate enemy rồi đổi tên file vẫn hiện Huyết Lang. Sửa Character Name trong asset Thạch Yêu.
- UISprite kéo dài khiến HP/MP thuôn méo. Thay cả 6 lớp fill bằng UI_WhiteSquare, Image Type Filled Horizontal.
- Full cũ gọi SetValueInstant, Heal vẫn nhảy khi tăng duration lên 2s. Bản mới tách Initialize/Full Heal, chờ frame tiếp theo, dùng unscaledTimeAsDouble và test tự động. Đã hoạt động, chưa xác định chắc nguyên nhân ban đầu của Heal.
- Inspector CharacterInfoUI chỉ hiện Script. Assets → Refresh giải quyết. Nếu tái diễn, kiểm tra Console, refresh trước khi sửa code. Không suy đoán thiếu field chỉ từ tên class trong YAML.

- 9G.1 từng thấy nền vàng xuyên thấu và chấm đen ở giữa. Đã sửa WindowBackground từ 3×3 sang Stretch bốn cạnh 3 px, ResultWindow alpha 255. Console trống khi chơi bình thường là đúng. Nhật ký ghi vào Game View, có Test → 03 - Print Combat Status khi cần. Người dùng không muốn thêm Debug.Log.
- Chưa có lỗi mở được báo. CombatResultPanel còn là giao diện tĩnh. Nếu đang Active lúc Play, overlay có thể chặn input. Khi tích hợp cần ẩn lúc bắt đầu và chỉ hiện sau log cuối. Chưa kiểm thử kết quả động hoặc cấp thưởng.

## 7. Điểm dừng và nhiệm vụ tiếp theo

**Product Management** là yêu cầu kế tiếp. Chưa có chỉ định đầu ra cụ thể. Đề xuất rà phạm vi MVP theo quỹ 56 giờ, ưu tiên backlog, phụ thuộc, tiêu chí nghiệm thu và các quyết định còn mở trước khi quay lại Unity. Không tự đổi kiến trúc, triển khai code hoặc chốt thông số cân bằng.

### Kỹ thuật đã tích hợp

- CombatActionButtonUI dùng ButtonType riêng cho UI, ánh xạ tường minh 4 action, Item luôn khóa. Bind/Unbind, SetState và CanvasGroup xử lý điều kiện lượt, MP, CanEscape, đang xử lý và lý do khóa. Guard hiển thị tỷ lệ giảm vì hồi MP có điều kiện.
- CombatUIController trên CombatPanel dùng chung CombatSystem, giữ Player runtime giữa trận, cập nhật TurnNumberText dạng 01, khóa input và dùng coroutine với PendingStep để tiếp tục khi bật lại panel. Khoảng nghỉ Player/Enemy 0,8 giây mỗi bên, trước kết quả 1 giây. Lưu dự báo trước Guard và action, reduction, trạng thái thủ trước ResolveEnemyTurn. Tách MP do đánh thường, Guard và Victory. Không ghi đè log kết liễu cùng frame. Test của Controller cho phép bắt đầu trận kế, reset Player hoặc in trạng thái.

### Quyết định sản phẩm đã chốt, phần lớn chưa triển khai

- Map tĩnh, click trực tiếp NPC, quái, rương, cổng. Người dùng có sprite NPC, hội thoại và map. Dựng khung với placeholder để người dùng thay asset. Thiên Địa Giới có quái hướng dẫn, thắng mở cổng đến Cửu Thiên Các.
- Cửu Thiên Các có Thương Hội mua/bán trang bị, phụ kiện, thuốc (mua đắt hơn tự chế), NPC mở chung chỉ số, trang bị và rương đồ, nơi luyện thuốc hồi phục/buff, NPC dẫn đường và NPC Tu Luyện với hai tab Đột phá/Cường hóa. Nghỉ ngơi miễn phí hồi đầy HP/MP.
- Lưu Quỳnh Vũ và Tuyệt Tình Cốc đều là vùng farm, vùng sau quái mạnh hơn và đồ hiếm hơn. Làm mới theo chuyến. Sự kiện ngẫu nhiên có đánh đổi, ví dụ hồi phục hoặc nhận Linh Châu, trả HP lấy thưởng, mở rương có nguy cơ gặp quái. Vào Boss Lôi Vân Âm Giới cần đạt Kim Đan và từng thắng Elite.
- Rút lui giữ HP/MP, không thưởng, về map hiện tại. Tử trận về Cửu Thiên Các, hồi 50% HP/MP, mất 10% Ngân lượng tối đa 100. Đây là xử lý sau trận chưa triển khai, CombatSystem hiện vẫn kết thúc Defeat ở HP 0.
- Ví riêng gồm Ngân lượng giao dịch và Linh Châu (giữ tên Orb trong code). Chiến thắng nhận tiền cố định, vật phẩm ngẫu nhiên, quái rơi trực tiếp trang bị. Nguyên liệu gồm Linh Thảo, Linh Hoa, Huyền Thiết, Tinh Thạch, Yêu Đan. Thuốc hồi theo % HP/MP, dùng trong trận tốn lượt. Phá Cảnh Đan dùng đột phá cấp cao.
- Vũ khí, áo giáp, phụ kiện có phẩm chất Thường/Hiếm/Quý. Cường hóa từng món +0 đến +5, giữ cấp khi tháo. Đột phá đủ tài nguyên thành công 100%, hồi đầy HP/MP. Phàm Nhân → Luyện Khí → Trúc Cơ → Kim Đan → Nguyên Anh. Không thêm EXP. Giá, tỷ lệ rơi, chi phí, buff và chỉ số mới trong trao đổi là số liệu đề xuất để cân bằng.
- Save/Load gần cuối. Chuẩn bị ID cấu hình ổn định và ID riêng cho từng trang bị, lưu cấp cường hóa và tham chiếu món đang mặc. Tách dữ liệu runtime khỏi asset, tính lại chỉ số tổng để tránh cộng trùng. Dự trù lưu ví, túi, HP/MP, cảnh giới, map, buff, tiến trình tutorial/Elite/Boss và tương tác trong chuyến. JSON và 3 slot vẫn là dự kiến. Chưa chốt ghi đè, không tự xóa save.

### Khi quay lại phát triển Unity

- Tiếp tục **9G.2C** dưới ResultWindow, bố trí tiêu đề thưởng, Ngân lượng, Linh Châu và danh sách icon vật phẩm thay đổi theo số lượng. Dự kiến vùng cách đỉnh 380–595 px, chừa 615–690 px cho 9G.2D nút Tiếp tục. Chỉ dùng placeholder trong Editor, chưa có Wallet/Inventory để cấp thưởng. 9G.2B dùng mẫu 02 lượt, 89/100 HP, 25/50 MP, hồi 15 MP.
- Sau đó 9G.3 CombatResultUI, 9G.4 tích hợp Controller, 9G.5 kiểm thử Victory/Defeat/Escaped, 9H phản hồi và hiệu ứng. Khi cần chỉ đọc các object liên quan trong GamePlay.unity và API script mới nhất. Dùng VictoryMPRecovered thực tế. Tránh cấp thưởng trùng khi bấm Tiếp tục.
- Còn lại gồm dữ liệu vật phẩm và ví, Inventory, trang bị, thưởng và dùng đồ trong combat, map/NPC, khám phá, rương, giao dịch, luyện đan, tu luyện, sự kiện, Elite/Boss, tutorial, save/load, menu, QA, build Windows và mô tả bàn giao. Ưu tiên vòng chơi hoàn chỉnh và yêu cầu bắt buộc trước tính năng tùy chọn.
