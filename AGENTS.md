# Framework Core — Agent Guide

```text
profile: personal
```

게임 베이스·타이틀에서 공유하는 **Inspector attribute · 장르 중립 Utility · 전역 이벤트 · 로컬 TMP** UPM 패키지다. Cursor는 **이 repo + unity-studio-kit** 멀티 루트로 연다.

| Kit | 경로 |
|-----|------|
| 공통 | `unity-studio-kit/docs/common/` · `.cursor/rules/common/` |
| 글쓰기 | `unity-studio-kit/docs/common/WritingGuide.md` |
| 프로필 | `unity-studio-kit/docs/personal/` · `.cursor/rules/personal/` |

## 프로젝트 개요

- **목적:** 베이스·타이틀에서 반복되던 공통 코드를 UPM으로 분리해 재사용
- **Git 루트:** 이 저장소 최상단
- **UPM 루트:** `Packages/com.monet5379.framework-core/`

## 레이아웃

```text
unity-framework-core/
├── AGENTS.md
├── README.md                  ← 소개 · 설계 요약 · 주의점
└── Packages/com.monet5379.framework-core/
    ├── package.json · CHANGELOG.md · README.md   ← 설치 · asmdef 표
    ├── Runtime/Inspector/     Monet5379.Core.Inspector
    ├── Runtime/Utility/       Monet5379.Core.Utility
    ├── Runtime/Event/         Monet5379.Core.Event
    ├── Runtime/Localization/  Monet5379.Core.Localization
    ├── Editor/Inspector/      Monet5379.Core.Inspector.Editor
    ├── Editor/Localization/   Monet5379.Core.Localization.Editor
    └── Tests/Editor/          Monet5379.Core.Localization.Tests (소비 프로젝트 testables로 실행)
```

## 문서

- 문서는 **README와 AGENTS.md만** 둔다. Architecture·Overview·Plan 문서는 만들지 않는다 (Kit personal 규약 대비 override).
- 용어가 늘어나면 `GLOSSARY.md`, 되돌리기 어려운 결정은 `docs/adr/`를 쓸 수 있다. 사용자가 요청할 때만 만든다.
- 사용자 계약·주의점은 README, 코드를 고칠 때 지킬 규칙은 이 파일에 둔다.
- 외부 사이트 링크와 회사·타이틀 이름을 문서에 쓰지 않는다.

## 에이전트가 지킬 것

- Kit **common** + **personal** (위 «문서» override 우선).
- `.meta` 생성·수정·삭제 금지 (소비 프로젝트·Unity가 생성).
- 네임스페이스 변경 금지 — 런타임 `Monet5379`, 에디터 `Monet5379.Inspectors` / `Monet5379.Inspectors.Internal`.
- git 의존(`com.monet5379.conditional-log` · `com.monet5379.tmp-font-pipeline`)은 `package.json`에 넣지 않는다. 패키지 README «함께 pin할 패키지»에 적는다.
- 계약이 바뀌면 패키지 README · repo README를 먼저 고친다.
- Shell에서 Unity `-batchmode` · 프로젝트 `scripts/` 래퍼 실행 금지 — Kit `unity-cli-agent.mdc`.
- 커밋은 사용자 **명시 요청** 시에만. Kit CommitMessages — `type(scope): 한글 제목` + **본문(why) 필수**

## 코드 규칙

- **참조 방향:** Editor asmdef → Runtime asmdef만. Runtime이 Editor를, 패키지가 소비 repo 타입(`GameLogTags` · `UITextEx` 등)을 참조하지 않는다. 로그 태그는 패키지 `[LogTagCatalog]`(`CoreEventLogTags` · `LocalizationLogTags`)에 둔다.
- **Utility는 장르 중립만:** 게임 enum · Addressables 키 · JSON 경로 금지. `Utility/Data/`는 만들지 않고 변환기는 `Utility/Convert/`에 둔다. 예외는 스튜디오 고정 목록 `LanguageNames` 하나.
- **에디터 API:** `UnityEditor`를 쓰는 파일(`GizmoEx` · `GUIEx` 등)은 `using`과 본문을 `#if UNITY_EDITOR`로 감싼다.
- **Domain Reload 대비:** `[RuntimeInitializeOnLoadMethod]`는 제네릭 타입에 붙지 않는다. 제네릭 static 상태는 static ctor에서 비제네릭 레지스트리(`GlobalEventBusRegistry` · `SingletonMonoBehaviourRegistry`)에 Reset을 등록하고, 레지스트리가 `SubsystemRegistration`에서 비운다.
- **Inspector:** Runtime attribute는 동작 없는 stub. 그리기는 `Editor/Inspector/Internal/`. 공개 API는 `FrameworkInspectorBase` · `ButtonDrawer.Append`만 유지한다. attribute를 추가하거나 drawer를 연결하면 README «알려진 제한»을 갱신한다.
- **Event:** 버스는 시그니처 불일치를 등록 시 거부하고, invoke 예외는 로그 후 나머지 콜백을 계속 호출한다. 게임 enum과 `GlobalEvent*` facade는 소비 repo에 둔다.
- **Localization:** `UILocalizedText`는 `LocalizationContext.LanguageChanged`만 구독한다. `LanguageNames`는 int 직렬화이므로 순서를 바꾸지 않고, 추가 시 버전을 올린다.

## 코어 승격 기준

베이스·타이틀 코드를 이 패키지로 옮길지는 기본값이 **옮기지 않음**이다. 세 가지를 모두 만족할 때만 옮긴다.

1. 두 프로젝트 이상에서 같은 코드를 손으로 맞춘 적이 있거나, 곧 다른 프로젝트가 쓴다.
2. 타이틀 enum · 에셋 · 싱글톤 · 서드파티 의존을 끊는 비용이 이중 수정 비용보다 작다 (제네릭 키 < provider 인터페이스 < 서드파티 어댑터 순으로 비싸다).
3. API가 안정적이다.

코어에 두지 않는 것: 타이틀이 확장하는 enum(`GlobalEventType` · `SoundNames` 등), 타이틀 데이터 등록처, 부트·씬 골격, DOTween·LeanPool 등 `Plugins`에 의존하는 코드.

옮길 때는 Unity를 닫고 `.cs`와 `.meta`를 함께 옮겨 GUID를 보존한다. 타이틀 사본에만 있는 수정은 패키지에 먼저 반영한 뒤 사본을 지운다. asmdef끼리는 `autoReferenced`가 적용되지 않으므로 references를 추가한다.

## 태그 전 점검

- [ ] 패키지 폴더에 untracked `.meta`가 없다. git 패키지는 `.meta` 없는 파일을 무시한다.
- [ ] 패키지 코드가 소비 repo 타입을 참조하지 않는다.
- [ ] 새 git 의존이 생기면 패키지 README «함께 pin할 패키지»에 적었다.
- [ ] `package.json` version · 태그 이름 · `CHANGELOG.md` 항목이 같다.
- [ ] 소비 프로젝트 manifest에 `file:` pin을 커밋하지 않았다.

## 이 repo override

| 항목 | 값 |
|------|-----|
| Unity (package.json) | 6000.3 |
| rootNamespace (asmdef) | `Monet5379` |
| UPM id | `com.monet5379.framework-core` |
| 문서 | README · AGENTS.md만 (위 «문서») |

### 커밋 (이 repo)

| 항목 | 값 |
|------|-----|
| 언어 | 한글 |
| scope (정본) | `package`, `docs` |
