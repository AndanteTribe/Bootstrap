#nullable enable

#if ENABLE_TEST_FRAMEWORK

using Bootstrap.Editor;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.TestTools.TestRunner.Api;
using UnityEngine;
using UnityEngine.TestTools;
using TestMode = UnityEngine.TestTools.TestMode;

[assembly: PrebuildSetupWithTestData(typeof(BootstrapSettings.PlayModeTestSetup))]
[assembly: PostBuildCleanupWithTestData(typeof(BootstrapSettings.PlayModeTestSetup))]

namespace Bootstrap.Editor
{
    public sealed partial class BootstrapSettings : IErrorCallbacks
    {
        private const string SessionKey = "jp.andantetribe.bootstrap.PlayModeTest";
        private static bool IsRunningPlayModeTests => SessionState.GetBool(SessionKey, false);

        // Test Framework creates these hooks with Activator.CreateInstance.
        internal sealed class PlayModeTestSetup : IPrebuildSetupWithTestData, IPostbuildCleanupWithTestData
        {
            public void Setup(TestData testData)
            {
                if ((testData.TestMode & TestMode.PlayMode) == 0)
                {
                    return;
                }

                SessionState.SetBool(SessionKey, true);
                EditorSceneManager.playModeStartScene = null;
                RegisterTestCallbacks();
            }

            public void Cleanup(TestData testData) => RestoreStartScene();
        }

        static partial void OnInitialize()
        {
            if (IsRunningPlayModeTests)
            {
                RegisterTestCallbacks();
            }
        }

        static partial void OnDeinitialize()
        {
            if (IsRunningPlayModeTests)
            {
                UnregisterTestCallbacks();
            }
        }

        private static void RegisterTestCallbacks()
        {
            UnregisterTestCallbacks();
            TestRunnerApi.RegisterTestCallback(instance);
            // Cancellation skips post-build cleanup.
            Application.quitting += RestoreStartScene;
        }

        private static void UnregisterTestCallbacks()
        {
            Application.quitting -= RestoreStartScene;
            TestRunnerApi.UnregisterTestCallback(instance);
        }

        private static void RestoreStartScene()
        {
            if (IsRunningPlayModeTests)
            {
                UnregisterTestCallbacks();
                SessionState.EraseBool(SessionKey);
                instance.Apply();
            }
        }

        void IErrorCallbacks.OnError(string _) => RestoreStartScene();
        void ICallbacks.RunStarted(ITestAdaptor _) { }
        void ICallbacks.RunFinished(ITestResultAdaptor _) { }
        void ICallbacks.TestStarted(ITestAdaptor _) { }
        void ICallbacks.TestFinished(ITestResultAdaptor _) { }
    }
}

#else

namespace Bootstrap.Editor
{
    public sealed partial class BootstrapSettings
    {
        private static bool IsRunningPlayModeTests => false;
    }
}

#endif