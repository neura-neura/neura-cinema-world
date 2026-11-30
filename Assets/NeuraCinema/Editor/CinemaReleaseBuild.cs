using System;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using VRC.SDK3.Editor;
using VRC.Core;
public static class CinemaReleaseBuild
{
    public static async void Run(){
        try{
            if(EditorUserBuildSettings.activeBuildTarget!=BuildTarget.StandaloneWindows64){if(!EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Standalone,BuildTarget.StandaloneWindows64))throw new Exception("Missing Windows build support");}
            var path=File.Exists("Assets/NeuraCinema/NeuraCinemaWorld.unity")?"Assets/NeuraCinema/NeuraCinemaWorld.unity":"Assets/NeuraCinema/Demo/PlayerDemo.unity";EditorSceneManager.OpenScene(path);
            ApiCredentials.Load();var ready=new TaskCompletionSource<bool>();APIUser.InitialFetchCurrentUser(x=>ready.TrySetResult(true),x=>ready.TrySetResult(false));await Task.WhenAny(ready.Task,Task.Delay(20000));
            EditorApplication.ExecuteMenuItem("VRChat SDK/Show Control Panel");IVRCSdkWorldBuilderApi builder=null;
            for(int i=0;i<100;i++){if(VRCSdkControlPanel.window!=null&&VRCSdkControlPanel.TryGetBuilder<IVRCSdkWorldBuilderApi>(out builder))break;await Task.Delay(500);}
            if(builder==null)throw new Exception("SDK builder unavailable");builder.RegisterBuilder(VRCSdkControlPanel.window);
            if(!builder.IsValidBuilder(out string validation))throw new Exception(validation);
            await Task.Delay(2500);while(EditorApplication.isCompiling||EditorApplication.isUpdating)await Task.Delay(500);
            string output=await builder.Build();if(!File.Exists(output))throw new Exception("No built world asset");File.WriteAllText("Logs/release-build-validation.txt","PASS VRChat SDK Windows PC validation and asset-bundle build\nSize: "+new FileInfo(output).Length+" bytes\n");EditorApplication.Exit(0);
        }catch(Exception e){File.WriteAllText("Logs/release-build-validation.txt","FAIL "+e);Debug.LogException(e);EditorApplication.Exit(1);}
    }
}
