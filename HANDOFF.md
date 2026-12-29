# Giang Hồ Ký — bàn giao phiên phát triển

**Đọc nhanh** · Đang ở Day 2 theo lộ trình, bước **9F.4 CombatLogUI**. Đã có script và scene đã gán hai Text. Người dùng chưa báo kết quả 14 mục thử. Nếu tin nhắn mới xác nhận đạt, tiếp tục thẳng **9F.5 CombatActionButtonUI**. Không viết lại 9F.4 hoặc yêu cầu chạy lại các bước đã đạt.

## 1. Mục tiêu và đầu ra

Bài tập 03 Mini Wuxia RPG, 7 ngày làm việc (56 giờ). Nhãn Day 1/2 là mốc hướng dẫn, chưa có số giờ thực dùng. Unity/C#, game 2D võ hiệp Á Đông ưu tiên thao tác qua UI, tham khảo Tale of Immortal ở mức ý tưởng. Ưu tiên một vòng chơi hoàn chỉnh, dễ hiểu, không cần 3D hay hoạt ảnh phức tạp.

- Vòng chơi dự kiến theo README.md: hướng dẫn tại Thiên Địa Giới → chuẩn bị ở Cửu Thiên Các → tìm quái, rương và sự kiện ở Lưu Quỳnh Vũ → trở về mua bán, trang bị, chế thuốc, đột phá → Tuyệt Tình Cốc (Elite) → Lôi Vân Âm Giới (Boss cuối). Orb dùng cho nhiều mục đích. Giữ nét Việt của nguyên liệu nếu triển khai chế tạo.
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

## 3. Ảnh chụp repo local trước khi tạo file này

- Root `C:\Workspace\C#\Wuxia`. Origin https://github.com/stylealilv/Wuxia_RPG_Giang_Ho_Ky.git . Nhánh main, HEAD `d39f04a` (responsive combat UI và button prefab). Trước đó `aa39d7c` combat và công cụ chơi thử, `a1acbb0` pattern và intent. Git không báo lệch origin/main local, chưa fetch để xác nhận remote mới nhất.
- **Không chỉ đọc GitHub hoặc HEAD**. Working tree có `Assets/_Project/Scripts/UI.meta` và toàn bộ `Scripts/UI/` chưa được theo dõi, gồm cả 4 script UI và meta. Scene GamePlay và 2 font SDF đã sửa. Git báo xóa `Data/Enemies/Enemy_HuyetLang_01d.asset` cùng .meta (tên đúng theo Git). Không tự khôi phục, xóa thêm hay stage. Đến mốc commit nhắc kiểm tra diff, asset và .meta. Nếu chuyển máy, clone HEAD sẽ thiếu phần UI mới.
- Unity **6000.6.8f1**, uGUI 2.6.0, TMP, Input System 1.20.1, EventSystem dùng Input System UI Input Module. Build Settings bật MainMenu rồi GamePlay. MainMenu có sẵn một số đối tượng như StartButton, ResumeBtn, chưa xác nhận luồng menu hoàn chỉnh.
- Đường dẫn thực dưới `Assets/_Project/` (thư mục **Scene** số ít). Danh mục 18 file C# hiện có, bỏ đuôi .cs trong cây dưới đây.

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
  UI/Combat/           EnemyIntentUI, CombatLogUI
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
```

- StatBarUI.SetValueInstant khởi tạo, SetValue animate và cập nhật chữ ngay. HealthFill/DamageFill, ManaFill/ManaDelayFill, ValueText. Player fill từ trái, Enemy từ phải. Debug Animation tắt. CharacterInfoUI.Bind(stats, subtitle) nghe HP/MP, Enemy không cần manaBar. Cảnh giới và phân loại vẫn là placeholder.
- EnemyIntentUI.Bind(combat) nghe lượt, trạng thái và HP Player, cảnh báo nếu damage >= HP kể cả trường hợp Guard vẫn chết. UI này và CharacterInfoUI có bộ test Editor với dữ liệu riêng. Chưa nối tất cả với một CombatSystem chung.
- CombatLogUI dùng TMP Rich Text, giữ thông báo gần nhất. Controller chủ động gọi ShowCombatStart, ShowPlayerAction, ShowEnemyAction, ShowActionError, ShowVictory/Defeat/Escape. Không suy ra nguyên nhân từ HP event. Chừa thời gian đọc giữa các thông báo.
- Prefab root có Button, Image viền, Layout Element. Color Tint nhắm ButtonBackground. Giữ override text, icon, màu từng instance. On Click trong prefab trống. ItemButton đang vô hiệu hóa chờ Inventory. Hover/Pressed/Disabled hoạt động, chưa kích hoạt combat bằng nút.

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
| 9F.4 | File và liên kết scene có sẵn. Chưa có xác nhận chạy 14 mục Context Menu |

### Lỗi từng gặp và cách xử lý

- EnemyBehaviorTester chỉ PASS 7/14 khi gán Thạch Yêu thay Huyết Lang. Gán đúng asset thì PASS 14/14. Test phụ thuộc cấu hình hiện tại. Khi đổi balance cần xem lại dữ liệu test.
- Duplicate enemy rồi đổi tên file vẫn hiện Huyết Lang. Sửa Character Name trong asset Thạch Yêu.
- UISprite kéo dài khiến HP/MP thuôn méo. Thay cả 6 lớp fill bằng UI_WhiteSquare, Image Type Filled Horizontal.
- Full cũ gọi SetValueInstant, Heal vẫn nhảy khi tăng duration lên 2s. Bản mới tách Initialize/Full Heal, chờ frame tiếp theo, dùng unscaledTimeAsDouble và test tự động. Đã hoạt động, chưa xác định chắc nguyên nhân ban đầu của Heal.
- Inspector CharacterInfoUI chỉ hiện Script. Assets → Refresh giải quyết. Nếu tái diễn, kiểm tra Console, refresh trước khi sửa code. Không suy đoán thiếu field chỉ từ tên class trong YAML.

## 7. Điểm dừng và bước kế tiếp

**Ưu tiên đầu tiên** xem tin nhắn mới có kết quả 9F.4 chưa. Nếu chưa, hỏi ngắn kết quả hoặc hướng dẫn Play Mode → CombatLogPanel → Combat Log UI → Test. Chưa cần gửi lại code. Hai references logTitleText và logContentText đã có trong scene.

**Điều kiện đạt 9F.4** · 14 mục thủ công: Start, Normal Attack, Skill, Enemy Attack, Heavy Attack, Guard Success, Enemy Guard, Charge, Not Enough MP, Escape Not Allowed, Victory, Defeat, Escape, Clear. Kiểm tra màu Rich Text, không cắt nội dung ở 1280×720 và 1920×1080, không lỗi đỏ, chạy Defeat rồi Normal Attack để thấy tiêu đề trở lại màu mặc định. Các test này không thay HP hay Intent. Không gán nhãn PASS khi chưa có phản hồi.

**Đọc chọn lọc trước 9F.5** dưới Assets/_Project:

1. Scripts/Combat/CombatTypes.cs, CombatConfigSO.cs, CombatSystem.cs và Scripts/Character/CharacterStats.cs để đối chiếu API, trạng thái và MP.
2. Prefabs/UI/Combat/CombatActionButton.prefab và các override liên quan trong Scene/GamePlay.unity. Tìm theo tên thay vì đổ cả scene vào context.
3. Scripts/UI/Combat/CombatLogUI.cs để biết cách phản hồi. Trước 9F.6 đọc thêm EnemyIntentUI.cs, UI/Common/CharacterInfoUI.cs, StatBarUI.cs và Debug/CombatPlayground.cs. Kiểm tra git status và file mới trước khi quyết định tạo script.

**9F.5 sau khi 9F.4 đạt** · Hướng dẫn tạo Scripts/UI/Combat/CombatActionButtonUI.cs dùng chung trên prefab. Cập nhật chi phí, hồi MP và tỷ lệ Guard từ config. Bảo toàn override năm instance. Tách Item placeholder khỏi 4 action hợp lệ, không ánh xạ nhầm sang Escape hay tự mở rộng enum. Giữ Item tắt tới Inventory. Phản ánh lý do khóa qua text/màu vì Button disabled không phát click. Điều kiện đạt:

- PlayerTurn mở nút hợp lệ, Skill khóa dưới 20 MP và mở ở đúng 20 với config hiện tại. Escape khóa nếu !CanEscape. Guard ghi “Giảm 70%” vì hồi MP có điều kiện.
- Khóa nút khi chưa có trận, EnemyTurn, đang xử lý, kết thúc. Không nhận click đúp, không nhân listener khi bật/tắt. Nền, chữ, icon, viền thể hiện Disabled, giữ Hover/Pressed, bố cục hai độ phân giải. Có cách test riêng trước Controller.

**9F.6 sau đó** · CombatUIController dùng một CombatSystem và cùng Player runtime. Bind các view đúng vòng đời, cập nhật TurnNumberText, điều phối input, log và khoảng nghỉ hai lượt. Trước ResolveEnemyTurn lưu action, reduction, trạng thái guard và sát thương dự báo chưa thủ (lấy trước khi Player chọn Guard), vì Resolve sẽ reset guard và đổi pattern. Không dùng LastMPRecovered của đòn thường làm MP hồi do thủ. Tránh ghi đè log kết liễu bởi event kết thúc trong cùng frame. Kiểm tra lại ba kịch bản 8C qua nút thật.

**Sau tích hợp** · 9G Victory/Defeat/Escape, 9H phản hồi và hiệu ứng. Phần chưa hoàn chỉnh theo repo gồm Orb thực nhận, vật phẩm, trang bị, Inventory, Shop, khám phá, rương, Boss và mở vùng, progression, lưu/khôi phục, tutorial, menu, build và mô tả bàn giao. Lộ trình tham khảo ngày 3 thế giới, 4 vật phẩm và shop, 5 progression và save, 6 menu/UI, 7 cân bằng, QA, build. Ưu tiên yêu cầu bắt buộc trước tính năng tùy chọn.

README là bản nháp. JSON và 3 slot là hướng dự kiến. Chưa chốt reset bí cảnh 30 phút hay theo chuyến, xác suất rương, cách di chuyển, hình phạt tử trận, chi phí đột phá, mode và ghi đè save. Không tự triển khai xóa save. Khí Thế, tuyệt kỹ, áp chế và cường hóa phức tạp chỉ là ý tưởng. Tôn trọng quyết định mới của người dùng và kiểm tra repo trước khi kết luận.
