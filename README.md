CƠ CHẾ GAME

XUẤT PHÁT --> MAINMENU(

RESUME -> TIẾP TỤC TIẾN TRÌNH ĐANG CHƠI HIỆN TẠI

START -> XÓA GAME SAVE, BẮT ĐẦU LẠI TỪ ĐẦU -> CHỌN MODE -> CHỌN CHỈ SỐ KHỞI ĐẦU, BẮT ĐẦU GAME

SAVE -> SAVE TIẾN TRÌNH GAME ( 3 TIẾN TRÌNH ), LÚC BẤM VÀO SAVE NÀO THÌ LOADSAVE -> TIẾP TỤC TIẾN TRÌNH CỦA SAVE ĐÓ

OPTION, ( CHỈNH MÀN HÌNH, CHỈNH SOUND MAYBE, ) CÓ THỂ CHỈNH ĐƯỢC NHIỀU ĐỘ PHÂN GIẢI

EXIT -> Application.Quit();

).





KHỞI ĐẦU Ở THIÊN ĐỊA GIỚI -> phần này sẽ làm tutorial sơ bộ -> đến cổng tele để tele tới cửu thiên các



SẼ CÓ 3 MAP, TUYỆT TÌNH CỐC, LƯU QUỲNH VŨ, CỬU THIÊN CÁC (các map farm 30p reset 1 lần tính theo thời gian thực ngoài đời), mỗi chỗ sẽ có 1 cổng hồi máu

MAP 1 CỬU THIÊN CÁC(CHỢ)

MAP 2 LƯU QUỲNH VŨ(BOSS NORMAL) -> TẦM 2-3 QUÁI DỄ -> 1-2 RƯƠNG, TỈ LỆ 60% LÀ MẤT HP, 30% LÀ ĐÁNH BOSS, 10% LÀ NHÂN THƯỞNG LUÔN

MAP 3 TUYỆT TÌNH CỐC(BOSS ELITE -> TẦM 2 QUÁI TRUNG BÌNH -> 1 RƯƠNG, TỈ LỆ 70% MẤT HP, 25 ĐÁNH BOSS, 5% NHẬN THƯỞNG

MAP 4 LÔI VÂN ÂM GIỚI(FINAL BOSS) -> 1 BOSS SIÊU MẠNH





##### CỐT LÕI -> LÚC NÀO NHÂN VẬT ĐỘT PHÁ, THÌ TĂNG MÁU, DMG, ĐỘ KHÓ LÊN, BOSS CŨNG TĂNG NHƯNG KHÔNG ĐÁNG KỂ, TĂNG MỨC MÀ PLAYER VẪN CÓ THỂ ĐÁNH BẠI KHI CHƠI ĐỦ LÂU CHỨ KH BỊ POWERCREEP





MAP 1: CỬU THIÊN CÁC ->

\- có hình ngôi nhà(có chữ shop kế bên) -> onclick() -> mua vật phẩm bằng orb kiếm được nhờ farm quái ở bí cảnh

ở đó có bán

\+ hồi hp

\+ tăng damage

\+ tăng mana

\- 1 npc tương tác hỏi ra địa chỉ của LƯU QUỲNH VŨ

\- 1 lò chế tạo, lấy các nguyên liệu để chế tạo thuốc

\- 1 ngôi chùa để đột phá sức mạnh, cường hóa vật phẩm,...

\- 1 ngôi nhà để xem stats và các thông tin của nhân vật

MAP 2: LƯU QUỲNH VŨ(BOSS NORMMAL)

spawn quái đứng tại chỗ, player sẽ đi tìm quái và khám phá rương(maybe sẽ gợi ý số rương có trong map cho player).

MAP 3: TUYỆT TÌNH CỐC(BOSS ELITE)

y chang như đã viết ở trên

MAP 4: LÔI VÂN ÂM GIỚI(FINAL BOSS)

spawn 1 boss siêu mạnh đứng 1 chỗ.



DROP ITEM: Tùy vào đột phá hiện tại của player để quyết định khả năng rơi item

CÁC ITEM CHÍNH:

ORB -> ĐỘT PHÁ, CHẾ ĐỒ

NGUYÊN LIỆU -> NEM CHUA, RAU MÁ, BÁNH ĐẬU XANH, BÁNH TÉT, BÁNH NẾP

NEM CHUA + RAU MÁ: THUỐC TĂNG DAME

chưa hoàn thiện,...





┌──────────────────────────────────────────────┐

│              PRESENTATION                    │

│                                              │

│   CombatUI     InventoryUI     CharacterUI   │

│                MonoBehaviour                 │

└──────────────────────┬───────────────────────┘

&#x20;                      │

&#x20;                      ▼

┌──────────────────────────────────────────────┐

│              GAMEPLAY LOGIC                  │

│                                              │

│   CombatSystem       InventorySystem         │

│   CharacterStats     DamageCalculator        │

│   ShopSystem         ProgressionSystem       │

│                                              │

│                  Pure C#                     │

└──────────────────────┬───────────────────────┘

&#x20;                      │

&#x20;                      ▼

┌──────────────────────────────────────────────┐

│                    DATA                      │

│                                              │

│    Static Data           Runtime Data        │

│    ScriptableObject      C# Classes          │

│                              │               │

│                              ▼               │

│                         JSON Save            │

└──────────────────────────────────────────────┘

