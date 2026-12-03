# Changelog

이 파일은 [Semantic Versioning](https://semver.org/) 형식을 따른다.

## [Unreleased]

## [0.4.1] - 2026-12-04

### Changed

- **동작 변경:** `UseRole`이 꺼져 있거나 테이블에 그 역할 정의가 없으면 `FontStyles`를 건드리지 않는다. 0.4.0까지는 `FontStyles.Normal`로 덮었다. 이제 TMP 컴포넌트에 둔 스타일이 그대로 보인다

### Notes

- 역할 없이 TMP 컴포넌트에 Bold·Italic 등을 직렬화해 둔 텍스트는 업그레이드 후 그 스타일로 보인다. Normal이 의도였다면 컴포넌트 값을 Normal로 고치거나 역할을 붙인다
- Git URL pin: `https://github.com/monet5379/unity-framework-core.git?path=/Packages/com.monet5379.framework-core#v0.4.1`

## [0.4.0] - 2026-12-03

### Removed

- **Breaking:** 레거시 텍스트 용도(`TextUsage`) 경로를 지웠다. 텍스트 스타일은 역할(`UseRole` · `Role`)로만 정한다
  - `LocalizedTextUsage` 열거형 · `LocalizedTextStyleEntry`
  - `LocalizedTextStyleTable.TryGetStyle(LocalizedTextUsage, ...)` · 직렬화 필드 `_entries`
  - `LocalizedTextTypographyBinding.TextUsage` · `TextUsageString` · `ValidateEnumStrings` · `AutoSetting`
- `UseRole`이 꺼져 있으면 기본 크기와 `FontStyles.Normal`을 쓰고 줄 간격·자간을 건드리지 않는다. 0.3.8에서 `TextUsage`가 `None`일 때와 같다

### Notes

- 기존 프리팹·씬·테이블에 남은 `TextUsage` · `TextUsageString` · `_entries` 줄은 Unity가 무시하고 다음 저장 때 지운다. 0이 아닌 `TextUsage`를 쓰던 텍스트는 업그레이드 전에 `Role`로 옮겨야 크기·굵기가 유지된다
- Git URL pin: `https://github.com/monet5379/unity-framework-core.git?path=/Packages/com.monet5379.framework-core#v0.4.0`

## [0.3.8] - 2026-12-03

### Added

- `LocalizedTextRole` (`Display=0` · `Title=1` · `Heading=2` · `Body=3` · `Button=4` · `Caption=5` · `Badge=6`)와 역할 정의 `LocalizedTextRoleStyle`(크기·`FontStyles`·줄 간격·자간)
- `LocalizedTextStyleTable` — 역할 정의 목록 · `TryGetRoleStyle` · `SetRoleStyle`
- `LocalizedTextTypographyBinding.UseRole` · `Role` — 켜면 역할 정의를 `TextUsage`보다 먼저 적용한다. 끄면 기존 동작 그대로다
- 패키지 EditMode 테스트 asmdef `Monet5379.Core.Localization.Tests` (`Tests/Editor/`)

### Removed

- repo `docs/` (Architecture · CorePromotion) — 설계 요약은 repo README, 변경 규칙은 AGENTS.md로 옮겼다

### Notes

- Git URL pin: `https://github.com/monet5379/unity-framework-core.git?path=/Packages/com.monet5379.framework-core#v0.3.8`

## [0.3.7] - 2026-11-09

### Changed

- `UILocalizedText` — Awake·AutoSetting에서 TMP `raycastTarget`을 끈다
- `XBehaviour.SetGameObjectName` — 메서드는 항상 존재하고, 이름 변경은 에디터에서만 수행한다
- `XBehaviour` Auto* 훅 주석 — 해당 클래스 범위만 다루고 하위 Auto를 연쇄 호출하지 않음을 명시

### Notes

- Git URL pin: `https://github.com/monet5379/unity-framework-core.git?path=/Packages/com.monet5379.framework-core#v0.3.7`

## [0.3.6] - 2026-11-06

### Changed

- `ButtonAttribute.HideUnlessOverridden` — 계층 어딘가에서 `override`되면 하위 타입 인스펙터에도 버튼을 그린다. 인스펙터 대상이 직접 선언하지 않아도 된다
- `XBehaviour.AutoAddComponents` — 추가 전에 `AutoGetComponents`를 호출해 캐시를 먼저 채운다

### Notes

- Git URL pin: `https://github.com/monet5379/unity-framework-core.git?path=/Packages/com.monet5379.framework-core#v0.3.6`

## [0.3.5] - 2026-11-05

### Added

- `ButtonAttribute.HideUnlessOverridden` — 인스펙터 대상 타입이 메서드를 직접 선언한 경우에만 버튼을 그린다

### Changed

- `XBehaviour.AutoGetComponents` · `AutoAddComponents` · `AutoSetting` · `AutoNaming` — `HideUnlessOverridden`. override하지 않은 파생 인스펙터에서는 버튼이 보이지 않는다. `AutoAddComponents` · `AutoNaming` 훅을 추가한다

### Notes

- Git URL pin: `https://github.com/monet5379/unity-framework-core.git?path=/Packages/com.monet5379.framework-core#v0.3.5`

## [0.3.4] - 2026-11-04

### Added

- `LocalizedTextContentBinding.UseTmpTextWhenStringKeyEmpty` — StringKey가 비어 있을 때 Awake에 TMP 문자열을 `_content`로 1회 캡처해 refresh 후에도 placeholder를 유지 (기본 off)

### Notes

- Git URL pin: `https://github.com/monet5379/unity-framework-core.git?path=/Packages/com.monet5379.framework-core#v0.3.4`

## [0.3.3] - 2026-11-04

### Fixed

- `SingletonMonoBehaviour<T>` — 에디터에서 Play를 반복하면 `_applicationIsQuitting`이 남아 `Instance`가 null을 반환하던 문제. `SubsystemRegistration`에서 static을 초기화한다

### Changed

- `docs/architecture/` — Event·Localization Architecture에 Flow·변경 가이드 보강 · 목차에 Localization 추가
- repo `README.md` — Event·Localization asmdef 목록 반영
- `docs/CorePromotion.md` — 코어 승격 조건 · 개발·이전 절차 · 태그 전 점검 추가

### Notes

- Git URL pin: `https://github.com/monet5379/unity-framework-core.git?path=/Packages/com.monet5379.framework-core#v0.3.3`

## [0.3.2] - 2026-11-03

### Fixed

- `LocalizedTextContentBinding` — Framework 전용 `UITextEx.ResetText` 호출 제거 (패키지 asmdef에서 CS1061)
- `Runtime/Localization/Localized/` 폴더 `.meta` 추가 (immutable PackageCache import 경고)

### Notes

- Git URL pin: `https://github.com/monet5379/unity-framework-core.git?path=/Packages/com.monet5379.framework-core#v0.3.2`

## [0.3.1] - 2026-11-03

### Fixed

- `Monet5379.Core.Localization` · `Monet5379.Core.Localization.Editor` asmdef 및 신규 Runtime/Editor 스크립트 `.meta` 누락 — UPM import 후 `Monet5379.Core.Localization` 어셈블리 미생성

### Notes

- Git URL pin: `https://github.com/monet5379/unity-framework-core.git?path=/Packages/com.monet5379.framework-core#v0.3.1`

## [0.3.0] - 2026-11-03

### Added

- `Monet5379.Core.Localization` — `LanguageNames` · `ILocalizationSource` · `LocalizationContext` · `LocalizationLogTags` · `UILocalizedText` · binding · `LocalizedTextStyleTable` · `[StringTableKey]`
- `Monet5379.Core.Localization.Editor` — `StringTableKeyDrawer` · catalog (기본 `StringUI.json` · `StringDialogue.json` 경로)

### Notes

- Git URL pin: `https://github.com/monet5379/unity-framework-core.git?path=/Packages/com.monet5379.framework-core#v0.3.0`
- 소비 프로젝트는 `com.monet5379.conditional-log` · `com.monet5379.tmp-font-pipeline`를 함께 pin한다.

## [0.2.0] - 2026-11-03

### Added

- `Monet5379.Core.Event` — `GlobalCallback` · `GlobalEventBus<TKey>` · `GlobalEventBusRegistry` · `CoreEventLogTags`

### Notes

- Git URL pin: `https://github.com/monet5379/unity-framework-core.git?path=/Packages/com.monet5379.framework-core#v0.2.0`
- 소비 프로젝트는 `com.monet5379.conditional-log`를 함께 pin한다 (`Monet5379.Core.Event` · `Monet5379.Core.Utility` asmdef 참조).

## [0.1.2] - 2026-11-03

### Fixed

- `package.json.meta` · `Monet5379.Core.Inspector.Editor.asmdef.meta` — `guid` 32자 16진수 규격 (Unity import 경고·에러)

## [0.1.1] - 2026-11-03

### Fixed

- UPM import — 누락된 폴더·`asmdef` `.meta` 추가 (`Monet5379.Core.*` 컴파일)
- `Runtime/Utility/Extension` GUID — `Assets/Project/Scripts/Utility/Extension`과 충돌 제거

## [0.1.0] - 2026-11-03

### Added

- UPM 골격 — `Monet5379.Core.Inspector` · `Monet5379.Core.Utility` · `Monet5379.Core.Inspector.Editor` asmdef
- `unity-framework`에서 Inspector·Utility·Editor Inspector 코드 이전 (별도 작업)

### Notes

- Git URL pin (릴리스 후): `https://github.com/monet5379/unity-framework-core.git?path=/Packages/com.monet5379.framework-core#v0.1.0`
- 소비 프로젝트는 `com.monet5379.conditional-log`를 함께 pin한다 (`Monet5379.Core.Utility` asmdef 참조).
