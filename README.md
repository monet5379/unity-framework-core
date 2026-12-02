# Framework Core

> Unity 게임 여러 타이틀이 함께 쓰는 **에디터 확장 · 유틸리티 · 전역 이벤트 · 로컬라이즈 UI** UPM 패키지

![Unity](https://img.shields.io/badge/Unity-6000.3%2B-black) ![version](https://img.shields.io/badge/version-0.3.7-blue) ![UPM](https://img.shields.io/badge/UPM-git%20URL-informational)

<!-- TODO: 인스펙터 [Button]·FoldoutGroup·ShowIf가 동작하는 GIF 1장 -->

## 왜 만들었나

진행하던 게임 프로젝트에서 공통 기능을 떼어 내, **다른 프로젝트에 바로 적용할 수 있는 패키지**로 만들었습니다. 옮기는 김에 기존 코드에서 미숙했던 부분(게임 코드와의 결합, 정적 상태 초기화, 실행 순서 의존 등)도 다시 설계했습니다. 아래 「설계에서 신경 쓴 점」이 그 결과입니다.

분리할 때 지킨 기준은 두 가지입니다.

- **유료 인스펙터 플러그인 없이** 필드 그룹, 조건부 표시, 인스펙터 버튼을 쓸 수 있을 것
- **게임 도메인 코드는 넣지 않을 것.** 게임별 enum, JSON 로더, Addressables 경로는 각 타이틀에 남기고, 패키지는 장르와 무관한 부분만 담당

## 핵심 기능

| 모듈 | 하는 일 | 대표 타입 |
|------|---------|-----------|
| **Inspector** | Odin과 같은 이름의 attribute로 인스펙터를 구성 (UI Toolkit으로 그림) | `[Button]` `[FoldoutGroup]` `[ShowIf]` `[InfoBox]` |
| **Event** | enum을 키로 쓰는 타입 안전 전역 이벤트 버스 | `GlobalEventBus<TKey>` |
| **Localization** | 언어 전환 시 TMP 텍스트·폰트·타이포그래피를 갱신 | `UILocalizedText` `ILocalizationSource` |
| **Utility** | 확장 메서드, 컬렉션, 싱글턴, `MonoBehaviour` 베이스 | `XBehaviour` `Deck` `ListMultiMap` |

### 사용 예

```csharp
public class Enemy : XBehaviour
{
    [FoldoutGroup("Stats")] [SerializeField] int _hp;
    [FoldoutGroup("Stats")] [SerializeField] bool _isBoss;
    [ShowIf(nameof(_isBoss))] [SerializeField] GameObject _bossUI;

    [Button("Full Heal")]
    void FullHeal() => _hp = 100;          // 에디터 버튼 · Undo 기록
}
```

```csharp
// 게임 쪽은 enum과 얇은 facade만 둔다
GlobalEvent<int>.Register(GlobalEventType.SCORE_CHANGED, OnScoreChanged);
GlobalEvent<int>.Send(GlobalEventType.SCORE_CHANGED, 120);
```

<!-- TODO: 위 예제는 API 시그니처 기준으로 작성. 실제 컴파일 확인 후 교체 -->

## 설계에서 신경 쓴 점

**1. Runtime에는 선언만, 그리기는 Editor에서**
attribute는 Runtime asmdef에 동작 없는 stub으로 두고, 그리기·캐시·조건 평가는 Editor asmdef가 맡습니다. 그래서 빌드에 에디터 코드가 섞이지 않고, Odin 이름을 그대로 쓰므로 나중에 Odin으로 바꿔도 attribute를 고칠 필요가 없습니다.

**2. 제네릭 정적 클래스의 Domain Reload 문제**
Enter Play Mode 옵션으로 Domain Reload를 끄면 정적 상태가 남습니다. 그런데 `[RuntimeInitializeOnLoadMethod]`는 제네릭 타입에 붙지 않습니다. 그래서 `GlobalEventBus<TKey>`의 static 생성자가 자신의 Clear를 비제네릭 `GlobalEventBusRegistry`에 등록하고, Registry가 `SubsystemRegistration` 시점에 한 번에 비우게 했습니다. 새 enum 버스를 추가해도 따로 등록할 필요가 없습니다.

**3. 콜백 하나가 실패해도 이벤트 전체가 죽지 않게**
대상이 파괴된 콜백은 WeakReference로 감지해 Send 전에 정리합니다. invoke 중 예외가 나면 로그만 남기고 나머지 콜백은 계속 호출합니다. 등록 시그니처가 맞지 않으면 등록 시점에 거부합니다.

**4. 로컬라이즈는 의존성 역전으로 분리**
패키지는 `ILocalizationSource` 인터페이스만 알고, 문자열 테이블·폰트 로딩은 게임이 구현해 `BeforeSceneLoad`에 등록합니다. 첫 씬의 `OnEnable`이 부트 코드보다 먼저 실행되는 순서 문제도 이 시점 선택으로 해결했습니다.

## 구성

```text
Monet5379.Core.Inspector          Runtime  attribute stub
Monet5379.Core.Inspector.Editor   Editor   UI Toolkit 인스펙터 · [Button]
Monet5379.Core.Utility            Runtime  → Inspector
Monet5379.Core.Event              Runtime
Monet5379.Core.Localization       Runtime  → Inspector · Utility · TMP
Monet5379.Core.Localization.Editor Editor  [StringTableKey] 드롭다운
```

게임 코드는 필요한 asmdef만 참조합니다. 참조 방향은 항상 Editor에서 Runtime 쪽으로만 갑니다.

## 설치

**Package Manager → + → Install package from git URL**

```text
https://github.com/monet5379/unity-framework-core.git?path=/Packages/com.monet5379.framework-core#v0.3.7
```

함께 설치할 패키지(UPM git 패키지는 전이 의존을 자동으로 풀지 못합니다): [`com.monet5379.conditional-log`](https://github.com/monet5379/unity-conditional-log) · [`com.monet5379.tmp-font-pipeline`](https://github.com/monet5379/unity-tmp-font)

자세한 설치 방법과 asmdef 참조 표는 [패키지 README](Packages/com.monet5379.framework-core/README.md)를 보세요.

## 실제 사용처

[unity-framework](https://github.com/monet5379/unity-framework)는 이 패키지를 쓰는 게임 베이스 프로젝트입니다. 부트 씬, Addressables, 세이브, 디버그 GUI를 포함합니다.
## 사용할 때 주의할 점

- **Inspector 일괄 적용:** 전용 `CustomEditor`가 없는 모든 `MonoBehaviour` · `ScriptableObject`에 이 인스펙터가 적용됩니다. 전용 에디터가 있는 타입에서 attribute를 쓰려면 `FrameworkInspectorBase`를 상속하거나 `ButtonDrawer.Append`를 호출하세요.
- **`[Button]`:** 에디터에서만 호출됩니다. 코루틴 메서드는 비활성화되고, 파라미터가 있으면 모두 기본값이 있어야 합니다. 호출은 Undo에 기록됩니다.
- **`ReadOnly` 이름 충돌:** `Monet5379.ReadOnlyAttribute`와 `UnityEngine.ReadOnlyAttribute`를 한 파일에서 섞어 쓰지 마세요.
- **로컬라이즈 등록 시점:** `ILocalizationSource`는 `BeforeSceneLoad`에 등록해야 첫 씬의 `UILocalizedText`가 텍스트를 받습니다. 등록 전에는 아무 동작도 하지 않습니다.
- **`LanguageNames` 순서:** int로 저장되므로 기존 항목의 순서를 바꾸지 마세요.
- **fork 사본 정리:** 타이틀에 이 패키지와 같은 코드의 사본이 남아 있으면 GUID가 충돌합니다. pin 전에 사본을 지우세요.

## 버전 관리

[SemVer](https://semver.org/)와 git 태그로 배포하고, 변경 사항은 [CHANGELOG](Packages/com.monet5379.framework-core/CHANGELOG.md)에 기록합니다.

## 알려진 제한

- 조건식은 멤버 이름만 지원하고, Odin의 `@` 표현식은 평가하지 않습니다.
- `HideLabel` · `ShowIfGroup`은 attribute만 있고 drawer는 아직 없습니다.
- 자동화 테스트가 아직 없습니다. <!-- TODO: EditMode 테스트 추가 후 이 줄 제거 -->

## 개발 방식

<!-- 선택: AI 에이전트 사용을 밝힐지 결정 -->
설계 결정과 리뷰는 직접 하고, 구현의 일부는 AI 코딩 에이전트(Claude Code · Cursor)와 함께 진행했습니다. 에이전트 작업 규칙은 [AGENTS.md](AGENTS.md)에 있습니다.
