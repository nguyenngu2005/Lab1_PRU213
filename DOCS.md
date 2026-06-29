# Space Explorer - Lab 1 Documentation

## 1. Thong Tin Chung

- Mon hoc: PRU213
- Bai lab: Lab 1
- Ten du an: Space Explorer
- Engine: Unity 6000.4.6f1
- The loai: 2D arcade space shooter
- Repository: https://github.com/nguyenngu2005/Lab1_PRU213

## 2. Gioi Thieu Game

Space Explorer la game 2D trong do nguoi choi dieu khien mot tau vu tru, ne tranh asteroid, nhat star de tang diem, ban laser de pha asteroid va co gang song sot lau nhat co the.

Game gom 3 scene chinh:

- `MainMenu`: Man hinh menu chinh, co Play, Instructions va Quit.
- `Gameplay`: Man hinh choi chinh, co tau, asteroid, star, score, survival timer, heat indicator, shield power-up va nhac nen.
- `EndGame`: Man hinh ket thuc, hien final score va co Play Again, Home, Quit.

## 3. Cach Choi

- `Arrow keys` hoac `WASD`: Dieu khien tau.
- `Space`: Ban laser.
- Nhat star: Cong diem.
- Ne asteroid: Tranh thua game.
- Ban laser vao asteroid: Pha asteroid.
- Nhat shield mau xanh: Tau duoc bao ve trong toi da 10 giay hoac chan duoc 1 lan va cham asteroid.
- Neu ban qua nhieu, vu khi se bi overheat; luc do toc do ra dan cham lai cho den khi heat giam.

## 4. He Thong Diem

- Nhat 1 star: `+10` diem.
- Cham asteroid khi khong co shield: `-10` diem va game over.
- Cham asteroid khi dang co shield: asteroid bi pha, shield bien mat, game tiep tuc.
- Diem cuoi duoc luu bang `PlayerPrefs` va hien thi o scene `EndGame`.

## 5. Chuc Nang Da Cai Dat

### 5.1 Main Menu

- Hien tieu de game `SPACE EXPLORER`.
- Co nut `Play` de vao Gameplay.
- Co nut `Instructions` de hien huong dan.
- Co nut `Quit` de thoat game.
- Nut Quit hoat dong ca trong Unity Editor Play Mode va trong build.

### 5.2 Gameplay

- Player di chuyen trong gioi han man hinh.
- Player ban laser bang phim Space.
- Asteroid spawn ngau nhien, co toc do, drift ngang va rotation.
- Star spawn ngau nhien va co the nhat de tang diem.
- Score hien o goc trai tren.
- Survival timer hien o goc phai tren theo dinh dang `Time: mm:ss`.
- Heat indicator hien duoi timer.
- Khi spam ban, heat tang; qua nguong se hien `OVERHEAT`, tau co hieu ung spark/tint cam va cooldown ban tang.
- Background co chuyen dong nhe va them lop starfield de man choi sinh dong hon.
- Shield power-up spawn ti le thap, nhat vao se bao boc tau.

### 5.3 Shield Power-Up

- Shield la vat pham phai nhat, khong tu kich hoat.
- Lan dau shield spawn sau khoang 6 giay de de test.
- Cac lan sau moi 12 giay moi roll spawn voi ti le 20%.
- Khi nhat shield, tau co vong bao ve dang ellipse bao boc toan than tau.
- Shield ton tai toi da 10 giay.
- Neu va asteroid khi co shield, shield chan sat thuong, asteroid bi pha va game tiep tuc.
- Khi shield het thoi gian hoac bi dung, shield se fade/gian ra trong 0.5 giay kem particle effect.

### 5.4 End Game

- Hien chu `GAME OVER`.
- Hien final score cua nguoi choi.
- Co nut `Play Again` de choi lai.
- Co nut `Home` de quay ve Main Menu.
- Co nut `Quit` de thoat game.

### 5.5 Audio Va Effect

- Main Menu co nhac nen `yakastreams-retro-gaming-271301.mp3`.
- Gameplay co nhac nen `fassounds-play-time-fun-upbeat-gaming-birthday-music-259703.mp3`.
- EndGame co nhac nen `xtremefreddy-game-music-loop-6-144641.mp3`.
- Co sound effect cho laser, star, shield va game over.
- Co particle effect khi game over, shield pickup, shield disappear va overheat.

## 6. Cau Truc Script Chinh

| Script | Chuc nang |
|---|---|
| `MainMenuManager.cs` | Xu ly Play, Instructions, Quit o Main Menu. |
| `PlayerController.cs` | Dieu khien tau, ban laser, shield, overheat, collision voi star/asteroid. |
| `GameManager.cs` | Quan ly score, timer, heat UI va chuyen sang EndGame. |
| `EndGameManager.cs` | Hien final score va xu ly Play Again, Home, Quit. |
| `Spawner.cs` | Spawn asteroid theo vi tri ngau nhien. |
| `Asteroid.cs` | Dieu khien asteroid roi xuong, drift ngang va xoay. |
| `Laser.cs` | Dieu khien laser bay len va pha asteroid. |
| `StarSpawner.cs` | Spawn star collectible. |
| `Star.cs` | Dieu khien star roi xuong va tu huy khi ra khoi man hinh. |
| `ShieldSpawner.cs` | Spawn shield power-up voi ti le thap. |
| `ShieldPowerUp.cs` | Tao visual/collider cho shield collectible. |
| `GameplayBackgroundMotion.cs` | Tao chuyen dong nhe cho background. |
| `MovingStarfield.cs` | Tao lop sao nho chuyen dong tren nen. |
| `SceneTransitionManager.cs` | Tao fade transition khi doi scene. |
| `SoundManager.cs` | Tao va phat sound effect bang code. |
| `GameEffects.cs` | Tao particle effect cho gameplay events. |

## 7. Scene Va Build Settings

Project su dung 3 scene chinh trong Build Settings:

1. `Assets/Scenes/MainMenu.unity`
2. `Assets/Scenes/Gameplay.unity`
3. `Assets/Scenes/EndGame.unity`

Scene flow:

`MainMenu -> Gameplay -> EndGame`

Tu `EndGame`, nguoi choi co the:

- Choi lai `Gameplay`
- Quay ve `MainMenu`
- Thoat game

## 8. Cach Chay Project

1. Mo Unity Hub.
2. Add project folder `SpaceExplorer`.
3. Mo project bang Unity `6000.4.6f1`.
4. Mo scene `Assets/Scenes/MainMenu.unity`.
5. Bam Play trong Unity Editor.
6. Chon `Play` trong Main Menu de vao Gameplay.

## 9. Test Checklist

- Main Menu hien dung va nut Play vao Gameplay.
- Instructions panel mo/dong duoc.
- Quit tat Play Mode trong Unity Editor.
- Player di chuyen bang Arrow/WASD.
- Space ban laser.
- Laser pha duoc asteroid.
- Star cong diem `+10`.
- Score UI cap nhat dung.
- Timer chay o goc phai tren.
- Heat tang khi spam Space va hien `OVERHEAT`.
- Khi overheat, toc do ra dan cham lai, nhung toc do bay cua vien laser khong doi.
- Shield spawn, nhat duoc va bao boc tau.
- Shield chan duoc 1 lan va cham asteroid.
- Shield tu bien mat sau khoang 10 giay neu khong dung.
- Cham asteroid khi khong co shield se vao EndGame.
- EndGame hien final score.
- Play Again, Home va Quit hoat dong.

## 10. Ket Luan

Du an Space Explorer da dap ung cac yeu cau chinh cua Lab 1: co 3 scene, menu, gameplay, end game, player movement, shooting, asteroid random movement, collectible star, collision/scoring, score display, final score va scene transition. Ngoai ra project co them cac phan polish nhu nhac nen, sound effect, particle effect, moving background, shield power-up, survival timer va overheat system.

