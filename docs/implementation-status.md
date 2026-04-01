# EverRPG 구현 현황

> 최종 업데이트: 2026-04-01

---

## 프로젝트 정보

- **프로젝트명**: EverRPG (에버플래닛 감성 캐주얼 3D RPG)
- **엔진**: Unity 2023.2.20f1 (URP)
- **프로젝트 경로**: `D:/Acel_Project/ever_unity/ever/`
- **네임스페이스**: `EverRPG`
- **총 커밋**: 21개
- **총 스크립트**: 62개 (.cs)
- **UI 파일**: 18개 (9 UXML + 9 USS)
- **셰이더**: 1개 (GlobeView.shader)
- **테스트**: 6개

---

## 폴더 구조

```
Assets/
├── 00_Scene/          씬 파일 (미생성)
├── 01_Script/         62개 C# 스크립트
│   ├── Core/          GameManager, ServiceLocator, Auth, SceneLoader, MapPortal, ShopManager, Events
│   ├── Data/          SO 정의 (Item, Skill, Class, Monster, Quest, Map, DropPool, GradeStatTable, ItemInstance)
│   ├── Services/      서비스 인터페이스 + 로컬 구현체 (Inventory, Reward, QuestState, Save)
│   ├── Character/     CharacterStats, PlayerController, PlayerCombat, SkillSlots, LevelSystem, DamageReceiver, SpriteBillboard, SpriteDirectionController
│   ├── Monster/       MonsterFSM, MonsterFSMController, MonsterSpawner
│   ├── Quest/         QuestManager, QuestObjectiveTracker, NPCQuestGiver
│   ├── Inventory/     ItemPickup, InventoryManager, EquipmentManager
│   ├── GlobeView/     GlobeCamera, GlobePicking, GlobeSettings
│   ├── Save/          SaveData
│   └── UI/            HUD, Inventory, Quest, Dialogue, Character, Skill, Map, Settings, Intro, Common
├── 02_Prefab/         Common/ + Course/ (미생성)
├── 03_Data/           SO 인스턴스 (미생성)
├── 04_Setting/        URP 설정
├── 05_Shader/         GlobeView.shader
├── 06_UI/             9 UXML + 9 USS
├── 07_Material/       (비어있음)
├── 08_Animation/      (비어있음)
├── 09_VFX/            (비어있음)
├── 10_Audio/          (비어있음)
├── 13_TableData/      드롭풀/등급테이블 SO (미생성)
└── 99_Test/           EditMode 테스트 6개
```

---

## 구현 완료 목록

### Phase 1: 코어 아키텍처

| 파일 | 역할 | 상태 |
|---|---|---|
| `Core/ServiceLocator.cs` | 전역 서비스 레지스트리 (DI 대체) | 완료 |
| `Core/GameEvent.cs` | SO 기반 이벤트 채널 (void) | 완료 |
| `Core/GameEventListener.cs` | 이벤트 구독 MonoBehaviour | 완료 |
| `Core/GameEventT.cs` | 제네릭 이벤트 (int/string) | 완료 |
| `Core/GameManager.cs` | 서비스 등록 + 플레이어/레벨시스템 초기화 | 완료 |

### Phase 2: 데이터 레이어 (ScriptableObject)

| 파일 | 역할 | 상태 |
|---|---|---|
| `Data/ItemData.cs` | 아이템 템플릿 (장비/소비/퀘스트/재료) + 랜덤 스탯 범위 | 완료 |
| `Data/ItemInstance.cs` | 런타임 아이템 인스턴스 (랜덤 보너스 스탯, GUID) | 완료 |
| `Data/SkillData.cs` | 스킬 데이터 (데미지, 쿨다운, 범위, MP) | 완료 |
| `Data/ClassData.cs` | 직업 데이터 (기본 스탯, 성장, 스킬 풀) | 완료 |
| `Data/MonsterData.cs` | 몬스터 데이터 (스탯, AI 파라미터, 스폰) | 완료 |
| `Data/QuestData.cs` | 퀘스트 데이터 (목표, 대화, 보상) | 완료 |
| `Data/MapData.cs` | 맵 데이터 (씬 이름, 스폰 위치, 연결 맵) | 완료 |
| `Data/DropTable.cs` | 몬스터 드롭 테이블 (에플 + 직접 드롭 + 풀 참조) | 완료 |
| `Data/DropPool.cs` | 레벨대별 장비 풀 (가중치 기반 랜덤 선택) | 완료 |
| `Data/GradeStatTable.cs` | 등급별 랜덤 스탯 규칙 | 완료 |

### Phase 3: 서비스 레이어 (서버 전환 대비)

| 파일 | 역할 | 상태 |
|---|---|---|
| `Services/IInventoryService.cs` | 인벤토리 인터페이스 (ItemInstance + 에플 화폐) | 완료 |
| `Services/LocalInventoryService.cs` | 로컬 구현 + LoadFromSave/ExportToSave | 완료 |
| `Services/IRewardService.cs` | 보상 인터페이스 (에플 + EXP + 아이템) | 완료 |
| `Services/LocalRewardService.cs` | 로컬 보상 처리 (드롭 테이블 연동) | 완료 |
| `Services/IQuestStateService.cs` | 퀘스트 상태 인터페이스 | 완료 |
| `Services/LocalQuestStateService.cs` | 로컬 퀘스트 상태 관리 | 완료 |
| `Services/ISaveService.cs` | 세이브 인터페이스 | 완료 |
| `Services/LocalSaveService.cs` | PlayerPrefs JSON 세이브 | 완료 |

### Phase 4: Globe View

| 파일 | 역할 | 상태 |
|---|---|---|
| `GlobeView/GlobeCamera.cs` | 고정 쿼터뷰 카메라 (플레이어 중앙 고정) | 완료 |
| `GlobeView/GlobeSettings.cs` | 곡률 파라미터 SO | 완료 |
| `GlobeView/GlobePicking.cs` | 터치→월드 좌표 변환 | 완료 |
| `05_Shader/GlobeView.shader` | 버텍스 셰이더 구면 변환 (URP) | 완료 |

### Phase 5: 캐릭터

| 파일 | 역할 | 상태 |
|---|---|---|
| `Character/CharacterStats.cs` | 스탯 계산 (레벨 + 장비 보너스) | 완료 |
| `Character/LevelSystem.cs` | EXP 획득 + 레벨업 판정 | 완료 |
| `Character/DamageReceiver.cs` | 데미지 수신 (방어력 적용) | 완료 |
| `Character/PlayerController.cs` | 조이스틱 이동 + 점프 + 스프라이트 방향 연동 | 완료 |
| `Character/PlayerCombat.cs` | 기본공격 + 스킬 (자동 타겟팅) | 완료 |
| `Character/SkillSlotManager.cs` | 스킬 4슬롯 + 쿨다운 관리 | 완료 |
| `Character/SpriteDirectionController.cs` | 이동 방향 → 4방향 스프라이트 전환 | 완료 |
| `Character/SpriteBillboard.cs` | 2D 스프라이트가 항상 카메라를 향하도록 | 완료 |

### Phase 6: 몬스터 AI

| 파일 | 역할 | 상태 |
|---|---|---|
| `Monster/MonsterFSM.cs` | 상태 머신 (Idle/Patrol/Chase/Attack/Return/Death) | 완료 |
| `Monster/MonsterFSMController.cs` | NavMesh AI 컨트롤러 + 리쉬 시스템 | 완료 |
| `Monster/MonsterSpawner.cs` | 스폰/리스폰 + 보상 처리 + 드롭 스폰 + 퀘스트 보고 | 완료 |

### Phase 7: 퀘스트

| 파일 | 역할 | 상태 |
|---|---|---|
| `Quest/QuestManager.cs` | 퀘스트 수락/완료/보고 중앙 관리 | 완료 |
| `Quest/QuestObjectiveTracker.cs` | 전투/아이템 이벤트 → 퀘스트 보고 브릿지 | 완료 |
| `Quest/NPCQuestGiver.cs` | NPC 퀘스트 부여 + 근접 감지 + 상호작용 | 완료 |

### Phase 8: 인벤토리

| 파일 | 역할 | 상태 |
|---|---|---|
| `Inventory/ItemPickup.cs` | 필드 드롭 자동 획득 + 퀘스트 수집 보고 | 완료 |
| `Inventory/InventoryManager.cs` | 서비스 래퍼 + UI 갱신 이벤트 | 완료 |
| `Inventory/EquipmentManager.cs` | 장비 장착/해제 + 랜덤 스탯 포함 재계산 | 완료 |

### Phase 9: 인증/씬 관리

| 파일 | 역할 | 상태 |
|---|---|---|
| `Core/AuthManager.cs` | 게스트 로그인 + 자동 로그인 | 완료 |
| `Core/CharacterSelectManager.cs` | 캐릭터 생성/선택 (MVP 1캐릭) | 완료 |
| `Core/SceneLoader.cs` | 맵 전환 + 위치 저장/복원 | 완료 |
| `Core/MapPortal.cs` | 포탈 이동 트리거 | 완료 |
| `Core/ShopManager.cs` | 에플로 구매/판매 | 완료 |

### Phase 10: UI (UI Toolkit)

| 화면 | Controller | UXML+USS | 상태 |
|---|---|---|---|
| HUD (조이스틱, 버튼, 상태바) | HUDController, VirtualJoystick, ActionButtons, PlayerStatusBar | HUD.uxml/.uss | 완료 |
| 인벤토리 | InventoryUIController | Inventory.uxml/.uss | 완료 |
| 퀘스트 로그 | QuestLogUIController | QuestLog.uxml/.uss | 완료 |
| NPC 대화 | DialogueUIController | Dialogue.uxml/.uss | 완료 |
| 캐릭터 창 | CharacterWindowController | CharacterWindow.uxml/.uss | 완료 |
| 스킬 관리 | SkillManageUIController | SkillManage.uxml/.uss | 완료 |
| 지도 | MapUIController | MapView.uxml/.uss | 완료 |
| 설정 | SettingsUIController | Settings.uxml/.uss | 완료 |
| Intro (로그인/캐릭터 선택) | IntroUIController | Intro.uxml/.uss | 완료 |
| 패널 관리 | UIManager | - | 완료 |

### Phase 11: 세이브 시스템

| 파일 | 역할 | 상태 |
|---|---|---|
| `Save/SaveData.cs` | 세이브 데이터 구조 (직렬화 가능) | 완료 |
| LocalInventoryService | LoadFromSave / ExportToSave 메서드 | 완료 |

### 테스트

| 파일 | 대상 | 상태 |
|---|---|---|
| `ServiceLocatorTests.cs` | ServiceLocator 등록/조회/리셋 | 완료 |
| `CharacterStatsTests.cs` | 스탯 계산, 데미지, 힐, 레벨업 | 완료 |
| `MonsterFSMTests.cs` | FSM 상태 전환 | 완료 |
| `InventoryServiceTests.cs` | 인벤토리 추가/제거/장착/에플 | 완료 |
| `RewardServiceTests.cs` | 몬스터 킬/퀘스트 보상 | 완료 |
| `QuestStateServiceTests.cs` | 퀘스트 수락/진행/완료 | 완료 |

### 기타

| 항목 | 상태 |
|---|---|
| 전체 코드 한국어 주석 | 완료 (62개 파일) |
| AcelRPG → EverRPG 리네이밍 | 완료 |
| 화폐 gold → 에플(eple) 통일 | 완료 |
| 버그 수정 (컴파일 3 + 로직 6 + 셰이더 1 + 테스트) | 완료 |
| 이슈 트레이싱 (Critical 8 + High 5 + Medium 7) | 수정 완료 |

---

## 미구현 목록

### 코드 작업 (우선순위순)

| 우선순위 | 항목 | 설명 | 복잡도 |
|---|---|---|---|
| **높음** | 데미지 팝업 UI | 공격 시 머리 위 숫자 표시 + 페이드아웃 | 낮음 |
| **높음** | 플레이어 사망/부활 | HP 0 → 사망 처리 → 부활 지점 이동 | 중간 |
| **높음** | 세이브/로드 전체 연동 | GameManager에서 시작 시 로드, 맵 이동 시 자동 저장 | 중간 |
| **중간** | 보스 페이즈 패턴 | MonsterFSM에 Boss 전용 페이즈 로직 | 중간 |
| **중간** | VFX/SFX 매니저 | 스킬 이펙트 스폰, BGM/SFX 재생 관리 | 중간 |
| **중간** | 미니맵 | 현재 맵 내 플레이어/몬스터/NPC 위치 표시 | 중간 |
| **중간** | 상점 UI | 구매/판매 화면 (ShopManager는 구현됨, UI만 미구현) | 낮음 |
| **낮음** | 레벨업 이펙트/알림 | 레벨업 시 시각적 피드백 | 낮음 |
| **낮음** | 아이템 툴팁 | 아이템 터치 시 상세 정보 팝업 | 낮음 |
| **낮음** | 튜토리얼 | 첫 플레이 가이드 | 높음 |

### Unity 에디터 작업

| 항목 | 설명 | 우선순위 |
|---|---|---|
| **Intro.scene** | 로그인 + 캐릭터 선택 화면 씬 | 높음 |
| **Map_Village.scene** | 마을 맵 (NPC, 상점, 퀘스트) | 높음 |
| **Map_Field01.scene** | 필드 맵 (몬스터 스폰) | 높음 |
| **SO 인스턴스 생성** | 직업 3종, 테스트 몬스터, 퀘스트, 아이템, 드롭 풀 | 높음 |
| **프리팹 생성** | 플레이어(2D 스프라이트), 몬스터, NPC, 포탈, 드롭 아이템 | 높음 |
| **NavMesh 베이크** | 몬스터 AI 이동용 | 높음 |
| **Globe View 튜닝** | GlobeRadius, CurveStart, Fog 파라미터 조절 | 중간 |
| **에셋스토어 에셋** | 2D 캐릭터/몬스터 스프라이트, 3D 지형/환경 | 중간 |

---

## 커밋 히스토리

| # | 해시 | 내용 |
|---|---|---|
| 1 | `2708caf` | Unity 프로젝트 초기 셋업 + 폴더 구조 |
| 2 | `632829e` | SO 이벤트 시스템 |
| 3 | `75bd5aa` | ServiceLocator |
| 4 | `202fe79` | Data SO 6종 (Item/Skill/Class/Monster/DropTable/Quest) |
| 5 | `4f57da7` | Service 레이어 4종 + 테스트 |
| 6 | `cee7314` | Globe View 셰이더 + Picking |
| 7 | `a156e80` | Character (Stats/Controller/Combat/SkillSlots) + 테스트 |
| 8 | `fc119c4` | Inventory + Quest 시스템 |
| 9 | `dbcfb74` | Monster AI (FSM/Controller/Spawner) + 테스트 |
| 10 | `e66d971` | UI Toolkit (HUD/Inventory/Dialogue/QuestLog) |
| 11 | `cf5eb5b` | 넘버링 폴더 리팩토링 + GameManager + UIManager |
| 12 | `a0675bc` | Core/Data 한국어 주석 |
| 13 | `a8fdecd` | 나머지 전체 한국어 주석 |
| 14 | `4c43bc6` | ItemInstance + DropPool + 에플 화폐 + GradeStatTable |
| 15 | `38c213f` | Auth/CharSelect/SceneLoader/MapPortal/ShopManager + MapData |
| 16 | `f2edd25` | 버그 9개 수정 + LevelSystem |
| 17 | `d41ef3b` | 수정 파일 주석 보완 |
| 18 | `ba6d248` | 셰이더 + 테스트 컴파일 에러 수정 |
| 19 | `f05373a` | Critical/High 이슈 전체 수정 |
| 20 | `39b7d4b` | GlobeCamera (3인칭 → 이후 고정으로 재작성) |
| 21 | `2c3a7e3` | GlobeCamera 고정 쿼터뷰 재작성 + SpriteDirection + SpriteBillboard |

---

## 핵심 설계 결정 기록

| 결정 | 내용 | 사유 |
|---|---|---|
| **아키텍처** | ScriptableObject 이벤트 기반 + Service Layer | 서버 전환 대비, 느슨한 결합 |
| **Globe View** | 평면 물리 + 버텍스 셰이더 구면 변환 | 에버플래닛 NDC 2011 방식, 성능 영향 없음 |
| **카메라** | 고정 쿼터뷰 (회전/줌 없음) | 에버플래닛 원작 스타일 |
| **캐릭터 렌더링** | 2D 스프라이트 + 빌보드 + 4방향 전환 | 에버플래닛 원작 (3D 맵 + 2D 캐릭터) |
| **화폐** | 에플 (eple, 사과 모양) | gold 대체 |
| **아이템** | ItemData(템플릿) + ItemInstance(런타임 랜덤 스탯) | 장비 드롭 시 랜덤 보너스 필요 |
| **드롭** | DropTable(직접+풀 참조) + DropPool(레벨대별 공유) | 몬스터마다 장비 하나하나 안 써도 됨 |
| **서버 전환** | IService 인터페이스 → Local(MVP) / Server(이후) | 멀티플레이 추가 시 구현체만 교체 |
| **멀티플레이** | MVP 미포함, 아이템 획득 시점만 서버 전환 지점 | 클라이언트: 몬스터 사망→드롭, 서버: 아이템 획득 검증 |

---

## 기술 스택

| 항목 | 선택 |
|---|---|
| 엔진 | Unity 2023.2.20f1 (URP) |
| 언어 | C# |
| UI | UI Toolkit (.uxml + .uss + C#) |
| 셰이더 | HLSL (URP ShaderLab) |
| 데이터 | ScriptableObject + JSON (PlayerPrefs) |
| AI | NavMeshAgent + FSM |
| 테스트 | Unity Test Framework (NUnit) |
| 아트 | Asset Store 에셋 (자체 제작 없음) |
