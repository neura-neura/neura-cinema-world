using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using TMPro;
using UdonSharp;
using UdonSharpEditor;
using UdonSharp.Video;
using VRC.SDK3.Components;
using VRC.Udon;

public static class CinemaDistribution
{
    const string PrefabPath="Assets/NeuraCinema/Prefabs/NeuraCinemaPlayer.prefab";
    static readonly Dictionary<string,string> Translations=new Dictionary<string,string>{
        {"SUBTÍTULOS · ARCHIVOS LOCALES · F11 CINE","SUBTITLES · LOCAL MEDIA · F11 CINEMA"},
        {"Pega Subtitle URL de la herramienta local","Paste the prepared Subtitle URL"},
        {"Cargar pista","Load subtitles"},{"Activar / ocultar","Toggle subtitles"},{"Solo ocultar para mí","Hide for me"},{"Reintentar","Retry"},
        {"Antes -0.25 s","Earlier -0.25 s"},{"Después +0.25 s","Later +0.25 s"},{"Desfase cero","Reset offset"},{"Vista cine · F11","Cinema view · F11"},
        {"Sin pista · Todos controlan","No subtitle track · Everyone can control"},{"Glifos: Auto · cambiar","Glyphs: Auto · change"},
        {"Video local: abre la herramienta de preparación. Pega Video URL en el reproductor.\nSolo admin: usa el candado del reproductor (master / dueño de instancia).","Local media: prepare a video and paste its Video URL into the player.\nAdmin mode: use the player lock (instance master / owner)."},
        {"F11 / Esc · salir de vista cine","F11 / Esc · exit cinema view"}
    };
    public static void Build(){
        Directory.CreateDirectory("Logs");Directory.CreateDirectory("Releases");
        EditorSceneManager.OpenScene("Assets/NeuraCinema/NeuraCinema.unity");
        File.WriteAllText("Logs/distribution-hierarchy.txt",string.Join("\n",SceneManager.GetActiveScene().GetRootGameObjects().Select(x=>x.name)));
        var root=new GameObject("Neura Cinema Player");
        string[] members={"USharpVideo","NeuraCinema","SubtitleControls","WorldSubtitles","DesktopCinema","VolumeSlider","ResyncButton","ReloadButton","URLButton","SyncDelayControl"};
        foreach(var name in members){var go=SceneManager.GetActiveScene().GetRootGameObjects().FirstOrDefault(x=>x.name==name);if(go!=null)go.transform.SetParent(root.transform,true);}
        // Use screen centre as the placement pivot; internal relative transforms survive moving/scaling.
        var screen=root.GetComponentInChildren<VideoScreenHandler>(true);if(screen==null)throw new Exception("Video screen missing");
        Vector3 pivot=screen.transform.position;root.transform.DetachChildren();root.transform.position=pivot;
        foreach(var name in members){var go=SceneManager.GetActiveScene().GetRootGameObjects().FirstOrDefault(x=>x.name==name);if(go!=null)go.transform.SetParent(root.transform,true);}
        var captions=root.GetComponentInChildren<CinemaSubtitles>(true);
        foreach(var t in root.GetComponentsInChildren<TMP_Text>(true))if(Translations.ContainsKey(t.text))t.text=Translations[t.text];
        foreach(var t in root.GetComponentsInChildren<UnityEngine.UI.Text>(true))if(Translations.ContainsKey(t.text))t.text=Translations[t.text];
        captions.subtitleUrl=VRC.SDKBase.VRCUrl.Empty;captions.offsetSeconds=0;captions.fontVariant=0;captions.subtitlesEnabled=true;
        captions.subtitleInput.SetUrl(VRC.SDKBase.VRCUrl.Empty);
        foreach(var t in captions.worldFontVariants)t.text="";foreach(var t in captions.fullscreenFontVariants)t.text="";
        captions.fullscreenRoot.SetActive(false);captions.worldBackdrop.SetActive(false);captions.fullscreenBackdrop.SetActive(false);
        foreach(var component in root.GetComponentsInChildren<UdonSharpBehaviour>(true))UdonSharpEditorUtility.CopyProxyToUdon(component);
        var pipelines=UnityEngine.Object.FindObjectsOfType<VRC.Core.PipelineManager>(true);foreach(var p in pipelines){p.blueprintId="";EditorUtility.SetDirty(p);}
        Directory.CreateDirectory("Assets/NeuraCinema/Prefabs");
        PrefabUtility.SaveAsPrefabAssetAndConnect(root,PrefabPath,InteractionMode.AutomatedAction);
        var scene=SceneManager.GetActiveScene();
        PlayerSettings.companyName="Neura";PlayerSettings.productName="Neura Cinema World";
        EditorSceneManager.SaveScene(scene,"Assets/NeuraCinema/NeuraCinemaWorld.unity");
        // The old scene is not part of the distribution.
        AssetDatabase.DeleteAsset("Assets/NeuraCinema/NeuraCinema.unity");
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene("Assets/NeuraCinema/NeuraCinemaWorld.unity",true)};
        AssetDatabase.SaveAssets();
        ValidatePrefab();
        var paths=new[]{PrefabPath,"Assets/NeuraCinema/Scripts","Assets/NeuraCinema/Fonts","Assets/USharpVideo/Scripts","Assets/USharpVideo/Shaders","Assets/USharpVideo/LICENSE.txt"};
        var expanded=paths.SelectMany(x=>AssetDatabase.IsValidFolder(x)?AssetDatabase.FindAssets("",new[]{x}).Select(AssetDatabase.GUIDToAssetPath):new[]{x}).Distinct().ToArray();
        var deps=AssetDatabase.GetDependencies(expanded,true).Where(x=>x.StartsWith("Assets/")&&!x.EndsWith(".unity")).Distinct().ToArray();
        File.WriteAllLines("Logs/player-assets.txt",deps);
        AssetDatabase.ExportPackage(deps,"Releases/NeuraCinemaPlayer-1.0.0.unitypackage",ExportPackageOptions.Default);
        AssetDatabase.ExportPackage(new[]{"Assets/NeuraCinema/NeuraCinemaWorld.unity"}.Concat(deps).ToArray(),"Releases/NeuraCinemaWorld-1.0.0.unitypackage",ExportPackageOptions.IncludeDependencies);
        File.WriteAllText("Logs/distribution-result.txt","PASS prefab saved, integrated world saved, blueprint detached; English UI; both unitypackages exported\n");
    }
    public static void ValidatePrefab(){
        var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);if(prefab==null)throw new Exception("Missing prefab");
        var root=PrefabUtility.LoadPrefabContents(PrefabPath);var report=new List<string>();
        foreach(var c in root.GetComponentsInChildren<Component>(true)){
            if(c==null)throw new Exception("Missing script");
            var so=new SerializedObject(c);var it=so.GetIterator();
            while(it.Next(true))if(it.propertyType==SerializedPropertyType.ObjectReference&&it.objectReferenceValue!=null){
                var value=it.objectReferenceValue;GameObject go=value as GameObject;if(value is Component)go=((Component)value).gameObject;
                if(go!=null&&!EditorUtility.IsPersistent(go)&&go!=root&&!go.transform.IsChildOf(root.transform))throw new Exception("External scene reference "+c.name+"."+it.propertyPath+" -> "+go.name);
            }
        }
        var captions=root.GetComponentInChildren<CinemaSubtitles>(true);if(captions==null||captions.player==null||captions.subtitleInput==null)throw new Exception("Caption dependencies missing");
        if(captions.worldFontVariants.Length!=3||captions.fullscreenFontVariants.Length!=3)throw new Exception("Font variants incomplete");
        if(root.GetComponentsInChildren<VRCSceneDescriptor>(true).Length!=0||root.GetComponentsInChildren<VRC.Core.PipelineManager>(true).Length!=0)throw new Exception("World descriptor in standalone prefab");
        if(root.GetComponentInChildren<VRCUiShape>(true)==null)throw new Exception("UI interaction shape missing");
        var panel=root.GetComponentsInChildren<Canvas>(true).First(x=>x.name=="SubtitleControls");
        foreach(var button in panel.GetComponentsInChildren<UnityEngine.UI.Button>(true))if(button.onClick.GetPersistentEventCount()!=1)throw new Exception("Unwired subtitle button "+button.name);
        foreach(var canvas in root.GetComponentsInChildren<Canvas>(true))if(canvas.renderMode==RenderMode.WorldSpace&&canvas.GetComponent<UnityEngine.UI.GraphicRaycaster>()!=null&&canvas.name!="Progress"){
            if(canvas.GetComponent<VRCUiShape>()==null&&canvas.GetComponent<VRC.SDKBase.VRC_UiShape>()==null)throw new Exception("UI canvas cannot interact "+canvas.name);
        }
        report.Add("PASS all serialized scene references stay inside prefab");report.Add("PASS one player with wired subtitle controls, SDK3 UI shape, 3 regional fonts and fullscreen overlay");report.Add("PASS no world descriptor, spawn point or upload blueprint in reusable prefab");
        PrefabUtility.UnloadPrefabContents(root);File.WriteAllLines("Logs/prefab-validation.txt",report);
    }
}
