#nullable enable

using System.IO;
using System.Reflection;
using Bootstrap.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;

namespace Bootstrap.Tests.Editor
{
    public sealed class BootstrapSettingsTests
    {
        private const string SettingsPath = "ProjectSettings/Bootstrap.asset";
        private const string ScenePath = "Assets/Bootstrap.unity";
        private bool _canReset;

        [SetUp]
        public void RequireDefaultSettings()
        {
            _canReset = !File.Exists(SettingsPath);
            if (!_canReset)
            {
                Assert.Ignore("Reset the project override before running the settings tests.");
            }
        }

        [TearDown]
        public void ResetSettings()
        {
            if (!_canReset)
            {
                return;
            }

            var reset = typeof(BootstrapSettings).GetMethod("ResetToDefault", BindingFlags.Instance | BindingFlags.NonPublic);
            _ = reset.Invoke(BootstrapSettings.instance, null);
        }

        [Test]
        public void DefaultSceneIsAppliedWithoutSaving()
        {
            Assert.That(AssetDatabase.GetAssetPath(BootstrapSettings.Scene), Is.EqualTo(ScenePath));
            Assert.That(EditorSceneManager.playModeStartScene, Is.EqualTo(BootstrapSettings.Scene));
            Assert.That(File.Exists(SettingsPath), Is.False);
        }

        [Test]
        public void ExplicitNullUsesOpenScenesAndSavesOverride()
        {
            BootstrapSettings.Scene = null;
            Assert.That(BootstrapSettings.Scene, Is.Null);
            Assert.That(EditorSceneManager.playModeStartScene, Is.Null);
            Assert.That(File.ReadAllText(SettingsPath), Does.Contain("_isOverridden: 1"));
        }

        [Test]
        public void AssigningScenePersistsItsReference()
        {
            var scene = AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath);
            Assert.That(scene, Is.Not.Null);
            BootstrapSettings.Scene = null;
            BootstrapSettings.Scene = scene;
            Assert.That(EditorSceneManager.playModeStartScene, Is.EqualTo(scene));
            Assert.That(File.ReadAllText(SettingsPath), Does.Contain(AssetDatabase.AssetPathToGUID(ScenePath)));
        }

        [Test]
        public void ResetRemovesOverrideAndRestoresDefault()
        {
            BootstrapSettings.Scene = null;
            ResetSettings();
            Assert.That(File.Exists(SettingsPath), Is.False);
            Assert.That(AssetDatabase.GetAssetPath(EditorSceneManager.playModeStartScene), Is.EqualTo(ScenePath));
        }
    }
}