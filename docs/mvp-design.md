# MVP Design Spec — 에버플래닛 감성 캐주얼 3D RPG

## 프로젝트 개요

에버플래닛(넥슨, 2010~2017) 감성의 캐주얼 3D RPG를 Unity로 개발.
모바일 타겟, 싱글플레이 MVP, 1인 개발.

## 기술 스택

- **엔진:** Unity (모바일 빌드)
- **아키텍처:** ScriptableObject 이벤트 기반
- **UI:** UI Toolkit (.uxml + .uss + C#)
- **아트:** Asset Store 에셋 활용 (자체 제작 없음)
- **데이터:** ScriptableObject (게임 데이터) + JSON (세이브)
- **멀티플레이:** MVP 미포함, 서비스 레이어로 전환 대비

---

## 1. 아키텍처

ScriptableObject 이벤트 기반 아키텍처. 시스템 간 느슨한 결합, 데이터 드리븐 설계.

```
Unity Client (모바일)
├── Presentation Layer — UI(UI Toolkit), Globe Camera, Joystick Input, VFX/SFX
├── Game Logic Layer — Combat, Monster AI, Quest Logic, Character Stats, Skill System
├── Service Layer (인터페이스) — 서버 전환 지점
│   ├── IInventoryService
│   ├── IRewardService
│   ├── IQuestStateService
│   └── ISaveService
│   MVP: Local 구현체 (SO + JSON 로컬 저장)
│   이후: Server 구현체 (REST/WebSocket API)
└── Data Layer — ScriptableObjects (ItemData, SkillData, QuestData, MonsterData, ClassData)
```

### 서버 전환 전략

MVP에서는 모든 로직이 클라이언트에서 동작. 이후 멀티플레이/협동 추가 시 Service Layer 구현체만 교체.

| 시스템 | MVP (클라이언트) | 이후 (서버 전환) |
|---|---|---|
| 글로브 뷰 / 입력 / UI | 클라이언트 | 유지 |
| 몬스터 스폰 / AI / 전투 | 클라이언트 | 유지 |
| 아이템 획득 → 인벤토리 | 로컬 저장 | → 서버 API |
| 전투 보상 (EXP/골드) | 로컬 처리 | → 서버 검증 |
| 퀘스트 진행 상태 | 로컬 저장 | → 서버 API |
| 캐릭터 세이브 | JSON 로컬 | → 서버 DB |

아이템 획득 흐름 (서버 전환 시):
```
클라이언트: 몬스터 사망 → 드롭 테이블로 아이템 오브젝트 생성 (바닥에 떨어짐)
            → 캐릭터가 아이템 획득
                         ↓ (서버 전환 시)
서버: "아이템 X를 획득" 요청 → 검증 → 인벤토리에 추가 → 응답
```

---

## 2. Globe View 시스템

에버플래닛 NDC 2011 발표 기반. 물리는 평면, 렌더링만 구면.

### 핵심 원리

- 게임 로직/물리/충돌은 **평면(flat) 맵**에서 처리
- 렌더링 시 **버텍스 셰이더에서 Globe Transform** 적용하여 구면처럼 보이게 변환
- Globe Transform은 일반 Matrix로 표현 불가 → 셰이더에서 비선형 변환 수행
- 맵에 고정된 경계가 있음 (실제 구체를 한바퀴 도는 구조가 아님)

### 렌더링 파이프라인

```
Local → World → View → [Globe Transform] → Projection
```

- View Space까지는 일반 3D와 동일
- Globe Transform: 카메라로부터의 XZ 거리(d)를 기준으로, 멀수록 Y값을 아래로 변환
  - `Y' = Y - (d² / (2 * R))` (R = 가상 구 반경, 곡률 조절 파라미터)
  - R이 클수록 완만, 작을수록 급격한 곡률

### 구성요소

- **GlobeShader**: 버텍스 셰이더에서 Globe Transform 적용. 법선 벡터도 같이 보정하여 라이팅 자연스럽게.
- **GlobeCamera**: 3인칭 카메라. 평면 맵 위에서 이동/회전. 구면 효과는 순수하게 시각적.
- **Picking**: 화면 터치 → Globe 역변환하여 평면 좌표로 변환 후 레이캐스트.

### 성능

- 버텍스당 간단한 수식 추가 수준, 모바일에서도 부담 없음
- 주의점: 터레인 메시의 버텍스 밀도가 너무 낮으면 각져 보일 수 있으므로 적절한 테셀레이션 필요

### 맵 규모

- 에버플래닛 중규모 느낌 (가상 반경 200~500m 수준의 곡률)
- MVP는 단일 행성(단일 맵)에서 모든 콘텐츠 진행

---

## 3. 전투 시스템

모바일 터치 기반 캐주얼 액션 RPG. 필드에서 바로 전투 (씬 전환 없음).

### 조작

- **왼쪽:** 가상 조이스틱 (이동)
- **우측:** ATK 버튼 (기본 공격) + 스킬 슬롯 4개 + 점프 버튼 + 포션 단축키

### 전투 방식

- 공격 범위 내 가장 가까운 몬스터 **자동 타겟팅**
- 범위 내 몬스터 없으면 허공에 휘두름
- 스킬은 쿨다운 + MP 소모
- 스킬별 단일 타겟/범위 구분

### 스킬 시스템

- 직업별 스킬 풀에서 **4개를 선택하여 슬롯에 장착**
- 스킬 관리 UI에서 보유 스킬 목록 → 4슬롯에 배치

### 직업 3종 (MVP)

**근접 전사 (Warrior)**
- 높은 HP, 근접 범위 공격
- 스킬 풀: 강타, 회전베기, 방어 자세 등

**원거리 궁수 (Ranger)**
- 중간 HP, 먼 거리 공격
- 스킬 풀: 관통 화살, 화살비, 구르기 등

**마법사 (Mage)**
- 낮은 HP, 높은 MP, 강한 범위
- 스킬 풀: 파이어볼, 프로스트 노바, 텔레포트 등

---

## 4. 퀘스트 시스템

NPC 대화 → 목표 부여 → 보상 구조. 데이터 드리븐 (ScriptableObject).

### 퀘스트 구분 3종

- **메인 퀘스트:** 스토리 순차 진행, 새 지역/기능 해금 트리거, 높은 보상
- **서브 퀘스트:** 선택적 1회성, 독립 수행, 동시 여러 개 진행 가능, 레벨 조건 해금
- **반복 퀘스트:** 일일/주간 등 리셋, 반복 수행 가능

### 목표 타입 3종

- **킬:** 특정 몬스터 N마리 처치
- **수집:** 아이템 N개 모으기 (드롭 또는 필드 채집)
- **액션:** NPC 찾아가기, 특정 위치 도달, 오브젝트 상호작용 등 행동 기반

### 퀘스트 흐름

```
NPC 발견 (! 마커) → 대화/수락 → 목표 수행 (화면 우측 상단 트래커)
→ NPC 보고 (? 마커) → 보상 획득 (EXP/골드/아이템)
```

### 데이터 구조

```
QuestData (ScriptableObject)
├── questId: string
├── questName: string
├── questType: enum (Main / Sub / Repeat)
├── description: string
├── requiredLevel: int
├── prerequisites: QuestData[]
├── objectives: Objective[]
│   ├── type: enum (Kill / Collect / Action)
│   ├── targetId: string
│   └── amount: int
├── dialogues: DialogueData
│   ├── onOffer: string[]
│   ├── onProgress: string[]
│   └── onComplete: string[]
└── rewards: Reward[]
    ├── exp: int
    ├── gold: int
    └── items: ItemData[]
```

---

## 5. 인벤토리 & 아이템 시스템

인벤토리 + 장비 + 소비 아이템. IInventoryService로 서버 전환 대비.

### 아이템 분류 4종

- **장비 (Equipment):** 장착 시 스탯 변화. 등급 5단계 (일반→고급→희귀→영웅→전설)
- **소비 (Consumable):** HP/MP 포션, 버프 물약. 스택 가능 (최대 99). 전투 중 단축키 사용.
- **퀘스트 (Quest):** 퀘스트 진행용. 별도 탭, 버리기 불가, 완료 시 자동 제거.
- **재료 (Material):** 추후 제작 시스템용. MVP에서는 판매/보관만. 스택 가능.

### 장비 슬롯 7개

무기 / 투구 / 상의 / 하의 / 장갑 / 신발 / 악세서리 x1

### 인벤토리 UI

- 좌측: 캐릭터 장비 장착 화면 + 스탯 요약
- 우측: 가방 그리드 (탭 필터: 전체/장비/소비/퀘스트/재료)
- 정렬/판매 기능

### 서비스 인터페이스

```
IInventoryService
├── AddItem(itemId, amount)
├── RemoveItem(itemId, amount)
├── EquipItem(slotType, itemId)
├── UnequipItem(slotType)
├── GetInventory()
├── GetEquipped()
└── UseItem(itemId)
```

---

## 6. 몬스터 AI 시스템

클라이언트에서 처리. FSM 기반 행동 패턴.

### 상태 머신 (FSM)

```
Idle/Patrol → (aggro 범위 진입) → Chase → (공격 범위 진입) → Attack
                                                                 ↓
                                                          HP 0 → Death → 드롭 → 리스폰 타이머
Chase ← (공격 범위 이탈) ← Attack
Chase → (리쉬 범위 초과) → Return → (스폰 도착) → Idle
```

### 리쉬 시스템

스폰 지점에서 최대 추적 거리(leashRange) 초과 시 전투 포기하고 스폰 지점으로 복귀.

### 몬스터 등급 3종

- **일반:** 기본 FSM, 단순 공격 1종, 낮은 스탯, 빠른 리스폰
- **엘리트:** 강화된 스탯 (일반의 3~5배 HP), 스킬 없음, 높은 보상, 느린 리스폰
- **보스:** 메인 퀘스트 연동, 페이즈별 패턴 변화, 고유 드롭 테이블

### 데이터 구조

```
MonsterData (ScriptableObject)
├── monsterId: string
├── displayName: string
├── level: int
├── monsterGrade: enum (Normal / Elite / Boss)
├── stats
│   ├── maxHp: int
│   ├── atk: int
│   ├── def: int
│   └── moveSpeed: float
├── ai
│   ├── aggroRange: float
│   ├── attackRange: float
│   ├── leashRange: float
│   ├── patrolRadius: float
│   └── attackCooldown: float
├── drops: DropEntry[]
│   ├── itemId: string
│   ├── chance: float
│   └── amountRange: int[]
├── expReward: int
└── goldReward: int[] (min~max)
```

---

## 7. Intro 씬 (로그인 + 캐릭터 선택)

### 로그인

- MVP: 게스트 로그인 (PlayerPrefs에 고유 ID 저장)
- 한번 로그인하면 로그아웃 전까지 자동 로그인
- 이후 확장: Google, Apple 소셜 로그인

### 캐릭터 생성 및 선택

- MVP: 1캐릭터만 생성 가능
- 직업 3종(전사/궁수/마법사) 중 선택
- 캐릭터명 입력
- 이후 확장: 다중 캐릭터 슬롯

### 진입 흐름

```
앱 시작 → 자동 로그인 체크
  ├── 저장된 ID 있음 → 캐릭터 존재? → 마지막 맵으로 이동
  └── 저장된 ID 없음 → 게스트 로그인 → 캐릭터 생성 → 첫 번째 맵 이동
```

### 데이터 구조

```
AuthData (PlayerPrefs)
├── guestId: string          고유 게스트 ID (GUID)
├── isLoggedIn: bool         로그인 상태
└── lastLoginTime: string    마지막 로그인 시각

CharacterSaveData
├── characterName: string
├── classId: string
├── level: int
├── lastMapId: string        마지막 위치 맵
└── lastPosition: float[]    마지막 위치 좌표
```

---

## 8. 맵/씬 관리 시스템

### 구조

- 각 맵 = Unity 씬 1개
- 씬 전환은 SceneManager.LoadScene 사용
- 맵 간 이동은 포탈/워프 오브젝트로 트리거

### 씬 구성

```
00_Scene/
├── Intro.scene           로그인 + 캐릭터 선택
├── Map_Village.scene     마을 맵 (시작 지점, NPC, 상점)
├── Map_Field01.scene     필드 맵 (몬스터 스폰)
└── ...                   추후 맵 추가
```

### MapData SO

```
MapData (ScriptableObject)
├── mapId: string            "map_village"
├── displayName: string      "평화로운 마을"
├── sceneName: string        "Map_Village" (Unity 씬 이름)
├── spawnPosition: Vector3   기본 스폰 위치
└── connectedMaps: MapConnection[]
    ├── targetMap: MapData
    └── portalPosition: Vector3
```

### 맵 이동 흐름

```
포탈 오브젝트 접근 → 상호작용 → 현재 위치 저장 → 로딩 화면 → 새 씬 로드 → 스폰 위치에 캐릭터 배치
```

---

## 9. UI 메뉴 시스템

### 인게임 메뉴 (6종)

| 메뉴 | 설명 | 구현 상태 |
|---|---|---|
| 캐릭터 창 | 스탯, 레벨, 경험치, 외형 확인 | 신규 |
| 인벤토리 | 아이템 관리, 장비 장착 | 구현 완료 |
| 스킬 | 보유 스킬 목록, 4슬롯 장착 관리 | 신규 |
| 퀘스트 | 진행중/완료 퀘스트 목록 | 구현 완료 |
| 지도 | 현재 맵 + 이동 가능한 맵 표시 | 신규 |
| 설정 | 사운드/그래픽/로그아웃 | 신규 |

### Intro 씬 UI

| 화면 | 설명 |
|---|---|
| 로그인 화면 | 게스트 로그인 버튼 (MVP) |
| 캐릭터 생성 | 직업 선택 + 캐릭터명 입력 |
| 캐릭터 선택 | 기존 캐릭터 표시 + 게임 시작 버튼 |

---

## 참고 자료

- [에버플래닛의 글로브뷰 렌더링 NDC2011](https://www.slideshare.net/veblush/ndc2011-12716923) — Globe View 기술 원리
