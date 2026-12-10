using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace RovaStudio.Editor {
    public static class CreateHarborScene {
        const string ScenePath="Assets/Scenes/HarborDistrict.unity";
        [MenuItem("ROVA Studio/Create or Open Harbor District")]
        public static void Open() {
            if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
            Ensure();
        }
        public static void Ensure() {
            PlayerSettings.productName="ROVA Studio";
            PlayerSettings.companyName="TechNova Labs";
            PlayerSettings.defaultInterfaceOrientation=UIOrientation.LandscapeLeft;
            if(!File.Exists(ScenePath)){
                Directory.CreateDirectory("Assets/Scenes");
                var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
                new GameObject("ROVA Studio / Harbor District").AddComponent<HarborDistrict>();
                if(!EditorSceneManager.SaveScene(scene,ScenePath))throw new InvalidOperationException("Could not save the Harbor District scene.");
            }
            else EditorSceneManager.OpenScene(ScenePath);
            EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(ScenePath,true)};
        }
    }
}
