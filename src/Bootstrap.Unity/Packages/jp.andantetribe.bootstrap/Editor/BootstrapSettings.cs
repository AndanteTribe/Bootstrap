#nullable enable

using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Bootstrap.Editor
{
    /// <summary>
    /// Manages the project's Play Mode start scene in the Unity Editor.
    /// By default, Bootstrap selects the first enabled scene in <see cref="EditorBuildSettings.scenes"/>
    /// at Editor startup and after a script reload.
    /// </summary>
    [FilePath("ProjectSettings/Bootstrap.asset", FilePathAttribute.Location.ProjectFolder)]
    public sealed partial class BootstrapSettings : ScriptableSingleton<BootstrapSettings>
    {
        [SerializeField]
        private SceneAsset? _scene;

        [SerializeField]
        private bool _isOverridden;

        /// <summary>
        /// Gets or sets the scene the Editor loads when entering Play Mode.
        /// A value of <see langword="null"/> starts Play Mode with the currently open scenes.
        /// </summary>
        /// <remarks>
        /// Assigning any value, including <see langword="null"/>, saves a project-wide override
        /// in <c>ProjectSettings/Bootstrap.asset</c>. To remove the override and select the first
        /// enabled scene again, choose <b>Reset to Default</b> in Project Settings &gt; Editor &gt; Bootstrap.
        /// </remarks>
        public static SceneAsset? Scene
        {
            get => instance._scene;
            set
            {
                var settings = instance;
                settings._scene = value;
                settings._isOverridden = true;
                settings.Save(true);
                settings.Apply();
            }
        }

#if UNITY_6000_6_OR_NEWER
        [Unity.Scripting.LifecycleManagement.OnCodeInitializing]
#else
        [InitializeOnLoadMethod]
#endif
        private static void Initialize()
        {
            OnInitialize();
            EditorApplication.delayCall += ApplyInitialScene;
        }

#if UNITY_6000_6_OR_NEWER
        [Unity.Scripting.LifecycleManagement.OnCodeDeinitializing]
        private static void Deinitialize()
        {
            EditorApplication.delayCall -= ApplyInitialScene;
            OnDeinitialize();
        }
#endif

        static partial void OnInitialize();
        static partial void OnDeinitialize();

        private static void ApplyInitialScene()
        {
            if (!IsRunningPlayModeTests)
            {
                instance.Refresh();
            }
        }

        private void Refresh()
        {
            if (!_isOverridden)
            {
                _scene = GetDefaultScene();
            }

            Apply();
        }

        internal void ResetToDefault()
        {
            File.Delete(GetFilePath());
            _isOverridden = false;
            Refresh();
        }

        private static SceneAsset? GetDefaultScene()
        {
            foreach (var scene in EditorBuildSettings.scenes)
            {
                if (scene.enabled)
                {
                    return AssetDatabase.LoadAssetAtPath<SceneAsset>(scene.path);
                }
            }

            return null;
        }

        private void Apply()
        {
            if (!IsRunningPlayModeTests)
            {
                EditorSceneManager.playModeStartScene = _scene;
            }
        }
    }
}