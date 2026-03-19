#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.Build.Reporting;
using System.IO;
using System.Linq;

/// <summary>
/// Unity Build Tool - Editor Only
/// Supports 3 build modes: APK Release, AAB Release, APK Development
/// </summary>
public class BuildTool : EditorWindow
{
    // ─── Keystore passwords ───────────────────────────────────────────
    private string keystorePass = "123456";
    private string keyaliasPass = "123456";

    // ─── APK Release settings ─────────────────────────────────────────
    private bool apk_debugEnabled = true;   // SRDebugger
    private bool apk_isMarketing  = false;  // ManagerAds.isMaketing

    // ─── AAB Release settings ─────────────────────────────────────────
    private string currentVersion     = "";
    private int    currentVersionCode = 1;
    private bool   abb_bumpVersion    = true;

    // ─── APK Development settings ─────────────────────────────────────
    private bool dev_isMarketing = false;

    // ─── Path Settings ────────────────────────────────────────────────
    private bool   showPathSettings  = false;
    private string srDebuggerPath    = "Assets/StompyRobot/SRDebugger/usr/Resources/SRDebugger/Settings.asset";
    private string loadingSceneName  = "LoadingScene";

    // Path verification state
    private enum VerifyState { None, OK, Fail }
    private VerifyState srVerifyState    = VerifyState.None;
    private VerifyState sceneVerifyState = VerifyState.None;
    private string      sceneVerifyPath  = "";

    // ─── UI state ─────────────────────────────────────────────────────
    private int selectedTab = 0;
    private readonly string[] tabNames = { "APK Release", "AAB Release", "APK Dev (Profile)" };
    private Vector2 scrollPos;

    // ─── Style cache ──────────────────────────────────────────────────
    private GUIStyle headerStyle;
    private GUIStyle sectionStyle;
    private GUIStyle warningStyle;
    private GUIStyle okStyle;
    private GUIStyle failStyle;
    private bool stylesInitialized = false;

    // ─── EditorPrefs keys ─────────────────────────────────────────────
    private const string PREF_SR_PATH    = "BuildTool_SRDebuggerPath";
    private const string PREF_SCENE_NAME = "BuildTool_LoadingSceneName";

    [MenuItem("Tools/Build Tool")]
    public static void ShowWindow()
    {
        var window = GetWindow<BuildTool>("Build Tool");
        window.minSize = new Vector2(440, 600);
        window.LoadPrefs();
        window.LoadCurrentPlayerSettings();
    }

    private void LoadPrefs()
    {
        srDebuggerPath   = EditorPrefs.GetString(PREF_SR_PATH,    srDebuggerPath);
        loadingSceneName = EditorPrefs.GetString(PREF_SCENE_NAME, loadingSceneName);
    }

    private void SavePrefs()
    {
        EditorPrefs.SetString(PREF_SR_PATH,    srDebuggerPath);
        EditorPrefs.SetString(PREF_SCENE_NAME, loadingSceneName);
    }

    private void LoadCurrentPlayerSettings()
    {
        currentVersion     = PlayerSettings.bundleVersion;
        currentVersionCode = PlayerSettings.Android.bundleVersionCode;
    }

    private void InitStyles()
    {
        if (stylesInitialized) return;

        headerStyle = new GUIStyle(EditorStyles.boldLabel)
        {
            fontSize  = 14,
            alignment = TextAnchor.MiddleCenter
        };
        headerStyle.normal.textColor = new Color(0.2f, 0.6f, 1f);

        sectionStyle = new GUIStyle(EditorStyles.helpBox)
        {
            padding = new RectOffset(10, 10, 8, 8)
        };

        warningStyle = new GUIStyle(EditorStyles.label);
        warningStyle.normal.textColor = new Color(1f, 0.6f, 0f);

        okStyle = new GUIStyle(EditorStyles.label);
        okStyle.normal.textColor = new Color(0.2f, 0.85f, 0.2f);

        failStyle = new GUIStyle(EditorStyles.label);
        failStyle.normal.textColor = new Color(1f, 0.2f, 0.2f);

        stylesInitialized = true;
    }

    private void OnGUI()
    {
        InitStyles();
        scrollPos = EditorGUILayout.BeginScrollView(scrollPos);

        // ── Header ────────────────────────────────────────────────────
        EditorGUILayout.Space(8);
        EditorGUILayout.LabelField("⚙  Unity Build Tool", headerStyle, GUILayout.Height(28));
        EditorGUILayout.Space(4);
        DrawHorizontalLine();

        // ── Keystore ──────────────────────────────────────────────────
        EditorGUILayout.Space(6);
        EditorGUILayout.BeginVertical(sectionStyle);
        EditorGUILayout.LabelField("🔑 Keystore / Signing", EditorStyles.boldLabel);
        EditorGUILayout.Space(2);
        keystorePass = EditorGUILayout.PasswordField("Keystore Password", keystorePass);
        keyaliasPass = EditorGUILayout.PasswordField("Key Alias Password", keyaliasPass);
        EditorGUILayout.EndVertical();

        EditorGUILayout.Space(6);

        // ── Path Settings (collapsible) ───────────────────────────────
        DrawPathSettings();

        EditorGUILayout.Space(6);

        // ── Tabs ──────────────────────────────────────────────────────
        selectedTab = GUILayout.Toolbar(selectedTab, tabNames, GUILayout.Height(28));
        EditorGUILayout.Space(6);

        switch (selectedTab)
        {
            case 0: DrawAPKReleaseTab(); break;
            case 1: DrawAABReleaseTab(); break;
            case 2: DrawAPKDevTab();     break;
        }

        EditorGUILayout.EndScrollView();
    }

    // ══════════════════════════════════════════════════════════════════
    // PATH SETTINGS PANEL
    // ══════════════════════════════════════════════════════════════════
    private void DrawPathSettings()
    {
        EditorGUILayout.BeginVertical(sectionStyle);

        showPathSettings = EditorGUILayout.Foldout(
            showPathSettings, "🗂  Path & Asset Settings", true, EditorStyles.foldoutHeader);

        if (!showPathSettings)
        {
            EditorGUILayout.EndVertical();
            return;
        }

        EditorGUILayout.Space(4);

        // ── SRDebugger path ───────────────────────────────────────────
        EditorGUILayout.LabelField("SRDebugger Settings Asset", EditorStyles.boldLabel);

        EditorGUILayout.BeginHorizontal();
        EditorGUI.BeginChangeCheck();
        srDebuggerPath = EditorGUILayout.TextField(srDebuggerPath);
        if (EditorGUI.EndChangeCheck())
        {
            srVerifyState = VerifyState.None;
            SavePrefs();
        }
        if (GUILayout.Button("Browse", GUILayout.Width(60)))
        {
            string picked = EditorUtility.OpenFilePanel("Select SRDebuggerSettings.asset", "Assets", "asset");
            if (!string.IsNullOrEmpty(picked))
            {
                if (picked.StartsWith(Application.dataPath))
                    picked = "Assets" + picked.Substring(Application.dataPath.Length);
                srDebuggerPath = picked;
                srVerifyState  = VerifyState.None;
                SavePrefs();
            }
        }
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("✔ Verify SRDebugger Path", GUILayout.Height(22)))
            VerifySRDebugger();
        switch (srVerifyState)
        {
            case VerifyState.OK:   EditorGUILayout.LabelField("✅ Found!", okStyle);           break;
            case VerifyState.Fail: EditorGUILayout.LabelField("❌ Not found", failStyle);       break;
        }
        EditorGUILayout.EndHorizontal();

        // ── SRDebugger field name hint ────────────────────────────────
        EditorGUILayout.HelpBox(
            "SRDebugger field names used:\n" +
            "• LoadingMode        (0=Disabled, 1=Automatic)\n" +
            "• DefaultTriggerMode (0=Off, 1=Standard)\n" +
            "• TriggerMode / EnableTrigger (older versions)\n\n" +
            "If settings don't apply correctly, open the .asset in Debug Inspector\n" +
            "to check exact serialized field names and update ConfigureSRDebugger().",
            MessageType.None);

        EditorGUILayout.Space(6);

        // ── LoadingScene name ─────────────────────────────────────────
        EditorGUILayout.LabelField("Loading Scene Name (contains ManagerAds)", EditorStyles.boldLabel);

        EditorGUI.BeginChangeCheck();
        loadingSceneName = EditorGUILayout.TextField(loadingSceneName);
        if (EditorGUI.EndChangeCheck())
        {
            sceneVerifyState = VerifyState.None;
            SavePrefs();
        }

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("✔ Verify Scene", GUILayout.Height(22)))
            VerifyLoadingScene();
        switch (sceneVerifyState)
        {
            case VerifyState.OK:
                EditorGUILayout.LabelField($"✅ {sceneVerifyPath}", okStyle);
                break;
            case VerifyState.Fail:
                EditorGUILayout.LabelField("❌ Scene not found", failStyle);
                break;
        }
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.HelpBox(
            "ManagerAds field name used: isMaketing\n" +
            "If not found, the tool tries C# Reflection as fallback.\n" +
            "Make sure ManagerAds component is attached to a GameObject in this scene.",
            MessageType.None);

        EditorGUILayout.Space(4);
        EditorGUILayout.EndVertical();
    }

    private void VerifySRDebugger()
    {
        var asset = AssetDatabase.LoadAssetAtPath<ScriptableObject>(srDebuggerPath);
        if (asset != null) { srVerifyState = VerifyState.OK; return; }

        string[] guids = AssetDatabase.FindAssets("t:SRDebuggerSettings");
        if (guids.Length == 0) guids = AssetDatabase.FindAssets("SRDebuggerSettings");

        if (guids.Length > 0)
        {
            srDebuggerPath = AssetDatabase.GUIDToAssetPath(guids[0]);
            SavePrefs();
            srVerifyState = VerifyState.OK;
            return;
        }

        srVerifyState = VerifyState.Fail;
    }

    private void VerifyLoadingScene()
    {
        foreach (var s in EditorBuildSettings.scenes)
        {
            if (Path.GetFileNameWithoutExtension(s.path) == loadingSceneName)
            {
                sceneVerifyPath  = s.path;
                sceneVerifyState = VerifyState.OK;
                return;
            }
        }

        string[] guids = AssetDatabase.FindAssets($"{loadingSceneName} t:Scene");
        foreach (var g in guids)
        {
            string p = AssetDatabase.GUIDToAssetPath(g);
            if (Path.GetFileNameWithoutExtension(p) == loadingSceneName)
            {
                sceneVerifyPath  = p;
                sceneVerifyState = VerifyState.OK;
                return;
            }
        }

        sceneVerifyState = VerifyState.Fail;
        sceneVerifyPath  = "";
    }

    // ══════════════════════════════════════════════════════════════════
    // FILENAME PREVIEW (inline, used inside each tab)
    // ══════════════════════════════════════════════════════════════════

    /// <summary>Small one-line filename preview rendered inside each tab.</summary>
    private void DrawFilenamePreviewInline(bool isDev, string ext)
    {
        EditorGUILayout.LabelField(
            $"📄 Output: {BuildFileName(isDev)}.{ext}",
            EditorStyles.miniLabel);
    }

    /// <summary>
    /// GameName_Version_DDMM  or  GameName_Version_DDMM_Developer
    /// Example: WakeUp_1.0.0_0503   WakeUp_1.0.0_0503_Developer
    /// </summary>
    private string BuildFileName(bool isDev)
    {
        string gameName = Application.productName;
        // Strip chars invalid in filenames
        gameName = string.Concat(gameName.Split(Path.GetInvalidFileNameChars()));

        string ver  = PlayerSettings.bundleVersion;
        string date = System.DateTime.Now.ToString("ddMM");   // e.g. 0503

        string name = $"{gameName}_{ver}_{date}";
        if (isDev) name += "_Developer";
        return name;
    }

    // ══════════════════════════════════════════════════════════════════
    // TAB 0 – APK Release
    // ══════════════════════════════════════════════════════════════════
    private void DrawAPKReleaseTab()
    {
        EditorGUILayout.BeginVertical(sectionStyle);
        EditorGUILayout.LabelField("📦 APK Release Build", EditorStyles.boldLabel);
        EditorGUILayout.Space(4);

        apk_debugEnabled = EditorGUILayout.Toggle(
            new GUIContent("Enable SRDebugger",
                "ON  → Loading: Automatic, Trigger: Enabled\nOFF → Loading: Disabled, Trigger: Off"),
            apk_debugEnabled);

        EditorGUILayout.LabelField(
            apk_debugEnabled ? "  SRDebugger: Automatic / Enabled" : "  SRDebugger: Disabled / Off",
            warningStyle);

        EditorGUILayout.Space(6);

        apk_isMarketing = EditorGUILayout.Toggle(
            new GUIContent("isMarketing (ManagerAds)"),
            apk_isMarketing);

        EditorGUILayout.Space(8);
        DrawHorizontalLine();
        EditorGUILayout.Space(4);

        // Filename preview
        DrawFilenamePreviewInline(false, "apk");

        EditorGUILayout.Space(6);

        GUI.backgroundColor = new Color(0.3f, 0.8f, 0.3f);
        if (GUILayout.Button("▶  Build APK Release", GUILayout.Height(36)))
            BuildAPKRelease();
        GUI.backgroundColor = Color.white;

        EditorGUILayout.EndVertical();
    }

    // ══════════════════════════════════════════════════════════════════
    // TAB 1 – AAB Release
    // ══════════════════════════════════════════════════════════════════
    private void DrawAABReleaseTab()
    {
        EditorGUILayout.BeginVertical(sectionStyle);
        EditorGUILayout.LabelField("🏪 AAB Release Build (Google Play)", EditorStyles.boldLabel);
        EditorGUILayout.Space(4);

        EditorGUILayout.HelpBox("Debug: OFF (always)\nisMaketing: false (always)", MessageType.Info);
        EditorGUILayout.Space(6);

        EditorGUILayout.LabelField("Current Version Info", EditorStyles.boldLabel);
        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.LabelField($"Version:       {currentVersion}");
        EditorGUILayout.LabelField($"Version Code:  {currentVersionCode}");
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space(4);

        abb_bumpVersion = EditorGUILayout.Toggle("Bump Version Before Build?", abb_bumpVersion);

        if (abb_bumpVersion)
        {
            string nextVer  = BumpPatchVersion(currentVersion);
            int    nextCode = currentVersionCode + 1;
            EditorGUILayout.LabelField($"  → New Version: {nextVer}   New Code: {nextCode}", warningStyle);
        }

        EditorGUILayout.Space(4);
        if (GUILayout.Button("↻ Refresh Version Info", GUILayout.Height(24)))
            LoadCurrentPlayerSettings();

        DrawHorizontalLine();
        EditorGUILayout.Space(4);

        // Filename preview – shows version AFTER bump if enabled
        string previewVer = abb_bumpVersion ? BumpPatchVersion(currentVersion) : currentVersion;
        string previewName = $"{string.Concat(Application.productName.Split(Path.GetInvalidFileNameChars()))}_{previewVer}_{System.DateTime.Now:ddMM}";
        EditorGUILayout.LabelField($"📄 Output: {previewName}.aab", EditorStyles.miniLabel);

        EditorGUILayout.Space(6);

        GUI.backgroundColor = new Color(0.2f, 0.6f, 1f);
        if (GUILayout.Button("▶  Build AAB Release", GUILayout.Height(36)))
            BuildAABRelease();
        GUI.backgroundColor = Color.white;

        EditorGUILayout.EndVertical();
    }

    // ══════════════════════════════════════════════════════════════════
    // TAB 2 – APK Development / Profile
    // ══════════════════════════════════════════════════════════════════
    private void DrawAPKDevTab()
    {
        EditorGUILayout.BeginVertical(sectionStyle);
        EditorGUILayout.LabelField("🔬 APK Development Build (Profile)", EditorStyles.boldLabel);
        EditorGUILayout.Space(4);

        EditorGUILayout.HelpBox(
            "Development Build: ON\nAutoconnect Profiler: ON\nScript Debugging: ON\nSRDebugger: OFF",
            MessageType.Info);

        EditorGUILayout.Space(6);

        dev_isMarketing = EditorGUILayout.Toggle(
            new GUIContent("isMarketing (ManagerAds)"),
            dev_isMarketing);

        EditorGUILayout.Space(10);
        DrawHorizontalLine();
        EditorGUILayout.Space(4);

        // Filename preview
        DrawFilenamePreviewInline(true, "apk");

        EditorGUILayout.Space(6);

        GUI.backgroundColor = new Color(1f, 0.75f, 0.2f);
        if (GUILayout.Button("▶  Build APK Dev (Profile)", GUILayout.Height(36)))
            BuildAPKDev();
        GUI.backgroundColor = Color.white;

        EditorGUILayout.EndVertical();
    }

    // ══════════════════════════════════════════════════════════════════
    // BUILD IMPLEMENTATIONS
    // ══════════════════════════════════════════════════════════════════

    private void BuildAPKRelease()
    {
        try
        {
            // srNeeded=true because APK Release can have SRDebugger ON
            if (!CheckPathsBeforeBuild(srNeeded: apk_debugEnabled)) return;

            ApplyKeystorePasswords();
            ConfigureSRDebugger(apk_debugEnabled);
            SetManagerAdsIsMarketing(apk_isMarketing);

            EditorUserBuildSettings.development    = false;
            EditorUserBuildSettings.connectProfiler = false;
            EditorUserBuildSettings.allowDebugging  = false;
            EditorUserBuildSettings.buildAppBundle  = false;

            string path = PickSavePath(BuildFileName(false), "apk");
            if (string.IsNullOrEmpty(path)) { ShowInfo("Build cancelled."); return; }

            var report = BuildPipeline.BuildPlayer(GetEnabledScenes(), path,
                BuildTarget.Android, BuildOptions.None);
            HandleBuildReport(report, path);
        }
        catch (System.Exception ex)
        {
            ShowError($"APK Release build failed:\n{ex.Message}");
        }
    }

    private void BuildAABRelease()
    {
        try
        {
            // AAB: SRDebugger always OFF so srNeeded=false; scene still needed for ManagerAds
            if (!CheckPathsBeforeBuild(srNeeded: false)) return;

            ApplyKeystorePasswords();

            if (abb_bumpVersion)
            {
                string next = BumpPatchVersion(PlayerSettings.bundleVersion);
                PlayerSettings.bundleVersion             = next;
                PlayerSettings.Android.bundleVersionCode = PlayerSettings.Android.bundleVersionCode + 1;
                LoadCurrentPlayerSettings();
                abb_bumpVersion = false;
                Debug.Log($"[BuildTool] Version bumped → {next} / code {currentVersionCode}");
            }

            ConfigureSRDebugger(false);
            SetManagerAdsIsMarketing(false);

            EditorUserBuildSettings.development    = false;
            EditorUserBuildSettings.connectProfiler = false;
            EditorUserBuildSettings.allowDebugging  = false;
            EditorUserBuildSettings.buildAppBundle  = true;

            // Filename uses updated version (after bump)
            string path = PickSavePath(BuildFileName(false), "aab");
            if (string.IsNullOrEmpty(path))
            {
                EditorUserBuildSettings.buildAppBundle = false;
                ShowInfo("Build cancelled.");
                return;
            }

            var report = BuildPipeline.BuildPlayer(GetEnabledScenes(), path,
                BuildTarget.Android, BuildOptions.None);

            EditorUserBuildSettings.buildAppBundle = false;
            HandleBuildReport(report, path);
        }
        catch (System.Exception ex)
        {
            EditorUserBuildSettings.buildAppBundle = false;
            ShowError($"AAB Release build failed:\n{ex.Message}");
        }
    }

    private void BuildAPKDev()
    {
        try
        {
            // Dev: SRDebugger always OFF; scene still needed for ManagerAds
            if (!CheckPathsBeforeBuild(srNeeded: false)) return;

            ApplyKeystorePasswords();
            ConfigureSRDebugger(false);
            SetManagerAdsIsMarketing(dev_isMarketing);

            EditorUserBuildSettings.development    = true;
            EditorUserBuildSettings.connectProfiler = true;
            EditorUserBuildSettings.allowDebugging  = true;
            EditorUserBuildSettings.buildAppBundle  = false;

            string path = PickSavePath(BuildFileName(true), "apk");
            if (string.IsNullOrEmpty(path)) { ShowInfo("Build cancelled."); return; }

            var report = BuildPipeline.BuildPlayer(GetEnabledScenes(), path,
                BuildTarget.Android,
                BuildOptions.Development | BuildOptions.ConnectWithProfiler | BuildOptions.AllowDebugging);

            EditorUserBuildSettings.development    = false;
            EditorUserBuildSettings.connectProfiler = false;
            EditorUserBuildSettings.allowDebugging  = false;

            HandleBuildReport(report, path);
        }
        catch (System.Exception ex)
        {
            ShowError($"APK Dev build failed:\n{ex.Message}");
        }
    }

    // ══════════════════════════════════════════════════════════════════
    // HELPERS
    // ══════════════════════════════════════════════════════════════════

    // ══════════════════════════════════════════════════════════════════
    // PATH VALIDATION BEFORE BUILD
    // ══════════════════════════════════════════════════════════════════

    /// <summary>
    /// Check SR Debugger path and LoadingScene path before build.
    /// If either is invalid, show a dialog listing what's wrong
    /// and ask the user if they want to continue anyway.
    /// Returns true = proceed, false = cancel.
    /// srNeeded: pass false when SRDebugger config is skipped (AAB / Dev builds).
    /// </summary>
    private bool CheckPathsBeforeBuild(bool srNeeded)
    {
        // --- silent re-verify so we have up-to-date states ---
        VerifySRDebugger();
        VerifyLoadingScene();

        var problems = new System.Text.StringBuilder();

        if (srNeeded && srVerifyState == VerifyState.Fail)
            problems.AppendLine("• SRDebugger Settings asset not found at:\n  " + srDebuggerPath);

        if (sceneVerifyState == VerifyState.Fail)
            problems.AppendLine("• LoadingScene not found: \"" + loadingSceneName + "\"\n  (ManagerAds.isMaketing will NOT be set)");

        if (problems.Length == 0) return true; // everything OK

        string msg = "⚠️  Some paths are invalid:\n\n"
                     + problems
                     + "\nDo you want to continue building anyway?\n"
                     + "(Invalid sections will be skipped, the rest will build normally)";

        return EditorUtility.DisplayDialog("Build Tool – Path Warning", msg, "Continue Build", "Cancel");
    }

    private void ApplyKeystorePasswords()
    {
        if (!string.IsNullOrEmpty(PlayerSettings.Android.keystoreName))
        {
            PlayerSettings.Android.keystorePass = keystorePass;
            PlayerSettings.Android.keyaliasPass = keyaliasPass;
            Debug.Log("[BuildTool] Keystore passwords applied.");
        }
        else
        {
            Debug.LogWarning("[BuildTool] No keystore configured – skipping password.");
        }
    }

    /// <summary>
    /// Configure SRDebugger settings via SerializedObject.
    ///
    /// COMMON FIELD NAMES (verify against your SRDebugger version):
    ///
    ///   SRDebugger v2.x:
    ///     LoadingMode         enum { Disabled=0, Automatic=1 }
    ///     DefaultTriggerMode  enum { Off=0, Standard=1 }
    ///
    ///   SRDebugger v1.x / older:
    ///     TriggerMode   enum { Standard=0, Off=1 }   ← note reversed order!
    ///     EnableTrigger bool
    ///
    /// To check your version: open SRDebuggerSettings.asset in Unity Inspector
    /// with the Debug mode (lock icon → Debug) to see raw serialized field names.
    /// </summary>
    private void ConfigureSRDebugger(bool enable)
    {
        var settings = AssetDatabase.LoadAssetAtPath<ScriptableObject>(srDebuggerPath);
        if (settings == null)
        {
            // Auto-search fallback
            string[] guids = AssetDatabase.FindAssets("t:SRDebuggerSettings");
            if (guids.Length == 0) guids = AssetDatabase.FindAssets("SRDebuggerSettings");
            if (guids.Length > 0)
            {
                srDebuggerPath = AssetDatabase.GUIDToAssetPath(guids[0]);
                SavePrefs();
                settings = AssetDatabase.LoadAssetAtPath<ScriptableObject>(srDebuggerPath);
            }
        }

        if (settings == null)
        {
            Debug.LogWarning("[BuildTool] SRDebuggerSettings not found – skipping SRDebugger config.");
            return;
        }

        var so = new SerializedObject(settings);

        // v2.x fields
        TrySetEnum(so, "LoadingMode",        enable ? 1 : 0);
        TrySetEnum(so, "DefaultTriggerMode", enable ? 1 : 0);

        // v1.x / older fields (no-op if property doesn't exist)
        TrySetEnum(so, "TriggerMode",   enable ? 0 : 1);
        TrySetBool(so, "EnableTrigger", enable);

        so.ApplyModifiedPropertiesWithoutUndo();
        AssetDatabase.SaveAssets();

        Debug.Log($"[BuildTool] SRDebugger → {(enable ? "Automatic / Enabled" : "Disabled / Off")}");
    }

    private void TrySetEnum(SerializedObject so, string propName, int value)
    {
        var prop = so.FindProperty(propName);
        if (prop != null) prop.enumValueIndex = value;
    }

    private void TrySetBool(SerializedObject so, string propName, bool value)
    {
        var prop = so.FindProperty(propName);
        if (prop != null) prop.boolValue = value;
    }

    private void SetManagerAdsIsMarketing(bool value)
    {
        // Resolve scene path from build settings first
        string scenePath = null;
        foreach (var s in EditorBuildSettings.scenes)
        {
            if (Path.GetFileNameWithoutExtension(s.path) == loadingSceneName)
            {
                scenePath = s.path;
                break;
            }
        }
        // Fallback: search entire project
        if (scenePath == null)
        {
            string[] guids = AssetDatabase.FindAssets($"{loadingSceneName} t:Scene");
            foreach (var g in guids)
            {
                string p = AssetDatabase.GUIDToAssetPath(g);
                if (Path.GetFileNameWithoutExtension(p) == loadingSceneName)
                {
                    scenePath = p;
                    break;
                }
            }
        }

        if (scenePath == null)
        {
            Debug.LogWarning($"[BuildTool] Scene '{loadingSceneName}' not found – skipping ManagerAds config.");
            return;
        }

        var loadedScene = UnityEditor.SceneManagement.EditorSceneManager.OpenScene(
            scenePath, UnityEditor.SceneManagement.OpenSceneMode.Additive);

        ManagerAds managerAds = null;
        foreach (var go in loadedScene.GetRootGameObjects())
        {
            managerAds = go.GetComponentInChildren<ManagerAds>(true);
            if (managerAds != null) break;
        }

        if (managerAds != null)
        {
            var so   = new SerializedObject(managerAds);
            var prop = so.FindProperty("isMaketing");
            if (prop != null)
            {
                prop.boolValue = value;
                so.ApplyModifiedProperties();
                Debug.Log($"[BuildTool] ManagerAds.isMaketing = {value}");
            }
            else
            {
                // Reflection fallback (works for private fields too)
                var field = typeof(ManagerAds).GetField("isMaketing",
                    System.Reflection.BindingFlags.Public   |
                    System.Reflection.BindingFlags.NonPublic |
                    System.Reflection.BindingFlags.Instance);
                if (field != null)
                {
                    field.SetValue(managerAds, value);
                    EditorUtility.SetDirty(managerAds);
                    Debug.Log($"[BuildTool] ManagerAds.isMaketing (reflection) = {value}");
                }
                else
                {
                    Debug.LogWarning("[BuildTool] Field 'isMaketing' not found on ManagerAds.");
                }
            }
        }
        else
        {
            Debug.LogWarning($"[BuildTool] ManagerAds component not found in scene '{loadingSceneName}'.");
        }

        UnityEditor.SceneManagement.EditorSceneManager.SaveScene(loadedScene);
        UnityEditor.SceneManagement.EditorSceneManager.CloseScene(loadedScene, true);
    }

    private string[] GetEnabledScenes()
    {
        return EditorBuildSettings.scenes
            .Where(s => s.enabled)
            .Select(s => s.path)
            .ToArray();
    }

    private string PickSavePath(string defaultName, string extension)
    {
        string dir = EditorPrefs.GetString("BuildTool_LastDir",
            Path.Combine(Application.dataPath, "../Builds"));
        string path = EditorUtility.SaveFilePanel(
            $"Save {extension.ToUpper()} as", dir, defaultName, extension);
        if (!string.IsNullOrEmpty(path))
            EditorPrefs.SetString("BuildTool_LastDir", Path.GetDirectoryName(path));
        return path;
    }

    private void HandleBuildReport(BuildReport report, string path)
    {
        if (report.summary.result == BuildResult.Succeeded)
        {
            ShowInfo($"✅ Build Succeeded!\n\nOutput:\n{path}");
            Debug.Log($"[BuildTool] Build succeeded → {path}");
        }
        else
        {
            string errors = string.Join("\n",
                report.steps
                    .SelectMany(s => s.messages)
                    .Where(m => m.type == LogType.Error || m.type == LogType.Exception)
                    .Select(m => m.content)
                    .Take(10));
            ShowError($"❌ Build Failed!\n\nErrors:\n{errors}");
            Debug.LogError($"[BuildTool] Build failed. Result: {report.summary.result}");
        }
    }

    private static string BumpPatchVersion(string version)
    {
        if (string.IsNullOrEmpty(version)) return "1.0.1";
        var parts = version.Split('.');
        if (int.TryParse(parts[parts.Length - 1], out int patch))
            parts[parts.Length - 1] = (patch + 1).ToString();
        return string.Join(".", parts);
    }

    private static void ShowError(string message)
    {
        Debug.LogError("[BuildTool] " + message);
        EditorUtility.DisplayDialog("Build Tool – Error", message, "OK");
    }

    private static void ShowInfo(string message)
    {
        EditorUtility.DisplayDialog("Build Tool", message, "OK");
    }

    private static void DrawHorizontalLine()
    {
        var rect = EditorGUILayout.GetControlRect(false, 1);
        EditorGUI.DrawRect(rect, new Color(0.5f, 0.5f, 0.5f, 0.4f));
    }
}
#endif