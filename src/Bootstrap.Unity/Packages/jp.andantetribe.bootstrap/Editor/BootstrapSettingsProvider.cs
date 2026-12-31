#nullable enable

using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace Bootstrap.Editor
{
    internal static class BootstrapSettingsProvider
    {
        [SettingsProvider]
        private static SettingsProvider CreateProvider() => new("Project/Editor/Bootstrap", SettingsScope.Project)
        {
            activateHandler = static (searchContext, root) =>
            {
                var content = new ScrollView();
                root.Add(content);
                var panel = content.contentContainer;
                panel.style.paddingLeft = 14;
                panel.style.paddingRight = 14;
                panel.style.paddingTop = 6;
                panel.style.paddingBottom = 12;
                panel.Add(new Label("Bootstrap")
                {
                    style = { fontSize = 18, marginBottom = 14 },
                });
                panel.Add(new Label("Play Mode")
                {
                    style = { unityFontStyleAndWeight = FontStyle.Bold, marginBottom = 5 },
                });

                var field = new ObjectField("Start Scene")
                {
                    objectType = typeof(SceneAsset),
                    allowSceneObjects = false,
                    tooltip = "Select None to start Play Mode with the open scenes.",
                    value = BootstrapSettings.Scene,
                };
                _ = field.RegisterValueChangedCallback(static evt => BootstrapSettings.Scene = (SceneAsset?)evt.newValue);
                panel.Add(field);
                panel.Add(new Label("By default, Play Mode starts in the first enabled scene in the active Scene List.")
                {
                    style = { whiteSpace = WhiteSpace.Normal, marginTop = 5, opacity = 0.8f },
                });

                panel.Add(new Button(() =>
                {
                    BootstrapSettings.instance.ResetToDefault();
                    field.SetValueWithoutNotify(BootstrapSettings.Scene);
                })
                {
                    text = "Reset to Default",
                    style = { alignSelf = Align.FlexStart, marginTop = 10, minHeight = 22 },
                });
            },
        };
    }
}