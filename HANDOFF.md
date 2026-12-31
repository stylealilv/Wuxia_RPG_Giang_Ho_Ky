# Giang Hồ Ký — bàn giao phiên phát triển

**Đọc nhanh · Day 3 — Step 12 · Combat Rewards & Item Usage.** Người dùng xác nhận 11I PASS, Step 11 đã hoàn thành. Chưa bắt đầu code Step 12. Đọc mục 2, 3, 7, 8 trước. Product Management đã chốt. Tiếp tục ngay phần thưởng chiến đấu, không làm lại 11. Lưu ý thay đổi local chưa commit và InventoryPanel đang bật trong scene đã lưu.

## 1. Mục tiêu và đầu ra

Bài tập 03 Mini Wuxia RPG, 7 ngày làm việc (56 giờ). Các nhãn Day là mốc hướng dẫn, chưa có số giờ thực dùng. Unity/C#, game 2D võ hiệp Á Đông ưu tiên thao tác qua UI, tham khảo Tale of Immortal ở mức ý tưởng. Ưu tiên một vòng chơi hoàn chỉnh, dễ hiểu, không cần 3D hay hoạt ảnh phức tạp.

- Vòng chơi đã chốt ở mục 7. README.md là bản nháp, không bắt buộc dùng các nguyên liệu cũ.
- Đề yêu cầu chỉ số, khám phá, chiến đấu, sự kiện, vật phẩm, túi đồ, trang bị, shop và giao dịch, tăng sức mạnh, đánh đổi rủi ro/phần thưởng, độ khó tăng dần, lưu và khôi phục. Giao diện nhất quán, phân cấp rõ, phản hồi khi thao tác bị từ chối, hỗ trợ nhiều độ phân giải và tự hướng dẫn người mới.
- Bàn giao source Git, build Windows, mô tả ngắn gameplay và hệ thống. Dùng placeholder hoặc asset có giấy phép phù hợp. Kiểm tra giấy phép font/asset trước khi phát hành.
- Chấm điểm UI/UX 30%, gameplay 25%, code và mở rộng 25%, ổn định và toàn vẹn dữ liệu 10%, phân tích và giải quyết vấn đề 10%. Người dùng phải hiểu và giải thích được code.

## 2. Quy tắc làm việc bắt buộc cho mọi phiên

### 2.1. Cách hướng dẫn và điểm dừng

- Dùng tiếng Việt, hướng dẫn như một lập trình viên Unity cấp cao kiêm trưởng nhóm kỹ thuật. Giải thích lý do lựa chọn và quan hệ giữa các hệ thống để người dùng có thể tự giải thích code. Giữ cách đánh số Day và mã bước hiện tại.
- **Một lượt hướng dẫn phải đủ để hoàn thành trọn một bước chức năng**, thường gồm 1–2 script liên quan, toàn bộ setup, cấu hình Inspector, asset và kiểm thử. Chia theo kết quả có thể kiểm tra độc lập. Không giới hạn số thao tác hay số field. Không gửi cả lộ trình code trong một lượt.
- **Ví dụ bắt buộc áp dụng** · Nếu cùng bước có 5 ScriptableObject cùng cấu trúc, mỗi asset có 10 field, gửi đủ cả 10 field của cả 5 asset trong cùng một phản hồi. Có thể dùng bảng mỗi hàng một asset hoặc từng khối cấu hình hoàn chỉnh. Không gửi 5 field đầu rồi chờ người dùng nhắn “tiếp tục” để nhận 5 field còn lại.
- Chỉ dừng chờ xác nhận sau khi đã hướng dẫn đủ một bước hoặc khi cần xử lý lỗi hay quyết định thực sự còn thiếu. Không hỏi xác nhận sau từng thao tác nhỏ. Khi người dùng báo PASS, ghi nhận và chuyển thẳng sang bước kế. Không yêu cầu làm lại phần đã đạt.
- Với bước lớn, mở đầu bằng tiến độ bước trước, mục tiêu, phạm vi, ưu tiên, thời gian dự kiến, số script tạo mới/chỉnh sửa và bước tiếp theo. Sau đó trình bày thiết kế, cây thư mục hoặc Hierarchy, full script, giải thích code, Inspector, bảng tổng hợp, test, checklist và mốc Git nếu đến hạn. Dùng sơ đồ ASCII, bảng và tiêu đề khi hữu ích. Bỏ mục không liên quan, không áp khuôn cho câu hỏi ngắn hoặc khi debug.

### 2.2. Unity Editor và Inspector

- Nêu đường dẫn chính xác trong Project Window hoặc Hierarchy. Với GameObject, chỉ rõ đối tượng cha, tên, thứ tự, component, reference cần kéo thả và trạng thái Active/Enabled khi cần. Ưu tiên Duplicate và tái sử dụng Prefab, chỉ rõ override phải giữ.
- Với UI, ghi đủ Anchor, Pivot, Pos X/Y, Width/Height hoặc các cạnh Stretch, màu Hex, font, cỡ chữ, Alignment, Raycast Target và các thông số liên quan. Nêu rõ giá trị do Layout Group quản lý nếu có.
- Với từng ScriptableObject, ghi tên file, ID, tên hiển thị, mô tả tiếng Việt phù hợp võ hiệp, icon, enum, checkbox, giá trị số và mọi field chuyên biệt. Ghi rõ giá trị mặc định cần giữ và field không dùng phải để 0, None hoặc bỏ chọn. Có thể ghi một lần các giá trị chung nếu nêu rõ áp dụng cho những asset nào. Kết thúc bằng bảng đối chiếu khi có nhiều cấu hình.

### 2.3. Quyền thao tác, code và kiến trúc

- Người dùng tự nhập code, thao tác Editor, test và quản lý Git. Chỉ đọc repo để kiểm tra. **Không tự sửa project, scene, script, asset, Git, commit hoặc push** nếu chưa được yêu cầu riêng. Quyền cập nhật HANDOFF.md chỉ áp dụng cho tài liệu này.
- Trước khi sửa, đọc bản local mới nhất của từng file liên quan. Nêu rõ file mới, file sửa và phần giữ nguyên. **Luôn gửi full script hoàn chỉnh của từng file bị tác động ngay trong chat**, cả khi sửa lỗi hoặc tối ưu. Đánh dấu file/vùng mới bằng `// [NEW]`, vùng sửa bằng `// [MODIFIED]`. Không gửi riêng đoạn vá, dùng dấu ba chấm, chú thích “giữ nguyên” để thay code hoặc yêu cầu người dùng tự tìm chỗ chèn. Giải thích các phần quan trọng sau code.
- Không tự refactor phần đang hoạt động, đổi kiến trúc, thông số hoặc quyết định gameplay. Giữ tên field đã serialize, giá trị enum đã lưu, namespace, GUID và liên kết prefab. Nếu cần thay đổi, giải thích tác động và thống nhất trước.
- C# theo namespace `GiangHoKy.Character`, `GiangHoKy.Combat`, `GiangHoKy.UI.Common`, `GiangHoKy.UI.Combat`, `GiangHoKy.Testing`, `GiangHoKy.Items`. PascalCase cho type, property và method, camelCase cho field private. Dùng [SerializeField] private, property chỉ đọc/private set, chú thích tiếng Việt ngắn cho hàm chính. Hạn chế Singleton, không thêm framework nếu chưa cần.
- ScriptableObject chứa cấu hình, không ghi HP/MP runtime lên asset. Logic C# tách MonoBehaviour UI. UI dùng event, Bind/Unbind và hủy đăng ký đúng vòng đời, không polling Update để dò chỉ số. Chỉ CombatSystem quyết định lượt và kết quả. UI không tự tính lại công thức hay tự trừ HP. Đăng ký Button bằng C#, tránh gán OnClick trùng trong Inspector.

### 2.4. Kiểm thử, tiến độ và tiết kiệm context

- Cùng lượt hướng dẫn phải có cách test, điều kiện ban đầu, thao tác, dữ liệu đầu vào, kết quả mong đợi cụ thể và checklist. Ưu tiên Context Menu Test hoặc bộ test tự động. Thêm bảng test và Console mẫu khi phù hợp. Phân biệt rõ kiểm tra tĩnh, test ngoài Unity và kết quả người dùng đã chạy trong Editor.
- Khi có lỗi, kiểm tra code local và phân tích nguyên nhân trước khi sửa. Tập trung từng lỗi, chỉ test lại phần bị ảnh hưởng và chờ xác nhận đã xử lý trước khi triển khai chức năng mới.
- Ưu tiên P0 và vòng chơi hoàn chỉnh. Chủ động nhắc commit ở mốc chức năng đã test đạt. Kiểm tra Git và phạm vi file gồm .meta, cảnh báo nếu có bất thường. Theo yêu cầu mới nhất, khi đến mốc chỉ gửi **Commit message và Description bằng tiếng Anh**, không lặp lệnh Git hay danh sách file nếu người dùng không hỏi. Người dùng tự commit và push.
- Đọc HANDOFF.md và chỉ các file cần thiết. Tìm chọn lọc trong scene thay vì đọc toàn bộ. Khi chưa chắc, đối chiếu code, asset và tài liệu trước khi kết luận. Tiết kiệm context bằng cách bỏ giải thích lặp, vẫn giữ đầy đủ code, thông số và test. Khi được yêu cầu cập nhật HANDOFF.md, giữ thông tin cũ còn hiệu lực, bổ sung tiến độ mới và điểm tiếp tục chính xác.

### 2.5. Tối ưu usage theo yêu cầu người dùng

- Ưu tiên phản hồi ngắn, đủ trọn bước. Chỉ tóm tắt tiến độ khi chuyển mốc hoặc được hỏi. Không lặp kiến trúc, bảng và các bước đã đạt. Mục 2.1 là hướng dẫn nội dung, không cần trình bày cùng một thông tin nhiều lần.
- Đọc chọn lọc theo mục, API, diff và reference cần xác minh. Chỉ đọc toàn bộ file liên quan khi cần, nhất là trước khi sửa. Giới hạn đầu ra công cụ, tránh đổ cả scene, font SDF, Library hay log dài.
- Vẫn gửi full script cho mọi file tạo hoặc sửa, đánh dấu thay đổi, giữ đủ cấu hình Inspector, test và kết quả mong đợi. Dùng C# gọn, dễ đọc, giảm dòng trống và chú thích phân cách. Dùng helper hoặc bảng dữ liệu trong tester khi phù hợp. Chỉ giải thích logic quan trọng. Khi chỉ kiểm tra file đã đúng, không gửi lại code.
- Chỉ test lại phần bị ảnh hưởng. Khi lỗi, xin dòng FAIL hoặc lỗi compile đầu tiên nếu cần. Một checklist ngắn là đủ. Không tự bỏ chức năng để tiết kiệm usage.
- Khi chat dài hoặc xong mốc lớn, đề xuất bàn giao sang chat mới. Chỉ cập nhật HANDOFF.md khi được yêu cầu. Không tự sửa project, cấu hình hay Git.

## 3. Trạng thái repo local khi bàn giao

- Root `C:\Workspace\C#\Wuxia`. Origin https://github.com/stylealilv/Wuxia_RPG_Giang_Ho_Ky.git . Nhánh main, HEAD `e8bed97`, trùng origin/main local khi kiểm tra, chưa fetch. Mốc cũ `800b85a` tích hợp Combat UI và `b880814` dựng khung kết quả tới 9G.2B.
- `3366a74` (9G) thêm CombatResultUI.cs và RewardItemSlot.prefab kèm .meta, sửa CombatUIController.cs, GamePlay.unity, 3 font SDF và HANDOFF.md.
- `e1fb7bd` (10A) thêm PlayerRuntime.cs, PlayerSession.cs và .meta, sửa CombatUIController.cs, GamePlay.unity và 2 font BeVietnamPro SDF.
- `bdd1535` (10B) thêm Wallet.cs, WalletTester.cs, WalletIntegrationTester.cs và .meta, sửa PlayerRuntime.cs, GamePlay.unity và BeVietnamPro-Bold SDF.asset.
- dacbd8f (10C) gồm 5 script Items, 16 asset và .meta, kèm 3 font SDF và HANDOFF.md. af5fb0b (10D) thêm EquipmentInstance và tester trên DebugTools. e8186fa (10E) thêm ItemDataTester và sửa Bố Y DEF +3. fd18c1d (11B–11D) thêm InventoryResult, InventorySlot, Inventory, InventoryTester cùng .meta.
- `c5df591` (11E–11G) tích hợp EquipmentSystem và PlayerRuntime cùng tester. `7263252` (11H.1–2) dựng cửa sổ, lưới, CharacterPanel và prefab. `e8bed97` (11H.3–6) thêm InventorySlotUI, InventoryCharacterUI, ItemDetailUI cùng giao diện chi tiết.
- **11H.7–11I đã PASS, chưa commit khi kiểm tra.** Dưới Assets/_Project/ có Scripts/UI/Inventory/InventoryUIController.cs mới cùng .meta, thay đổi Scene/GamePlay.unity, Prefabs/UI/Inventory/InventorySlot.prefab và hai font BeVietnamPro Bold/Regular SDF. HANDOFF.md thay đổi sau lần kiểm tra. Clone HEAD lúc này thiếu controller. Người dùng tự quản lý Git. Đọc lại status và log trước khi nhắc commit vì trạng thái có thể đã đổi.

- Unity **6000.6.8f1**, uGUI 2.6.0, TMP, Input System 1.20.1, EventSystem dùng Input System UI Input Module. Build Settings bật MainMenu rồi GamePlay. MainMenu có sẵn một số đối tượng như StartButton, ResumeBtn, chưa xác nhận luồng menu hoàn chỉnh.
- Đường dẫn thực dưới `Assets/_Project/` (thư mục **Scene** số ít). Danh mục 45 file C# hiện có, bỏ đuôi .cs trong cây dưới đây.

```text
Scene/                 MainMenu.unity, GamePlay.unity
Art/                   UI_WhiteSquare.png
Audio/
Fonts/                 BeVietnamPro-Regular và Bold (.ttf và SDF.asset)
Data/Characters/       Player_BaseData.asset
Data/Enemies/          Enemy_HuyetLang.asset, Enemy_ThachYeu.asset
Data/Configs/          CombatConfig.asset
Data/Items/Consumables/ Item_HoiHuyetDan, Item_HoiLinhDan, Item_CuongLucDan, Item_HoTheDan, Item_PhaCanhDan
Data/Items/Equipment/   Item_ThanhPhongKiem, Item_XichDiemKiem, Item_BoY, Item_HuyenThietGiap, Item_ThanhNgocBoi, Item_ThienLinhChau
Data/Items/Materials/  Item_LinhThao, Item_LinhHoa, Item_HuyenThiet, Item_TinhThach, Item_YeuDan (.asset)
Prefabs/UI/Combat/     CombatActionButton.prefab, RewardItemSlot.prefab
Prefabs/UI/Inventory/  InventorySlot.prefab
Scripts/
  Character/           CharacterDataSO, CharacterStats, EnemyDataSO
                       PlayerRuntime, PlayerSession, Wallet
  Items/               ItemTypes, ItemDataSO, MaterialDataSO, ConsumableDataSO, EquipmentDataSO
                       EquipmentInstance, InventoryResult, InventorySlot, Inventory, EquipmentSystem
  Combat/              CombatConfigSO, CombatTypes, CombatSystem,
                       DamageCalculator, EnemyActionData, EnemyBehavior
  Debug/               CharacterStatsTester, DamageCalculatorTester,
                       EnemyBehaviorTester, CombatSystemTester, CombatPlayground
                       WalletTester, WalletIntegrationTester, EquipmentInstanceTester
  Debug/Editor/        ItemDataTester, InventoryTester, EquipmentSystemTester, InventoryEquipmentIntegrationTester
  UI/Inventory/        InventorySlotUI, InventoryCharacterUI, ItemDetailUI, InventoryUIController
  UI/Common/           StatBarUI, CharacterInfoUI
  UI/Combat/           EnemyIntentUI, CombatLogUI, CombatActionButtonUI, CombatUIController, CombatResultUI
```

## 4. Kiến trúc và quyết định gameplay đã áp dụng

### Quan hệ giữa các module

- Player_BaseData → PlayerSession trên Systems → PlayerRuntime → Stats, Wallet, Inventory và Equipment. CombatUIController truyền đúng Stats vào CombatSystem, các view cùng đọc instance này. Một nguồn dữ liệu giúp HP/MP không lệch khi chuyển trận và không reset ví khi bật/tắt UI. Session hiện gắn với scene GamePlay, chưa có bảo đảm giữ dữ liệu qua việc tải lại scene.
- EnemyDataSO → EnemyBehavior và CharacterStats mới của địch. CombatSystem xử lý lượt, DamageCalculator tính damage, Controller điều phối UI. CombatResultUI chỉ hiển thị. Wallet đã có nhưng nhận thưởng thật, xử lý phạt và chuyển map vẫn chờ các bước sau.
- ItemTypes → ItemDataSO → MaterialDataSO, ConsumableDataSO, EquipmentDataSO. Các hệ thống Inventory, Shop, crafting và phần thưởng dự kiến dùng chung cấu hình qua asset. Giữ tỷ lệ rơi ở nguồn thưởng, định lượng ở công thức, số đang sở hữu và cấp nâng ở dữ liệu runtime để cùng một nguyên liệu dùng được cho nhiều mục đích.

### Combat

- Turn-based 1v1, Player đi trước, một hành động mỗi lượt, không giới hạn thời gian. Intent công khai để người chơi lựa chọn chiến thuật. Pattern cố định dễ cân bằng trong 56 giờ. EnemyDataSO kế thừa CharacterDataSO, lưu actionPattern và orbReward. EnemyBehavior giữ index riêng từng trận, đọc Intent không tăng index. Charge báo trước HeavyAttack kế tiếp, không nhân hệ số lần nữa. Guard của Enemy giảm sát thương Player ngay lượt đó.
- CharacterStats lưu HP, MP, ATK, DEF. OnHPChanged/OnMPChanged truyền current và max, OnDied báo tử trận. Clamp tài nguyên, không hồi sinh bằng Heal. TakeDamage, Heal và RestoreMP trả lượng thực tế. Giữ cùng instance Player giữa các trận, Enemy tạo mới.
- Player_BaseData đang lưu tên **Vô Danh**, HP 100, MP 50, ATK 15, DEF 5. “Lãng Khách” trong ví dụ và test log là chuỗi mẫu, không tự đổi asset. Huyết Lang 45/0/12/2, đánh thường → thường → trọng kích, 15 Orb. Thạch Yêu 65/0/15/12, thủ 60% → thường → tích lực → trọng kích 2.5x, 25 Orb. Orb hiện là dữ liệu, chưa cộng vào ví.
- DamageCalculator dùng ATK × multiplier × K/(K+DEF) × (1−reduction), làm tròn cuối, tối thiểu 1 cho đòn hợp lệ trừ miễn nhiễm. K mặc định 50 trong CombatConfigSO.cs, file CombatConfig.asset đã đọc chưa có dòng defenseConstant riêng. Không kết luận giá trị runtime khác nếu chưa kiểm tra Inspector. Không thêm RNG ở giai đoạn này.
- CombatConfig hiện đánh thường 1x hồi 5 MP, Skill 2x tốn 20 MP, Guard giảm 70%, hồi 10 MP khi thực sự giảm sát thương và còn sống. Thiếu MP không mất lượt. Victory giữ HP và hồi **30% MaxMP** tối đa phần còn thiếu. Escape giữ HP/MP, không thưởng, có thể cấm bằng canEscape. Defeat HP 0. Chưa có cơ chế hồi sinh ngoài reset test.
- CombatTypes gồm CombatState (None, PlayerTurn, EnemyTurn, Victory, Defeat, Escaped), PlayerActionType (NormalAttack=0, Skill=1, Guard=2, Escape=3), CombatActionResult (Success, InvalidState, NotEnoughMP, EscapeNotAllowed, InvalidAction). **Chưa có Item trong enum**.
- new CombatSystem(config) → StartCombat(player, enemyData, canEscape) → TryPerformPlayerAction(action) → chỉ khi State == EnemyTurn mới ResolveEnemyTurn(). Tách hai bước để đọc log và chạy animation. Không phản công sau kết liễu. OnStateChanged và OnTurnStarted thông báo UI. GetEnemyIntentDamage(true) dự báo khi thủ. LastPlayerDamage/LastEnemyDamage là HP thực mất, VictoryMPRecovered tách khỏi LastMPRecovered.

### Kỹ thuật đã tích hợp

- CombatActionButtonUI dùng ButtonType riêng cho UI, ánh xạ tường minh 4 action, Item luôn khóa. Bind/Unbind, SetState và CanvasGroup xử lý điều kiện lượt, MP, CanEscape, đang xử lý và lý do khóa. Guard hiển thị tỷ lệ giảm vì hồi MP có điều kiện.
- CombatUIController trên CombatPanel dùng chung CombatSystem, giữ Player runtime giữa trận, cập nhật TurnNumberText dạng 01, khóa input và dùng coroutine với PendingStep để tiếp tục khi bật lại panel. Khoảng nghỉ Player/Enemy 0,8 giây mỗi bên, trước kết quả 1 giây. Lưu dự báo trước Guard và action, reduction, trạng thái thủ trước ResolveEnemyTurn. Tách MP do đánh thường, Guard và Victory. Không ghi đè log kết liễu cùng frame. Test của Controller cho phép bắt đầu trận kế, reset Player hoặc in trạng thái.

- CombatResultUI nằm trên CombatPanel, tự ẩn CombatResultPanel khi bắt đầu. Sau log cuối, hiển thị Victory/Defeat, Escape hiện ngay. AwaitContinue chặn trận mới đến khi OnContinueRequested. Bật lại panel chỉ khôi phục kết quả chưa xác nhận. Tiếp tục hiện chỉ đóng cửa sổ. ShowResult(combat) chưa truyền thưởng nên ẩn RewardPanel. Bước 12 cấp thưởng đúng một lần, tránh cấp lại khi UI mở lại. Khi đó cập nhật kỳ vọng của test Wallet sau Victory.
- Systems có PlayerSession, giữ PlayerRuntime gồm BaseData, Stats, Wallet, Inventory và Equipment. Initialize nhiều lần giữ nguyên instance. CombatUIController dùng playerSession thay cho playerData, StartCombat chỉ nhận đúng CharacterStats của Session. Start Next Combat giữ Player và ví. Reset Player And Restart trong Editor ngắt liên kết rồi gọi ResetPlayerForTesting để tạo Player mới với ví và túi trống. Không dùng reset test để hồi sinh trong gameplay.
- Wallet là class C# thuần, Silver và Orb mặc định 0. CanAfford, TryAdd và TrySpend kiểm tra cả hai số dư trước khi cập nhật, từ chối số âm và tràn int. OnBalanceChanged(silver, orb) phát một lần khi số dư thay đổi. Giao dịch 0/0 thành công và không phát event. Shop và crafting còn phải kiểm tra vật phẩm, sức chứa và nguyên liệu.
- GiangHoKy.Items dùng ItemDataSO abstract, Type do lớp con override. Giữ giá trị enum đã lưu trong ItemTypes.cs (ItemType, ItemRarity, EquipmentSlot, ConsumableType). ID duy nhất, chữ thường tiếng Anh và gạch dưới, độc lập tên hiển thị. Asset chỉ lưu cấu hình. Số lượng, ID riêng và cấp cường hóa từng món thuộc runtime. MaxStack mặc định 99, trang bị override thành 1. CanBuy và CanSell độc lập. Icon có thể dùng placeholder.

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
      RewardPanel → SilverReward, OrbReward, RewardItemGroup (RewardItemSlot)
      ContinueButton nằm ngoài RewardPanel
      ResultStatsPanel chứa StatsBackground và các cặp LabelText/ValueText cho Turn, HP, MP
```

- StatBarUI.SetValueInstant khởi tạo, SetValue animate và cập nhật chữ ngay. HealthFill/DamageFill, ManaFill/ManaDelayFill, ValueText. Player fill từ trái, Enemy từ phải. Debug Animation tắt. CharacterInfoUI.Bind(stats, subtitle) nghe HP/MP, Enemy không cần manaBar. Cảnh giới và phân loại vẫn là placeholder.
- EnemyIntentUI.Bind(combat) nghe lượt, trạng thái và HP Player, cảnh báo nếu damage >= HP kể cả trường hợp Guard vẫn chết. UI này và CharacterInfoUI có bộ test Editor với dữ liệu riêng. Đã nối chung qua CombatUIController. Không chạy test riêng của view khi đang test tích hợp.
- CombatLogUI dùng TMP Rich Text, giữ thông báo gần nhất. Controller chủ động gọi ShowCombatStart, ShowPlayerAction, ShowEnemyAction, ShowActionError, ShowVictory/Defeat/Escape. Không suy ra nguyên nhân từ HP event. Chừa thời gian đọc giữa các thông báo.
- Prefab root có Button, Image viền, Layout Element. Color Tint nhắm ButtonBackground. Giữ override text, icon, màu từng instance. On Click trong prefab trống. ItemButton đang vô hiệu hóa chờ Inventory. Hover/Pressed/Disabled hoạt động, 4 nút hành động đã điều khiển combat qua callback C#.

### Inventory UI sau 11I

- Trong GamePlay.unity đã lưu, MainCanvas/InventoryPanel là con cuối, cùng cấp CombatPanel. Cả hai Active, InventoryOverlay chặn click phía sau, DebugTools tắt. CombatUIController tự bắt đầu trận với Huyết Lang. Người dùng dự kiến tắt InventoryPanel trong Edit Mode và lưu trước Step 12 để mở thẳng Combat. Kiểm tra lại trạng thái thực tế. Không tự sửa scene.
- InventoryUIController trên InventoryPanel có 9/9 reference đúng. Open/Close bật tắt GameObject, OnEnable bind PlayerSession, OnDisable unbind. Chưa có nút mở từ thế giới. Khi test có thể bật lại panel trong Hierarchy. Đóng InventoryPanel trước khi dùng Reset Player And Restart trong Editor vì reset tạo PlayerRuntime mới.
- InventoryWindow gồm CharacterPanel (InventoryCharacterUI, 13 reference), BagPanel/InventoryGrid (30 con trực tiếp theo sibling, Grid 6×5), ItemDetailPanel (ItemDetailUI, 14 reference, EmptyState bật và DetailContent tắt), FooterPanel (SilverText, OrbText, FeedbackText), CloseButton. 33 instance dùng InventorySlot.prefab gồm 30 ô túi và 3 ô đang mặc. Script UI nằm trong GiangHoKy.UI.Inventory. Lưu ý tên namespace Inventory có thể trùng tên class GiangHoKy.Items.Inventory.
- InventorySlotUI.Bind/BindEquipment, Clear, SetSelected, OnClicked. Icon hiện dùng UI_WhiteSquare, tô màu phẩm chất và chữ viết tắt. InventoryCharacterUI nghe HP/MP và OnEquipmentChanged, cảnh giới tạm Phàm Nhân. ItemDetailUI.Show(slot, isEquipped, canAct, hint), SetActionState và OnActionRequested. Controller nghe OnInventoryChanged để dồn ô, bỏ chọn, xóa chi tiết và cập nhật sức chứa, nghe OnBalanceChanged để cập nhật tiền. Mặc/tháo/đổi thật đã hoạt động. Đan dược đang khóa trong controller, Phá Cảnh Đan chỉ dành cho đột phá.
- Context Menu InventoryUIController trong Play Mode dùng PlayerSession thật của phiên đó. 01 thêm 6 ô mẫu vào túi và trang bị trống, 02 thêm 500 Ngân lượng và 25 Orb, 03 lấp túi bằng Linh Hoa, 04 bỏ một stack 99, 05 refresh. Hữu ích để test thưởng khi đầy. Không trộn với nhân vật thử riêng của InventoryCharacterUI.

## 6. Kết quả đã được người dùng xác nhận

Kết quả dưới đây do người dùng chạy trong Unity và xác nhận. Khi bàn giao chỉ kiểm tra tĩnh trên repo local.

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
| 9G.2B–D | Thống kê, tiền tệ, slot mẫu căn giữa và nút Tiếp tục đã dựng. Bố cục slot kiểm tra qua ảnh, nút đã test. |
| 9G.3–5 | Kết quả động và tích hợp Controller hoạt động. Test 04 đã sửa và xác nhận lại. Test 05–09 PASS. |
| 10A.1–3 | Player runtime dùng chung với combat. 9/9 test tích hợp PASS, gồm chuyển trận, Escape, Defeat, bật/tắt UI và Reset. |
| 10B.1–3 | Compile và 2 test ban đầu đạt. WalletTester 26/26, WalletIntegrationTester 14/14 PASS. |
| 10C.1 | ItemTypes.cs và ItemDataSO.cs compile thành công trong Unity. |
| 10C.2–5 | Đủ 5 nguyên liệu, 5 đan dược và 6 trang bị. Đã sửa ID Huyền Thiết Giáp thành equipment_dark_iron_armor, ATK 0, DEF 7. |
| 10D | EquipmentInstanceTester 52/52 PASS. |
| 10E | ItemDataTester phát hiện Bố Y thiếu DEF. Sửa từ 0 lên 3, PASS 260/260 hai lần. |
| 11A–11B | Chốt thiết kế, InventorySlot và InventoryResult compile, ItemDataTester vẫn đạt 260/260. |
| 11C–11D | Inventory compile, InventoryTester PASS 60/60 trước 11E. |
| 11E | Compile PASS, Inventory hồi quy 60/60, Equipment System 40/40. |
| 11F–11G | Tích hợp PlayerRuntime PASS. InventoryEquipmentIntegrationTester 25/25 hai lần. |
| 11H.1–3 | Cửa sổ, lưới, chỉ số, ba ô trang bị và panel chi tiết PASS. |
| 11H.4–6 | InventorySlotUI, InventoryCharacterUI, ItemDetailUI PASS, gồm click và hiển thị 16 vật phẩm. |
| 11H.7 | Controller PASS, chọn đồ, mặc, tháo, hoán đổi, ví, túi đầy và đóng/mở. |
| 11I | Người dùng xác nhận PASS toàn bộ nghiệm thu, gồm Combat thật, clamp HP/MP, đổi liên tục, túi đầy, dồn ô, chuyển trận, vòng đời và UI 1920×1080, 1280×720. |

### Lỗi từng gặp và cách xử lý

- 11H.1 từng bị màn hình đen khi WindowBackground là con cuối phủ kín InventoryPanel. Đã sửa thành con đầu InventoryWindow, Stretch bốn cạnh 3 px. Test click cần bấm nút thật trong Game View sau khi bật listener bằng Context Menu. Đã PASS.

- EnemyBehaviorTester chỉ PASS 7/14 khi gán Thạch Yêu thay Huyết Lang. Gán đúng asset thì PASS 14/14. Test phụ thuộc cấu hình hiện tại. Khi đổi balance cần xem lại dữ liệu test.
- Duplicate enemy rồi đổi tên file vẫn hiện Huyết Lang. Sửa Character Name trong asset Thạch Yêu.
- UISprite kéo dài khiến HP/MP thuôn méo. Thay cả 6 lớp fill bằng UI_WhiteSquare, Image Type Filled Horizontal.
- Full cũ gọi SetValueInstant, Heal vẫn nhảy khi tăng duration lên 2s. Bản mới tách Initialize/Full Heal, chờ frame tiếp theo, dùng unscaledTimeAsDouble và test tự động. Đã hoạt động, chưa xác định chắc nguyên nhân ban đầu của Heal.
- Inspector CharacterInfoUI chỉ hiện Script. Assets → Refresh giải quyết. Nếu tái diễn, kiểm tra Console, refresh trước khi sửa code. Không suy đoán thiếu field chỉ từ tên class trong YAML.

- 9G.1 từng thấy nền vàng xuyên thấu và chấm đen ở giữa. Đã sửa WindowBackground từ 3×3 sang Stretch bốn cạnh 3 px, ResultWindow alpha 255. Console trống khi chơi bình thường là đúng. Nhật ký ghi vào Game View, có Test → 03 - Print Combat Status khi cần. Người dùng không muốn thêm Debug.Log.
- 9G.5 Test 04 từng mất cửa sổ Rút lui khi bật lại CombatPanel dù vẫn AwaitContinue. Đã sửa CanDisplay trong CombatResultUI để kiểm tra isInitialized, enabled và gameObject.activeInHierarchy tại ShowResult và DisplayResult. Test lại đạt. Giữ cơ chế này khi sửa UI.
- 10E kiểm tra ID trùng trong danh mục Editor và đối chiếu cấu hình MVP. Khi chủ động cân bằng lại, cập nhật dữ liệu kỳ vọng tương ứng. WalletIntegrationTester chỉ mô phỏng tiền, chưa cấp vật phẩm hoặc đột phá thật.

## 7. Kế hoạch đã chốt và điểm dừng

**Product Management đã hoàn thành.** Quỹ 37 giờ là giả định lúc lập kế hoạch Day 3, chưa có số giờ thực dùng mới. Không mặc định hiện còn 37 giờ, không tự trừ theo số lượt chat. Ngân sách gốc cho 11 là 4 giờ. Ưu tiên bảo toàn dữ liệu, Save/Load, QA và Windows Build.
- Ưu tiên vòng chơi hoàn chỉnh, giao dịch an toàn, Save/Load và bản build Windows. Giảm số lượng nội dung tùy chọn trước khi cắt hệ thống bắt buộc. Mục tiêu MVP đã đề xuất gồm 5 map, 5 NPC chức năng, 5 nguyên liệu, 5 đan dược, 6 trang bị, 3 sự kiện và 1 slot lưu. Mở rộng nếu đủ giờ. Chuyển 9H về gần cuối.
- Thứ tự đã thống nhất sau 10C gồm 10D Equipment Instance → 10E kiểm thử dữ liệu → 11 Inventory và Equipment → 12 thưởng và dùng vật phẩm trong combat → 13 map, cổng, NPC, hội thoại → 14 khám phá, quái và rương → 15 giao dịch → 16 luyện đan và buff → 17 đột phá, cường hóa → 18 sự kiện → 19 Elite, Boss và cân bằng → 20 Tutorial, Main Menu, Ending → 21 Save/Load → 22 hoàn thiện UI, asset, hiệu ứng 9H → 23 QA, build và tài liệu. Mục tiêu cuối Day 6 chơi được từ Tutorial đến Boss, Day 7 ưu tiên hoàn thiện và bàn giao.
- Giữ mục tiêu chơi xuyên suốt Tutorial → chuẩn bị → farm → tăng sức mạnh → Elite → Boss → kết thúc, có thể lưu/khôi phục và chạy build Windows. Chừa thời gian QA, kiểm tra giao dịch không mất/nhân đôi tài nguyên, UI 1920×1080 và 1280×720, hướng dẫn và bàn giao. Không đề xuất làm lại phần đã đạt.

### 11A–11I · Đã triển khai và nghiệm thu

- Hành trang 30 ô, lưới 6×5, danh sách tự dồn, click chọn, chưa kéo thả. Chỉ số, ba vị trí trang bị và túi chung một cửa sổ. Material và Consumable tối đa 99 mỗi stack, lấp stack cũ trước, chia nhiều ô, tiêu hao từ cuối. Không đủ chỗ hoặc số lượng thì giữ nguyên toàn bộ. Mốc 12 giữ thưởng chưa nhận để xử lý sau, không cấp trùng.
- EquipmentInstance là C# thuần, dùng chung EquipmentDataSO, ID riêng GUID dạng N chữ thường, TryCreate +0, TryRestore giữ ID và cấp, TryEnhance tối đa +5. Mỗi món chiếm một ô khi trong túi. Trang bị đang mặc ở vị trí riêng. Không mất ID hoặc cấp khi tháo, không trùng ID giữa túi và đồ đang mặc.
- Inventory.Slots chỉ đọc, InventoryResult báo lỗi, OnInventoryChanged phát một lần khi thành công. 11E Inventory tạo EquipmentSystem qua property Equipment. TryEquip(instanceId) và TryUnequip(slot) dùng Inventory.TryExchangeEquipment. Khi túi đầy vẫn đổi trực tiếp tại ô cũ, tháo riêng bị từ chối. Cập nhật xong cả hai bên mới phát OnEquipmentChanged rồi OnInventoryChanged. Đã kiểm thử đạt.
- PlayerRuntime tạo một Inventory 30 ô. Equipment trả về Inventory.Equipment. RecalculateStats cộng bonus ba món vào BaseData, áp dụng lên cùng instance Stats qua CharacterStats.ApplyStats. Giữ HP/MP hiện tại, chỉ clamp nếu vượt trần mới, tăng trần không hồi miễn phí, không hồi sinh. Khi trần thay đổi phát event tương ứng. Cấp +0 đến +5 đã được lưu và hiển thị, chưa cộng bonus cường hóa hoặc tính chi phí bước 17.
- Step 11 đã hoàn thành. Tiếp theo là Step 12. Không coi việc chưa commit hoặc chưa lưu trạng thái đóng panel là lý do yêu cầu test lại 11I.

### Quyết định sản phẩm đã chốt, phần lớn chưa triển khai

- Map tĩnh, click trực tiếp NPC, quái, rương, cổng. Người dùng có sprite NPC, hội thoại và map. Dựng khung với placeholder để người dùng thay asset. Thiên Địa Giới có quái hướng dẫn, thắng mở cổng đến Cửu Thiên Các.
- Cửu Thiên Các có Thương Hội mua/bán trang bị, phụ kiện, thuốc (mua đắt hơn tự chế), NPC mở chung chỉ số, trang bị và rương đồ, nơi luyện thuốc hồi phục/buff, NPC dẫn đường và NPC Tu Luyện với hai tab Đột phá/Cường hóa. Nghỉ ngơi miễn phí hồi đầy HP/MP.
- Lưu Quỳnh Vũ và Tuyệt Tình Cốc đều là vùng farm, vùng sau quái mạnh hơn và đồ hiếm hơn. Làm mới theo chuyến. Sự kiện ngẫu nhiên có đánh đổi, ví dụ hồi phục hoặc nhận Linh Châu, trả HP lấy thưởng, mở rương có nguy cơ gặp quái. Vào Boss Lôi Vân Âm Giới cần đạt Kim Đan và từng thắng Elite.
- Rút lui giữ HP/MP, không thưởng, về map hiện tại. Tử trận về Cửu Thiên Các, hồi 50% HP/MP, mất 10% Ngân lượng tối đa 100. Đây là xử lý sau trận chưa triển khai, CombatSystem hiện vẫn kết thúc Defeat ở HP 0.
- Ví riêng gồm Ngân lượng giao dịch và Linh Châu (giữ tên Orb trong code). Chiến thắng nhận tiền cố định, vật phẩm ngẫu nhiên, quái rơi trực tiếp trang bị. Nguyên liệu gồm Linh Thảo, Linh Hoa, Huyền Thiết, Tinh Thạch, Yêu Đan. Thuốc hồi theo % HP/MP, dùng trong trận tốn lượt. Phá Cảnh Đan dùng đột phá cấp cao.
- Vũ khí, áo giáp, phụ kiện có phẩm chất Thường/Hiếm/Quý. Cường hóa từng món +0 đến +5, giữ cấp khi tháo. Đột phá đủ tài nguyên thành công 100%, hồi đầy HP/MP. Phàm Nhân → Luyện Khí → Trúc Cơ → Kim Đan → Nguyên Anh. Không thêm EXP. Giá, tỷ lệ rơi, chi phí, buff và chỉ số mới trong trao đổi là số liệu đề xuất để cân bằng.
- Save/Load gần cuối. Chuẩn bị ID cấu hình ổn định và ID riêng cho từng trang bị, lưu cấp cường hóa và tham chiếu món đang mặc. Tách dữ liệu runtime khỏi asset, tính lại chỉ số tổng để tránh cộng trùng. Dự trù lưu ví, túi, HP/MP, cảnh giới, map, buff, tiến trình tutorial/Elite/Boss và tương tác trong chuyến. MVP 1 slot. JSON còn là đề xuất, nhiều slot để sau. Chưa chốt ghi đè, không tự xóa save.

## 8. Bắt đầu phiên mới tại Step 12 — Combat Rewards & Item Usage

1. Chạy `git --no-optional-locks status -sb -uall` và `git log -2 --oneline --decorate`. Nếu 11H.7–11I chưa commit, nhắc ngắn theo mục 2.4 rồi tiếp tục. Kiểm tra chọn lọc InventoryPanel Active trong scene. Không chỉnh repo, không lập lại kế hoạch.
2. Bắt đầu **12A — phần thưởng chiến thắng**. Đọc chọn lọc EnemyDataSO, CombatSystem, CombatUIController, CombatResultUI, Wallet và Inventory theo nhu cầu. Trước khi đề xuất sửa file nào đọc toàn bộ bản local mới nhất của file đó. Không giả định số thưởng, tỷ lệ rơi hay cấu hình chưa chốt là dữ liệu thật.
3. Hiện CombatResultUI.ShowResult(combat) chỉ hiển thị, RewardPanel ẩn khi không có thưởng. Controller có thể gọi lại ShowResult khi panel bật lại. OnContinueRequested chỉ xử lý tiếp tục. Chưa cấp Orb, Ngân lượng hoặc vật phẩm thật. Tách việc tạo/nhận thưởng khỏi render. Chỉ thưởng Victory, không thưởng Escape/Defeat. Tạo kết quả một lần mỗi trận, giữ thưởng chưa nhận khi thiếu chỗ, không quay lại kết quả ngẫu nhiên, không cấp trùng tiền hoặc đồ khi thử lại, click lặp hay mở lại UI. Kiểm tra cả stack, trang bị, giới hạn ví và khả năng nhận cả gói. Cập nhật kỳ vọng WalletIntegrationTester khi tích hợp thưởng thật.
4. Phần dùng vật phẩm trong combat của Step 12 còn chưa làm. ItemButton đang khóa, PlayerActionType chưa có Item. Giữ giá trị enum cũ. CombatSystem quyết định lượt, UI chỉ chuyển yêu cầu. Kiểm tra điều kiện và số lượng trước khi tiêu hao, không mất lượt hay mất vật phẩm khi bị từ chối. Giữ đúng phạm vi buff và đột phá của bước 16–17.
5. Đi thẳng vào một bước chức năng đủ code, Inspector và test theo mục 2. Không yêu cầu chạy lại phần đã PASS. Ưu tiên phản hồi ngắn gọn.


### Tham chiếu cấu hình nguyên liệu đã hoàn thành
Đã đọc file local. Cả 5 asset đều tham chiếu đúng GUID của MaterialDataSO, có ID khác nhau, maxStack 99, đều cho bán. Giá theo Ngân lượng là cấu hình hiện tại, có thể cân bằng sau.

| Asset (.asset) | ItemId | Phẩm chất | Mua | Bán |
|---|---|---|---:|---:|
| Item_LinhThao | material_spirit_herb | Common | 10 | 3 |
| Item_LinhHoa | material_spirit_flower | Rare | 35 | 10 |
| Item_HuyenThiet | material_dark_iron | Common | 20 | 6 |
| Item_TinhThach | material_crystal | Rare | Tắt | 30 |
| Item_YeuDan | material_demon_core | Epic | Tắt | 50 |
