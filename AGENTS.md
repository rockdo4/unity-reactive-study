# AGENTS.md

Unity 6.7(6000.7.1f1) / URP 17.7 프로젝트. 모든 코딩 에이전트의 공통 지침.

## 편집 금지 (Unity가 관리)

- `*.meta` — Unity가 GUID와 함께 자동 생성.
- `*.unity`·`*.prefab`·`*.asset`·`*.mat` 등 YAML 자산 — 에디터로만 편집, 텍스트 직접 편집 금지.
- `Packages/packages-lock.json`, `ProjectSettings/` — Unity·Package Manager가 관리.

## 코드

- 위치 `Assets/Scripts/`. 기능 단위 폴더마다 `.asmdef`(이름=폴더 경로, 에디터 전용은 Editor asmdef로 분리).
- 스타일은 `.editorconfig`(C# 4-space, max 120). 자동 포매터 훅은 쓰지 않는다. **커밋 전에 `npm run format:changed`**(변경·신규 파일만 CSharpier·Prettier)를 실행한다.
- 입력은 Input System(레거시 Input Manager 금지), 렌더는 URP.
- 플레이 모드에 들어갈 때 도메인 리로드를 하지 않는다. static 필드·이벤트가 있는 타입은 `partial`로 선언하고 `[AutoStaticsCleanup]`(`Unity.Scripting.LifecycleManagement`)을 붙여 이전 실행 값을 지운다. 값을 일부러 유지할 때만 `[NoAutoStaticsCleanup]`을 쓴다(둘 다 없으면 경고 UAL0010). 이런 코드가 `Docs/`의 코드 블록에도 실려 있으면 똑같이 고친다.

## 씬·프리팹 관리

**커밋된 씬·프리팹이 정본**이다. 씬·프리팹을 코드로 생성하는 도구는 두지 않는다. 상세는 `Docs/데모/씬·패키지 관리 가이드.md`.

- 고칠 때는 열린 에디터를 `unity command`(`com.unity.pipeline`)로 직접 편집하고 저장한다: `scene open` → `gameobject`/`component set_field` 등 → `scene save`. 일괄 작업은 `script eval`로 C#을 실행한다. Git Bash에서 `/Canvas/...` 같은 계층 경로를 인자로 넘길 때는 `MSYS_NO_PATHCONV=1`을 붙인다.
- 되돌리기는 git으로 한다(`git restore <씬>`). 에디터에서 그 씬을 열어 둔 상태였다면 다시 연다.
- 자산을 옮길 때는 `AssetDatabase.MoveAsset`(GUID 유지)으로 옮긴다.

## 컴파일·테스트

- Unity 에디터가 컴파일한다. `dotnet build`/`dotnet test`로 검증하지 않는다(.csproj는 IDE용이며 Unity가 재생성).
- 코드 변경 후 열린 에디터에서 `unity` CLI로 에러를 확인한다(아래 「유니티 에디터 사용 규칙」). 테스트는 Unity Test Framework.

## 강의 자료·배포

- **강사용 데모 씬**은 `Assets/Scenes/`의 `ReactiveBasics`(1부 통합 기초, 5섹션 2열)·`ReactiveClicker`(2부)·`TimingBar`(과제 정본)이며 커밋된 파일이 정본이다. **학생 씬**은 `Assets/StudentPackage/Scenes/`의 같은 구성 3개로, 데모 컴포넌트 대신 `My*`가 연결되어 있다.
- **학생 배포**: 교안은 노션, 데모는 `Assets/StudentPackage/`(클래스명 `My*`, **R3 본문을 비운 스켈레톤** — 수업 중 강사와 한 줄씩 라이브 코딩)에서 익스포트한 **필수 패키지 2종**(① 1부 기초 통합 + 공통 폰트/TMP, ② 2부 클리커) + **선택 1종**(③ 타이밍 바 — capstone 스캐폴드, 아래 capstone 항목)으로 배포한다(학생은 빈 URP 프로젝트, 1부 패키지를 가장 먼저 임포트). 배포되는 `My*` 코드는 **주석을 전부 제거**해 배포한다(안내는 따라하기 문서·강의로). StudentPackage의 씬·스크립트는 커밋한다. 절차·운영 규칙은 `Docs/강사용/00. 학생 배포 가이드.md`.
- **동기화 규칙**: 강사용 런타임 코드(`Assets/Scripts/`)나 씬 구성을 바꾸면 → 대응 `My*` 스크립트(`Assets/StudentPackage/Scripts/`)와 학생 씬을 에디터에서 같이 고치고 → 해당 패키지를 다시 익스포트한다. `My*`의 직렬화 필드명은 원본과 **동일**해야 하며, 이름을 바꾸면 학생 씬의 연결이 끊어지므로 다시 연결한다.
- **내보내기**: `Tools > Reactive Study > Student Package > Export …` 메뉴 또는 `unity command student_package export --project-path . --output <폴더> [--package all|1|2|3]`(`Assets/Editor/StudentPackageCreator.cs`). 새 파일은 이 스크립트의 목록에 직접 추가해야 패키지에 들어간다.
- **NuGet DLL**(`Assets/Packages/`)은 커밋한다. 갱신은 `NuGet > Manage NuGet Packages`로 하고 R3 코어와 `R3.Unity`(git URL 태그)의 버전을 맞춘다.
- **capstone 과제(타이밍 바)**: 두 난이도로 낸다. **A. 자력 완성(기본)** — 빈 씬에서 UI·코드 전부 학생이(두더지 모델). **스켈레톤·학생 패키지 없이** 완성본 윈도우 빌드 + 과제 명세만 배포. **B. UI 제공 스캐폴드(선택)** — UI·필드 와이어링까지 된 학생 패키지(③ `R3Lecture-Student-3-TimingBar`: `ReactiveTimingBar` 씬 + `MyTimingBarModel`/`MyTimingBarPresenter` 스켈레톤)를 배포, 학생은 Model 규칙 + Presenter R3만 채운다. B 스켈레톤은 1·2부와 달리 **빈 메서드 골격도 안 주고**(`Start()`만 비움) 스트림 구조까지 학생이 설계한다 — `My*` 필드명은 원본 `TimingBarPresenter`와 동일하게 유지한다. 모범답안(강사 전용)은 `Assets/Scripts/TimingBar/`(MVP: `TimingBarModel`/`TimingBarPresenter`), 정본 씬은 `Assets/Scenes/TimingBar.unity`(빌드·시연용). 학생 명세 `Docs/과제/`(A·B 각 1종), 운영 `Docs/강사용/07...`.
- **문서**: `Docs/교안/`(학생용·노션 배포, 01~05) — **순수 개념·이론·일반 코드 예제만** 담고 데모 따라하기·씬 이름·저장소 경로(`Assets/...`)·강사용 링크·타 차시 인용은 넣지 않는다(각 장은 독립적으로 읽힌다). 데모 따라하기·시연 대본은 `Docs/강사용/`(차시별 이론/따라하기 + 사전 학습·학생 배포 가이드)에 둔다. 연습문제(실습)는 강의에서 빠졌고 `Archive/실습/`에 보관한다.

## 유니티 에디터 사용 규칙

- 에디터는 **원본 체크아웃에 열린 하나만** 쓴다. worktree를 만들지 않고 원본 체크아웃에서 작업한다.
- 에디터가 필요한 작업(씬·프리팹·에셋 변경, 플레이 모드, 테스트, 빌드)은 **한 번에 한 에이전트**만 한다. 문서 편집·코드 읽기처럼 에디터가 필요 없는 작업은 동시에 해도 된다.
- `unity` CLI(`com.unity.pipeline`)에는 항상 `--project-path`를 붙인다.
- 패키지 추가·제거는 `unity command package add|remove --project-path . --name <패키지> --confirm true --wait true`로 한다(`packages-lock.json`도 에디터가 갱신). 에디터가 닫혀 있을 때만 `Packages/manifest.json`을 직접 고친다.
- 검증 — 실행 중인 에디터를 재사용한다(`unity status`로 연결 확인). `unity build`는 배치 모드로 에디터를 새로 띄우므로 에디터가 열려 있을 때는 쓰지 않는다:
    - 컴파일: `unity recompile --project-path .` → `unity command console get --project-path . --level error`
    - 테스트: `unity command test run --project-path . --mode editor`

## 패키지 소스

- `Library/PackageCache/`에 URP·InputSystem 등 실제 소스가 있으나 `.gitignore`라 Glob/Grep에 안 잡힌다. 참조 시: `rg --no-ignore -t cs "<패턴>" Library/PackageCache/<패키지>@*/`
