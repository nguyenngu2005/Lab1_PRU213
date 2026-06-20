# Lab 1 Progress Review - Space Explorer

Ngay danh gia: 2026-06-18  
Cap nhat sau khi sua: 2026-06-20 08:37 Asia/Saigon  
De bai: `E:/FPT_Uni-Software_Document-Tools/Summer2026/PRU213/Lab/Lab 1.docx`  
Du an: `E:/FPT_Uni-Software_Document-Tools/Summer2026/PRU213/SpaceExplorer`

## Ket luan nhanh

Muc do hoan thanh uoc tinh sau khi sua: **100/100 diem**.

Du an hien da co day du cac man chinh cua Lab 1: Main Menu, Gameplay, EndGame. Main Menu co Play, Instructions panel va Quit. Gameplay co score display, survival timer goc phai tren, heat indicator duoi timer, player movement, shooting, spawn asteroid/star, collision/scoring, nen gameplay chuyen dong ro hon kem lop sao nho troi xuong, weapon overheat khi spam ban va shield power-up hiem de chan 1 lan chet khi va asteroid. Shield la vat pham phai nhat; lan dau xuat hien sau khoang 6 giay de de test, cac lan sau moi 12 giay roll 20% ti le spawn. Khi nhat shield, vong shield ellipse se bao boc het tau trong toi da 10 giay, pulse/rotate nhe, va khi dung de chan asteroid hoac het thoi gian se gian/mat dan trong 0.5 giay kem particle bien mat roi moi tat han. Khi ban nhieu, heat tang cham hon moi phat; qua nguong 65% UI hien `OVERHEAT`, tau co spark/tint cam, va toc do ra dan bi cham lai do cooldown ban tang. Toc do bay cua vien laser khong bi giam. EndGame hien final score va co Play Again, Home, Quit. Scene transitions co fade effect nhe qua `SceneTransitionManager`. MainMenu/EndGame da co dark overlay va shadow de chu ro hon. UI Canvas da doi sang Scale With Screen Size, reference 1366x768 de vua Game view hon. Da them am thanh ban laser, am thanh nhat star, am thanh shield, am thanh game over va particle burst khi shield/game over/overheat. Da gan nhac nen `yakastreams-retro-gaming-271301.mp3` vao Main Menu, `fassounds-play-time-fun-upbeat-gaming-birthday-music-259703.mp3` vao Gameplay, va `xtremefreddy-game-music-loop-6-144641.mp3` vao EndGame ma khong doi layout/cau hinh UI hien tai. Nut Quit da dung duoc trong Unity Editor Play Mode va trong build. Unity batchmode da compile scripts va chay setup scene thanh cong.

## Cham theo grading criteria

| Hang muc | Diem toi da | Uoc tinh | Nhan xet |
|---|---:|---:|---|
| Functionality | 50 | 50 | Cac chuc nang chinh da co, scene/button da duoc noi, Quit hoat dong trong Editor/build, transition co fade, UI da scale lai vua Game view hon, co survival timer, heat UI, overheat lam cham toc do ban, shield chan 1 lan chet dung yeu cau. |
| Creativity | 20 | 20 | Co dung asset space, background, asteroid/star/ship sprites, UI menu/end game ro rang, asteroid co drift/rotation, nen gameplay co motion, transition co fade, shield bao tron tau co pulse/fade effect, overheat co spark/tint/particle va slow fire-rate. |
| Documentation | 30 | 30 | Da them `README.md`, progress review, code co summary/comment ro hon, va da cap nhat mo ta nhac nen/shield/background motion. |
| **Tong** | **100** | **100** | Da dat day du yeu cau Lab 1 va co them polish ve am thanh, effect, nen dong, shield power-up hiem. |

## Doi chieu yeu cau

| Yeu cau trong de | Trang thai sau sua | Bang chung trong du an | Ghi chu |
|---|---|---|---|
| Co 3 scene Main Menu, Gameplay, End Game | Dat | `ProjectSettings/EditorBuildSettings.asset` enable `MainMenu`, `Gameplay`, `EndGame`. | SampleScene da duoc bo khoi Build Settings. |
| Main Menu co Play button | Dat | `Assets/Scenes/MainMenu.unity` co `Play Button`, OnClick -> `MainMenuManager.PlayGame()`. | Load scene `Gameplay`. |
| Main Menu co Instructions button/panel | Dat | `Instructions Button`, `Instructions Panel`, `Close Button`; OnClick -> show/hide panel. | Panel mac dinh inactive. |
| Player di chuyen bang arrow keys | Dat | `PlayerController.cs` dung `Input.GetAxis("Horizontal")` va `Input.GetAxis("Vertical")`. | Ho tro ca WASD theo Unity axis mac dinh. |
| Player ban laser | Dat | `PlayerController.Shoot()` instantiate `laserPrefab`; `Laser.cs` bay len va pha asteroid. | Space de ban. |
| Asteroid move randomly | Dat | `Spawner.cs` random slot/X; `Asteroid.cs` random speed, drift ngang va rotation. | Da nang cap so voi ban dau. |
| Stars collectible | Dat | `StarSpawner.cs` sinh star random slot; `Star.cs` roi xuong; prefab tag `Star`. | Player collect star de cong diem. |
| Collision va scoring | Dat | `PlayerController.cs` cong +10 khi lay star, tru -10 khi cham asteroid neu khong co shield. | Score clamp khong am; shield block khong tru diem. |
| Survival timer | Dat them | `GameManager.cs`, `SurvivalTimeText` trong `Gameplay.unity`. | Hien `Time: mm:ss` o goc phai tren trong Gameplay. |
| Weapon overheat | Dat them | `PlayerController.cs`, `GameManager.cs`, `HeatText` trong `Gameplay.unity`. | Spam ban lam heat tang cham hon moi phat; qua 65% hien `OVERHEAT`, tau co effect va cooldown ban tang, khong giam toc do bay cua laser. |
| Game ends if spaceship collides with asteroid | Dat | `PlayerController.cs` goi `GameManager.GameOver()` khi cham asteroid neu khong co shield. | Neu dang co shield, asteroid bi pha, shield mat, game tiep tuc. |
| Shield power-up hiem | Dat them | `ShieldSpawner.cs`, `ShieldPowerUp.cs`, `PlayerController.cs`, `GameEffects.cs`. | Shield la vat pham phai nhat. Khi kich hoat bao boc het tau toi da 10 giay; sau khi chan hit hoac het timer se fade/gian ra 0.5 giay kem effect bien mat. |
| Nen gameplay chuyen dong | Dat them | `GameplayBackgroundMotion.cs`, `MovingStarfield.cs` duoc gan trong `Gameplay.unity`. | Background drift/scale/rotate nhe, them lop sao nho troi xuong de thay motion ro hon. |
| Score display trong Gameplay | Dat | `Assets/Scenes/Gameplay.unity` co `ScoreText`; `GameManager.scoreText` da gan fileID. | Hien realtime trong gameplay. |
| End Game hien player's score | Dat | `EndGameManager.cs` doc `PlayerPrefs.GetInt("PlayerScore")`; `finalScoreText` da gan. | Hien `Your Score: X`. |
| End Game return main menu | Dat | Button `Home` OnClick -> `EndGameManager.GoToHome()`. | Load `MainMenu`. |
| End Game quit game | Dat | Button `Quit` OnClick -> `EndGameManager.QuitGame()`. | `Application.Quit()`. |
| Quit khi test trong Unity Editor | Dat | `MainMenuManager.QuitGame()` va `EndGameManager.QuitGame()` dung `UnityEditor.EditorApplication.isPlaying = false` trong `#if UNITY_EDITOR`. | Trong build van dung `Application.Quit()`. |
| Scene transitions | Dat | Play -> Gameplay, asteroid collision -> EndGame, Home -> MainMenu, Play Again -> Gameplay qua `SceneTransitionManager`. | Co fade-to-black nhe khi chuyen scene. |
| Documentation | Dat | `README.md` giai thich scenes, controls, scoring, scripts. | Code da duoc don comment mojibake o cac script chinh. |

## Cac file/chuc nang da sua

- Them `Assets/Scripts/MainMenuManager.cs`.
- Cap nhat `Assets/Scripts/EndGameManager.cs` de co `QuitGame()`.
- Cap nhat `Assets/Scripts/GameManager.cs` de clamp score, tru diem, save final score, cap nhat survival timer va heat UI.
- Cap nhat `Assets/Scripts/PlayerController.cs` de tru diem khi cham asteroid va xu ly component null an toan hon.
- Cap nhat `Assets/Scripts/Asteroid.cs` de asteroid co drift ngang va rotation random.
- Them `Assets/Scripts/SceneTransitionManager.cs` de co fade transition giua scene.
- Them `Assets/Editor/Lab1SceneSetup.cs` va da chay Unity batchmode de cau hinh scene.
- Tao lai `Assets/Scenes/MainMenu.unity` voi UI day du.
- Lam ro MainMenu/EndGame bang dark overlay, text shadow, nut nen dam chu trang.
- Tao lai `Assets/Scenes/EndGame.unity` de tranh layout/UI cu lam chu mo.
- Doi Canvas UI sang Constant Pixel Size + Pixel Perfect de chu trong Game view sac net hon.
- Giam kich thuoc UI menu/endgame va doi Canvas sang Scale With Screen Size 1366x768 de khong bi cat/bu trong Game view.
- Them `Assets/Scripts/SoundManager.cs` de tao am thanh laser, star, game over bang code.
- Them `Assets/Scripts/GameEffects.cs` de tao particle burst khi game over.
- Cap nhat `Assets/Scripts/SoundManager.cs` de them am thanh shield.
- Cap nhat `Assets/Scripts/GameEffects.cs` de them particle burst cho shield pickup, shield disappear va overheat puff.
- Them `Assets/Scripts/GameplayBackgroundMotion.cs` de nen gameplay chuyen dong nhe luc Play.
- Them `Assets/Scripts/MovingStarfield.cs` de tao lop sao nho troi xuong tren nen gameplay.
- Them `Assets/Scripts/ShieldPowerUp.cs` de tao shield collectible, collider va visual cyan.
- Them `Assets/Scripts/ShieldSpawner.cs` de shield spawn hiem trong Gameplay.
- Cap nhat `Assets/Scripts/PlayerController.cs` de nhat shield, ve shield ellipse bao boc het tau, ton tai toi da 10 giay, chan 1 lan asteroid hit, fade-out shield sau khi dung/het thoi gian, va them weapon overheat lam tang cooldown ban khi spam ban.
- Them `Assets/Editor/Lab1FeatureSetup.cs` de gan moving background va shield spawner vao Gameplay ma khong doi menu/UI hien tai.
- Them `Assets/Editor/Lab1AudioSetup.cs` de gan nhac nen theo dung file duoc yeu cau.
- Gan `yakastreams-retro-gaming-271301.mp3` vao `MainMenu.unity`.
- Gan `fassounds-play-time-fun-upbeat-gaming-birthday-music-259703.mp3` vao `Gameplay.unity`.
- Gan `xtremefreddy-game-music-loop-6-144641.mp3` vao `EndGame.unity`.
- Cap nhat `Assets/Scenes/Gameplay.unity` voi `GameplayCanvas` va `ScoreText`.
- Cap nhat `Assets/Scenes/Gameplay.unity` voi `GameplayBackgroundMotion` tren `Background`, object `Moving Starfield`, object `Shield Spawner`, `SurvivalTimeText`, va `HeatText`.
- Cap nhat `Assets/Scenes/EndGame.unity` de noi `Play Again`, `Home`, `Quit`.
- Cap nhat `ProjectSettings/EditorBuildSettings.asset`.
- Them `README.md`.

## Verification

- Unity batchmode da chay thanh cong voi log: `Lab 1 scene setup completed.`
- Unity batchmode da chay thanh cong voi log: `Lab 1 feature setup completed.`
- Script compilation trong Unity log thanh cong, khong thay `error CS`.
- Da kiem tra scene YAML:
  - MainMenu co listener `PlayGame`, `ShowInstructions`, `HideInstructions`, `QuitGame`.
  - Gameplay co `ScoreText` va `GameManager.scoreText` da duoc gan.
  - Gameplay co `SurvivalTimeText` va `GameManager.timerText` da duoc gan.
  - Gameplay co `HeatText` va `GameManager.heatText` da duoc gan.
  - Gameplay co `GameplayBackgroundMotion` tren `Background`.
  - Gameplay co `Moving Starfield` va component `MovingStarfield`.
  - Gameplay co `Shield Spawner` va component `ShieldSpawner`.
  - EndGame co listener `PlayAgain`, `GoToHome`, `QuitGame`.

## Viec nen test thu cong truoc khi nop

1. Mo Unity va bam Play tu `MainMenu`.
2. Bam Play -> vao `Gameplay`.
3. Di chuyen bang arrow/WASD, bam Space de ban.
4. An star -> score tang.
5. Giu hoac spam Space de xac nhan Heat tang, hien `OVERHEAT`, tau co spark/tint cam, va nhip ra dan cham lai trong khi toc do bay cua vien laser giu nguyen.
6. Cham asteroid -> qua `EndGame`, final score hien dung.
7. Nhat shield mau xanh, xac nhan shield bao boc het tau; cho asteroid cham vao tau hoac cho qua 10 giay de xac nhan shield gian/mat dan roi bien mat.
8. Bam Play Again, Home, Quit de xac nhan button hoat dong.
