#nullable enable

using System.Collections;
using NUnit.Framework;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Bootstrap.Tests.Runtime
{
    public sealed class PlayModeTests
    {
        [UnityTest, Timeout(10000)]
        public IEnumerator TestRunnerKeepsItsOwnScene()
        {
            yield return null;
            Assert.That(SceneManager.GetActiveScene().path, Is.Not.EqualTo("Assets/Bootstrap.unity"));
#if UNITY_EDITOR
            Assert.That(UnityEditor.SceneManagement.EditorSceneManager.playModeStartScene, Is.Null);
#endif
        }
    }
}