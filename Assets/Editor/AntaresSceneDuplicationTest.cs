using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using TMPro;
using TMPro;

public static class AntaresSceneDuplicationTest
{
    private const string SourceScenePath = "Assets/_Scenes/TiroParabolico/SolveAngle.unity";
    private const string DestinationScenePath = "Assets/_Scenes/TiroParabolico/AntaresSceneDuplicationTest.unity";
    private const string VelocityYScenePath = "Assets/_Scenes/TiroParabolico/SolveVelocityY.unity";
    private const string TotalVelocityScenePath = "Assets/_Scenes/TiroParabolico/SolveTotalVelocity.unity";

    [MenuItem("Tools/Antares/Test Scene Duplication")]
    private static void DuplicateSolveAngleForTest()
    {
        if (!AssetDatabase.LoadAssetAtPath<SceneAsset>(SourceScenePath))
        {
            Debug.LogError($"[AntaresSceneDuplicationTest] Source scene not found or invalid: {SourceScenePath}");
            return;
        }

        if (SceneAssetExists(DestinationScenePath))
        {
            Debug.LogError($"[AntaresSceneDuplicationTest] Destination already exists: {DestinationScenePath}");
            return;
        }

        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
        {
            Debug.Log("[AntaresSceneDuplicationTest] Operation cancelled because the current scene was not saved.");
            return;
        }

        if (!AssetDatabase.CopyAsset(SourceScenePath, DestinationScenePath))
        {
            Debug.LogError($"[AntaresSceneDuplicationTest] Could not copy {SourceScenePath} to {DestinationScenePath}.");
            return;
        }

        AssetDatabase.Refresh();
        UnityEngine.SceneManagement.Scene duplicatedScene = EditorSceneManager.OpenScene(DestinationScenePath, OpenSceneMode.Single);
        if (!duplicatedScene.IsValid())
        {
            Debug.LogError($"[AntaresSceneDuplicationTest] Copied scene could not be opened: {DestinationScenePath}");
            return;
        }

        if (!EditorSceneManager.SaveScene(duplicatedScene))
        {
            Debug.LogError($"[AntaresSceneDuplicationTest] Copied scene could not be saved: {DestinationScenePath}");
            return;
        }

        Debug.Log($"[AntaresSceneDuplicationTest] Scene duplication completed successfully: {DestinationScenePath}");
    }

    [MenuItem("Tools/Antares/Create Velocity Scenes")]
    private static void CreateVelocityScenes()
    {
        if (!AssetDatabase.LoadAssetAtPath<SceneAsset>(SourceScenePath))
        {
            Debug.LogError($"[AntaresSceneDuplicationTest] Source scene not found or invalid: {SourceScenePath}");
            return;
        }

        if (SceneAssetExists(VelocityYScenePath) || SceneAssetExists(TotalVelocityScenePath))
        {
            Debug.LogError(
                $"[AntaresSceneDuplicationTest] Creation cancelled because a destination already exists. " +
                $"Destinations: {VelocityYScenePath}, {TotalVelocityScenePath}"
            );
            return;
        }

        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
        {
            Debug.Log("[AntaresSceneDuplicationTest] Creation cancelled because the current scene was not saved.");
            return;
        }

        bool confirmed = EditorUtility.DisplayDialog(
            "Create Velocity Scenes",
            "The following scenes will be created from SolveAngle:\n\n" +
            $"{VelocityYScenePath}\n{TotalVelocityScenePath}",
            "Create",
            "Cancel"
        );
        if (!confirmed)
        {
            Debug.Log("[AntaresSceneDuplicationTest] Velocity scene creation cancelled by the user.");
            return;
        }

        if (!AssetDatabase.CopyAsset(SourceScenePath, VelocityYScenePath))
        {
            Debug.LogError($"[AntaresSceneDuplicationTest] Failed to create {VelocityYScenePath}. No second copy was attempted.");
            return;
        }

        if (!AssetDatabase.CopyAsset(SourceScenePath, TotalVelocityScenePath))
        {
            Debug.LogError(
                $"[AntaresSceneDuplicationTest] Failed to create {TotalVelocityScenePath}. " +
                $"The first scene was created: {VelocityYScenePath}"
            );
            return;
        }

        AssetDatabase.Refresh();

        if (!OpenAndSaveScene(VelocityYScenePath))
        {
            return;
        }

        if (!OpenAndSaveScene(TotalVelocityScenePath))
        {
            return;
        }

        Debug.Log(
            $"[AntaresSceneDuplicationTest] Velocity scenes created and saved successfully:\n" +
            $"{VelocityYScenePath}\n{TotalVelocityScenePath}"
        );
    }

    [MenuItem("Tools/Antares/Configure Velocity Scenes")]
    private static void ConfigureVelocityScenes()
    {
        if (!ValidateVelocitySceneAsset(VelocityYScenePath) || !ValidateVelocitySceneAsset(TotalVelocityScenePath))
            return;
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
        {
            Debug.Log("[AntaresSceneDuplicationTest] Configuration cancelled because the current scene was not saved.");
            return;
        }
        if (!ValidateVelocityScene(VelocityYScenePath, CannonPhysicsMode.SolveVelocityY) ||
            !ValidateVelocityScene(TotalVelocityScenePath, CannonPhysicsMode.SolveTotalVelocity))
            return;
        bool confirmed = EditorUtility.DisplayDialog(
            "Configure Velocity Scenes",
            "The following FireCanonManager modes will be assigned:\n\n" +
            $"{VelocityYScenePath} -> {CannonPhysicsMode.SolveVelocityY}\n" +
            $"{TotalVelocityScenePath} -> {CannonPhysicsMode.SolveTotalVelocity}",
            "Configure",
            "Cancel"
        );
        if (!confirmed)
        {
            Debug.Log("[AntaresSceneDuplicationTest] Velocity scene configuration cancelled by the user.");
            return;
        }
        if (!ConfigureVelocityScene(VelocityYScenePath, CannonPhysicsMode.SolveVelocityY))
            return;
        if (!ConfigureVelocityScene(TotalVelocityScenePath, CannonPhysicsMode.SolveTotalVelocity))
            return;
        Debug.Log("[AntaresSceneDuplicationTest] Velocity scene modes configured and verified successfully.");
    }

    private static bool ValidateVelocitySceneAsset(string scenePath)
    {
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePath) != null)
            return true;
        Debug.LogError($"[AntaresSceneDuplicationTest] Scene asset is missing or invalid: {scenePath}");
        return false;
    }

    private static bool ValidateVelocityScene(string scenePath, CannonPhysicsMode expectedMode)
    {
        UnityEngine.SceneManagement.Scene scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
        if (!scene.IsValid())
        {
            Debug.LogError($"[AntaresSceneDuplicationTest] Could not open scene for validation: {scenePath}");
            return false;
        }
        FireCanonManager[] managers = Object.FindObjectsByType<FireCanonManager>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        if (managers.Length != 1)
        {
            Debug.LogError($"[AntaresSceneDuplicationTest] Expected exactly one FireCanonManager in {scenePath}, found {managers.Length}.");
            return false;
        }
        SerializedObject serializedManager = new SerializedObject(managers[0]);
        SerializedProperty modeProperty = serializedManager.FindProperty("physicsMode");
        if (modeProperty == null || !modeProperty.propertyType.Equals(SerializedPropertyType.Enum))
        {
            Debug.LogError($"[AntaresSceneDuplicationTest] Serialized physicsMode field is missing or invalid in {scenePath}.");
            return false;
        }
        if (!System.Enum.IsDefined(typeof(CannonPhysicsMode), expectedMode))
        {
            Debug.LogError($"[AntaresSceneDuplicationTest] Requested mode is not defined: {expectedMode}");
            return false;
        }
        if (modeProperty.enumValueIndex == (int)expectedMode)
            Debug.Log($"[AntaresSceneDuplicationTest] {scenePath} already uses {expectedMode}; no change is needed.");
        return true;
    }

    private static bool ConfigureVelocityScene(string scenePath, CannonPhysicsMode expectedMode)
    {
        UnityEngine.SceneManagement.Scene scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
        if (!scene.IsValid())
        {
            Debug.LogError($"[AntaresSceneDuplicationTest] Could not open scene for configuration: {scenePath}");
            return false;
        }
        FireCanonManager[] managers = Object.FindObjectsByType<FireCanonManager>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        if (managers.Length != 1)
        {
            Debug.LogError($"[AntaresSceneDuplicationTest] Configuration aborted; expected one FireCanonManager in {scenePath}, found {managers.Length}.");
            return false;
        }
        SerializedObject serializedManager = new SerializedObject(managers[0]);
        SerializedProperty modeProperty = serializedManager.FindProperty("physicsMode");
        if (modeProperty == null || modeProperty.propertyType != SerializedPropertyType.Enum)
        {
            Debug.LogError($"[AntaresSceneDuplicationTest] Cannot configure physicsMode in {scenePath}.");
            return false;
        }
        if (modeProperty.enumValueIndex != (int)expectedMode)
        {
            modeProperty.enumValueIndex = (int)expectedMode;
            serializedManager.ApplyModifiedPropertiesWithoutUndo();
            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene))
            {
                Debug.LogError($"[AntaresSceneDuplicationTest] Failed to save configured scene: {scenePath}");
                return false;
            }
        }
        UnityEngine.SceneManagement.Scene verifiedScene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
        FireCanonManager[] verifiedManagers = Object.FindObjectsByType<FireCanonManager>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        if (!verifiedScene.IsValid() || verifiedManagers.Length != 1)
        {
            Debug.LogError($"[AntaresSceneDuplicationTest] Could not verify configured scene: {scenePath}");
            return false;
        }
        SerializedObject verifiedObject = new SerializedObject(verifiedManagers[0]);
        SerializedProperty verifiedMode = verifiedObject.FindProperty("physicsMode");
        if (verifiedMode == null || verifiedMode.enumValueIndex != (int)expectedMode)
        {
            Debug.LogError($"[AntaresSceneDuplicationTest] Mode did not persist in {scenePath}.");
            return false;
        }
        Debug.Log($"[AntaresSceneDuplicationTest] Verified {scenePath} -> {expectedMode}");
        return true;
    }
    [MenuItem("Tools/Antares/Resume Velocity Flight")]
    private static void ResumeVelocityFlight()
    {
        if (!Application.isPlaying)
        {
            Debug.Log("[AntaresSceneDuplicationTest] Resume Velocity Flight is available only during Play Mode.");
            return;
        }
        CannonBall[] balls = Object.FindObjectsByType<CannonBall>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (CannonBall ball in balls)
        {
            if (ball != null && ball.ResumeAutomaticCannonBallView())
            {
                Debug.Log("[AntaresSceneDuplicationTest] Automatic velocity flight resumed.");
                return;
            }
        }
        Debug.Log("[AntaresSceneDuplicationTest] No automatic velocity pause is active.");
    }

    [MenuItem("Tools/Antares/Resume Velocity Flight", true)]
    private static bool ValidateResumeVelocityFlight()
    {
        return Application.isPlaying;
    }
    private static bool SceneAssetExists(string scenePath)
    {
        return AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePath) != null ||
            System.IO.File.Exists(
                System.IO.Path.Combine(
                    Application.dataPath.Replace("/Assets", string.Empty).Replace("\\Assets", string.Empty),
                    scenePath.Replace("/", System.IO.Path.DirectorySeparatorChar.ToString())
                )
            );
    }

    private static bool OpenAndSaveScene(string scenePath)
    {
        SceneAsset sceneAsset = AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePath);
        if (sceneAsset == null)
        {
            Debug.LogError($"[AntaresSceneDuplicationTest] Created scene is not a valid asset: {scenePath}");
            return false;
        }

        UnityEngine.SceneManagement.Scene scene =
            EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
        if (!scene.IsValid())
        {
            Debug.LogError($"[AntaresSceneDuplicationTest] Could not open created scene: {scenePath}");
            return false;
        }

        if (!EditorSceneManager.SaveScene(scene))
        {
            Debug.LogError($"[AntaresSceneDuplicationTest] Could not save created scene: {scenePath}");
            return false;
        }

        Debug.Log($"[AntaresSceneDuplicationTest] Verified and saved: {scenePath}");
        return true;
    }
    [MenuItem("Tools/Antares/Cleanup Velocity Question UI") ]
    private static void CleanupVelocityQuestionUI()
    {
        if (Application.isPlaying) { Debug.LogError("[AntaresSceneDuplicationTest] Stop Play Mode before cleanup."); return; }
        if (!EditorUtility.DisplayDialog("Cleanup Velocity Question UI", "Remove only VelocityQuestion... children from SolveVelocityY and SolveTotalVelocity?", "Remove", "Cancel")) return;
        CleanupVelocityQuestionScene(VelocityYScenePath);
        CleanupVelocityQuestionScene(TotalVelocityScenePath);
    }

    private static void CleanupVelocityQuestionScene(string scenePath)
    {
        var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
        if (!scene.IsValid()) { Debug.LogError("[AntaresSceneDuplicationTest] Invalid scene: " + scenePath); return; }
        var manager = Object.FindFirstObjectByType<FireCanonManager>();
        if (manager == null || manager.answerHolderCanvasGroup == null) { Debug.LogError("[AntaresSceneDuplicationTest] AnswersHolder missing: " + scenePath); return; }
        string[] names = { "VelocityQuestionV0", "VelocityQuestionAngle", "VelocityQuestionGravity", "VelocityQuestionTime", "VelocityQuestionVx", "VelocityQuestionVy", "VelocityQuestionUnknown" };
        bool changed = false;
        foreach (string name in names)
        {
            Transform child = manager.answerHolderCanvasGroup.transform.Find(name);
            if (child != null) { Object.DestroyImmediate(child.gameObject); changed = true; }
        }
        if (changed) { EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene); }
        Debug.Log("[AntaresSceneDuplicationTest] Cleanup checked: " + scenePath);
    }
    [MenuItem("Tools/Antares/Configure Velocity Flight Indicators")]
    private static void ConfigureVelocityFlightIndicators()
    {
        if (Application.isPlaying) { Debug.LogError("[AntaresSceneDuplicationTest] Stop Play Mode before configuring indicators."); return; }
        if (!EditorUtility.DisplayDialog("Configure Velocity Flight Indicators", "Create or reuse only t, Vx and Vy indicators in the two velocity scenes?", "Configure", "Cancel")) return;
        ConfigureVelocityIndicatorsInScene(VelocityYScenePath, true);
        ConfigureVelocityIndicatorsInScene(TotalVelocityScenePath, false);
    }

    private static void ConfigureVelocityIndicatorsInScene(string scenePath, bool timeOnly)
    {
        var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
        if (!scene.IsValid()) { Debug.LogError("[AntaresSceneDuplicationTest] Invalid scene: " + scenePath); return; }
        var manager = Object.FindFirstObjectByType<FireCanonManager>();
        var canvas = GameObject.Find("Cannon Canvas");
        if (manager == null || canvas == null) { Debug.LogError("[AntaresSceneDuplicationTest] Required objects missing: " + scenePath); return; }
        SerializedObject so = new SerializedObject(manager);
        if (timeOnly)
            AssignVelocityIndicator(so, canvas.transform, "VelocityFlightTime", "velocityFlightTimeText", new Vector2(0f, 180f));
        else
        {
            AssignVelocityIndicator(so, canvas.transform, "VelocityFlightVx", "velocityFlightVxText", new Vector2(-180f, 180f));
            AssignVelocityIndicator(so, canvas.transform, "VelocityFlightVy", "velocityFlightVyText", new Vector2(180f, 180f));
        }
        so.ApplyModifiedPropertiesWithoutUndo(); EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
        Debug.Log("[AntaresSceneDuplicationTest] Indicators configured: " + scenePath);
    }

    private static void AssignVelocityIndicator(SerializedObject so, Transform parent, string objectName, string propertyName, Vector2 position)
    {
        Transform child = parent.Find(objectName);
        if (child == null)
        {
            GameObject go = new GameObject(objectName, typeof(RectTransform), typeof(TextMeshProUGUI)); go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>(); rect.sizeDelta = new Vector2(260f, 48f); rect.anchoredPosition = position;
            TextMeshProUGUI text = go.GetComponent<TextMeshProUGUI>(); text.fontSize = 28f; text.alignment = TextAlignmentOptions.Center; text.text = objectName;
            TextMeshProUGUI style = parent.GetComponentInChildren<TextMeshProUGUI>(true);
            if (style != null) { text.font = style.font; text.fontSharedMaterial = style.fontSharedMaterial; text.color = style.color; }
            child = go.transform;
        }
        SerializedProperty prop = so.FindProperty(propertyName); if (prop != null) prop.objectReferenceValue = child.GetComponent<TMP_Text>();
    }
}
