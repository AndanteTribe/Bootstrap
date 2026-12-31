#nullable enable

using System.Diagnostics;
using System.IO;
using System.Linq;
using Bootstrap.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Compilation;
using UnityEngine;
using UnityEngine.TestTools;

namespace Bootstrap.Tests.Editor
{
    public sealed class CompilationTests
    {
        private const string TestDefine = "ENABLE_TEST_FRAMEWORK";

        [Test]
        public void EditorAssemblyIncludesTestIntegration()
        {
            var assembly = typeof(BootstrapSettings).Assembly;
            Assert.That(assembly.IsDefined(typeof(PrebuildSetupWithTestDataAttribute), false), Is.True);
            Assert.That(assembly.IsDefined(typeof(PostBuildCleanupWithTestDataAttribute), false), Is.True);
        }

        [Test]
        public void CompilesWithoutTestFramework()
        {
            var assembly = CompilationPipeline.GetAssemblies(AssembliesType.Editor)
                .Single(a => a.name == "Bootstrap.Editor");
            Assert.That(assembly.defines, Does.Contain(TestDefine));

            // Keep the running Editor's version symbols and Unity API references.
            var references = assembly.allReferences.Where(path => Path.GetFileName(path) is not
                ("UnityEditor.TestRunner.dll" or "UnityEngine.TestRunner.dll" or "nunit.framework.dll"));
            var directory = Path.Combine("Temp", Path.GetRandomFileName());
            _ = Directory.CreateDirectory(directory);
            try
            {
                var response = Path.Combine(directory, "compile.rsp");
                var output = Path.Combine(directory, "Bootstrap.Editor.dll");
                var options = new[]
                {
                    "-nologo", "-nostdlib", "-target:library", $"-out:\"{output}\"",
                    $"-define:{string.Join(";", assembly.defines.Where(d => d != TestDefine))}",
                };
                File.WriteAllLines(response, options
                    .Concat(references.Select(path => $"-reference:\"{path}\""))
                    .Concat(assembly.sourceFiles.Select(path => $"\"{path}\"")));
                Compile(response);
                Assert.That(File.Exists(output), Is.True);
            }
            finally
            {
                Directory.Delete(directory, true);
            }
        }

        private static void Compile(string response)
        {
            var contents = EditorApplication.applicationContentsPath;
            var sdk = Path.Combine(contents, "DotNetSdk");
            var bundledSdk = Directory.Exists(Path.Combine(sdk, "sdk"));
            var compiler = bundledSdk
                ? Directory.EnumerateFiles(Path.Combine(sdk, "sdk"), "csc.dll", SearchOption.AllDirectories).Single()
                : Path.Combine(contents, "DotNetSdkRoslyn", "csc.dll");
            var dotnet = Path.Combine(bundledSdk ? sdk : Path.Combine(contents, "NetCoreRuntime"),
                Application.platform == RuntimePlatform.WindowsEditor ? "dotnet.exe" : "dotnet");
            using var process = Process.Start(new ProcessStartInfo(dotnet, $"\"{compiler}\" @\"{response}\"")
            {
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
            });
            var stdout = process.StandardOutput.ReadToEndAsync();
            var stderr = process.StandardError.ReadToEndAsync();
            if (!process.WaitForExit(30000))
            {
                process.Kill();
                Assert.Fail("Unity's C# compiler timed out.");
            }

            Assert.That(process.ExitCode, Is.Zero, stdout.Result + stderr.Result);
        }
    }
}