using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
namespace RovaStudio.Editor {
    public static class MakeAndroidPreview {
        public static void Build() {
            if(EditorUserBuildSettings.activeBuildTarget!=BuildTarget.Android)
                throw new InvalidOperationException("Open this project with Android as the active build target.");
            CreateHarborScene.Ensure();
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android,"com.technovalabs.rovastudio");
            EditorUserBuildSettings.buildAppBundle=false;
            Directory.CreateDirectory("Builds/Android");
            var options=new BuildPlayerOptions {
                scenes=new[]{"Assets/Scenes/HarborDistrict.unity"},
                locationPathName="Builds/Android/ROVA-Studio-preview.apk",
                target=BuildTarget.Android,options=BuildOptions.Development
            };
            if(BuildPipeline.BuildPlayer(options).summary.result!=BuildResult.Succeeded)
                throw new InvalidOperationException("ROVA Studio Android build failed.");
        }
    }
}
