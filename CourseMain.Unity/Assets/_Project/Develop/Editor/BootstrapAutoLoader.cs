using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;

namespace _Project.Editor
{
    [InitializeOnLoad]
    public static class BootstrapAutoLoader
    {
        const string MENU_PATH = "Tools/Game/ForceLoadBootstrapScene";
        const string ENABLE_KEY_PATH = "Game/ForceLoadBootstrap";

        static BootstrapAutoLoader()
        {
            EditorApplication.playModeStateChanged += EditorApplication_playModeStateChanged;
        }

        private static bool IsEnabled
        {
            get => EditorPrefs.GetBool(ENABLE_KEY_PATH);
            set => EditorPrefs.SetBool(ENABLE_KEY_PATH, value);
        }

        [MenuItem(MENU_PATH)]
        private static void Toggle()
        {
            IsEnabled = !IsEnabled;
        }

        [MenuItem(MENU_PATH, true)]
        private static bool ToggleValidate()
        {
            Menu.SetChecked(MENU_PATH, IsEnabled);
            return true;
        }

        private static void EditorApplication_playModeStateChanged(PlayModeStateChange state)
        {
            if (state != PlayModeStateChange.EnteredPlayMode) return;

            EditorSceneManager.playModeStartScene = IsEnabled ? AssetDatabase.LoadAssetAtPath<SceneAsset>(EditorBuildSettings.scenes.Where(e => e.enabled).FirstOrDefault()?.path) : null;
        }
    }
}
