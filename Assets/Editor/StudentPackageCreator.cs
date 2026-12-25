using System;
using System.IO;
using Unity.Pipeline.Commands;
using Unity.Scripting.LifecycleManagement;
using UnityEditor;
using UnityEditor.AssetPackage;
using UnityEngine;

namespace ReactiveStudy.Tools.Editor
{
    /// <summary>
    /// 학생 패키지 내보내기 도구. 커밋된 학생 배포용 씬·스크립트(<c>Assets/StudentPackage/</c>)를 .unitypackage 로 익스포트한다.
    /// 배포 단위는 세 패키지: 1) 1부 통합 기초(스켈레톤·공통 폰트 포함) 2) 2부 클리커(스켈레톤)
    /// 3) 타이밍 바(UI·와이어링 제공 스켈레톤 — 자력 완성 capstone 의 대안). 모든 배포본은 주석을 제거해 배포한다.
    /// 메뉴: Tools > Reactive Study > Student Package > ...
    /// CLI: unity command student_package export --project-path . --output 폴더 [--package all|1|2|3]
    ///
    /// 절차·운영 규칙은 <c>Docs/강사용/00. 학생 배포 가이드.md</c> 참조.
    /// </summary>
    [NoAutoStaticsCleanup] // 패키지 구성표는 바뀌지 않는 상수라 유지한다.
    public static class StudentPackageCreator
    {
        private const string ScenesFolder = "Assets/StudentPackage/Scenes";
        private const string ScriptsFolder = "Assets/StudentPackage/Scripts";

        private const string BasicsScenePath = ScenesFolder + "/ReactiveBasics.unity";
        private const string ClickerScenePath = ScenesFolder + "/ReactiveClicker.unity";
        private const string TimingBarScenePath = ScenesFolder + "/ReactiveTimingBar.unity";

        // 배포 패키지 3종. 모든 배포본의 My* 스크립트는 R3 본문을 비운 스켈레톤이며 주석을 제거해 배포한다.
        // 1) 1부 통합 기초: 폰트·TMP 설정(공통) + 통합 5섹션 씬 + 기초 My* 5종(스켈레톤). 학생이 가장 먼저 임포트한다.
        // 2) 2부 클리커: 클리커 씬(스켈레톤) + 클리커 My* 2종. 폰트는 1)에서 이미 들어왔다고 가정.
        // 3) 타이밍 바: UI·필드 와이어링까지 된 씬 + MyTimingBar* 2종(스켈레톤). 자력 완성 capstone 의 스캐폴드 대안.
        //    빈 메서드만 채우는 게 아니라, UI·와이어링만 제공하고 R3 스트림 구조 자체를 학생이 설계한다. 폰트는 1)에서 들어왔다고 가정.
        private static readonly (string Title, string FileName, string[] AssetPaths)[] Packages =
        {
            (
                "1. R3 기초 통합 (스켈레톤 · 공통 폰트 포함)",
                "R3Lecture-Student-1-Basics",
                new[]
                {
                    "Assets/Fonts",
                    "Assets/TextMesh Pro",
                    BasicsScenePath,
                    $"{ScriptsFolder}/MyCreateStreamsDemo.cs",
                    $"{ScriptsFolder}/MyOperatorsDemo.cs",
                    $"{ScriptsFolder}/MyLifetimeDemo.cs",
                    $"{ScriptsFolder}/MyBindingDemo.cs",
                    $"{ScriptsFolder}/MyAsyncDemo.cs",
                }
            ),
            (
                "2. 리액티브 클리커 (스켈레톤)",
                "R3Lecture-Student-2-Clicker",
                new[]
                {
                    ClickerScenePath,
                    $"{ScriptsFolder}/MyClickerModel.cs",
                    $"{ScriptsFolder}/MyClickerPresenter.cs",
                }
            ),
            (
                "3. 타이밍 바 (UI·와이어링 제공 스켈레톤)",
                "R3Lecture-Student-3-TimingBar",
                new[]
                {
                    TimingBarScenePath,
                    $"{ScriptsFolder}/MyTimingBarModel.cs",
                    $"{ScriptsFolder}/MyTimingBarPresenter.cs",
                }
            ),
        };

        // ─────────────────────────────────────────── 익스포트 메뉴 ───────────────────────────────────────────

        [MenuItem("Tools/Reactive Study/Student Package/Export All Student Packages", priority = 2100)]
        public static void ExportAllMenu()
        {
            string dir = EditorUtility.SaveFolderPanel("학생 패키지 저장 폴더 선택", "", "");
            if (string.IsNullOrEmpty(dir))
                return;
            ExportAllTo(dir);
            EditorUtility.DisplayDialog("완료", $"패키지 {Packages.Length}종을 익스포트했습니다:\n{dir}", "확인");
        }

        private static void ExportAllTo(string outputDir)
        {
            Directory.CreateDirectory(outputDir);
            foreach ((string title, string fileName, string[] assetPaths) in Packages)
            {
                string path = Path.Combine(outputDir, fileName + ".unitypackage");
                ExportPackage(title, assetPaths, path);
            }
        }

        [MenuItem("Tools/Reactive Study/Student Package/Export 1. Basics", priority = 2200)]
        public static void Export1() => ExportSingleViaPanel(0);

        [MenuItem("Tools/Reactive Study/Student Package/Export 2. Clicker", priority = 2201)]
        public static void Export2() => ExportSingleViaPanel(1);

        [MenuItem("Tools/Reactive Study/Student Package/Export 3. TimingBar", priority = 2202)]
        public static void Export3() => ExportSingleViaPanel(2);

        private static void ExportSingleViaPanel(int index)
        {
            (string title, string fileName, string[] assetPaths) = Packages[index];
            string path = EditorUtility.SaveFilePanel("패키지 저장", "", fileName + ".unitypackage", "unitypackage");
            if (string.IsNullOrEmpty(path))
                return;
            ExportPackage(title, assetPaths, path);
            EditorUtility.DisplayDialog("완료", $"'{title}' 패키지를 익스포트했습니다:\n{path}", "확인");
        }

        /// <summary>대화상자 없이 내보내는 CLI 명령.</summary>
        [CliCommand("student_package", "export", "학생용 .unitypackage를 지정한 폴더에 내보낸다.")]
        public static string ExportCommand(
            [CliArg("output", "저장 폴더 (절대 경로 또는 프로젝트 기준 상대 경로)", Required = true)] string output,
            [CliArg("package", "all | 1 | 2 | 3")] string package = "all"
        )
        {
            string directory = Path.GetFullPath(output);

            if (package == "all")
            {
                ExportAllTo(directory);
                return $"패키지 {Packages.Length}종 익스포트 완료: {directory}";
            }

            int index = Array.IndexOf(new[] { "1", "2", "3" }, package);
            if (index < 0)
                throw new ArgumentException($"알 수 없는 package: {package} (가능: all, 1, 2, 3)");

            Directory.CreateDirectory(directory);
            (string title, string fileName, string[] assetPaths) = Packages[index];
            string path = Path.Combine(directory, fileName + ".unitypackage");
            ExportPackage(title, assetPaths, path);
            return $"'{title}' 익스포트 완료: {path}";
        }

        private static void ExportPackage(string title, string[] assetPaths, string path)
        {
            foreach (string assetPath in assetPaths)
            {
                string guid = AssetDatabase.AssetPathToGUID(assetPath, AssetPathToGUIDOptions.OnlyExistingAssets);
                if (string.IsNullOrEmpty(guid))
                {
                    throw new Exception(
                        $"'{title}' 패키지에 넣을 에셋이 없습니다: {assetPath} - "
                            + "파일이 이동·개명되지 않았는지 확인하세요."
                    );
                }
            }

            Package.Export(new ExportPackageParameters(assetPaths, path, flags: ExportPackageOptions.Recurse));
            Debug.Log($"[StudentPackageCreator] '{title}' 패키지 익스포트 완료: {path}");
        }
    }
}
