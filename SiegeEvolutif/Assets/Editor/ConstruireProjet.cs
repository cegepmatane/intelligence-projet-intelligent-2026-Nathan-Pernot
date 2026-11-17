using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Outils d'éditeur, utilisables par menu ou en ligne de commande (-executeMethod) :
///  - ConstruireScene : crée les réglages (.asset) et la scène Jeu.unity ;
///  - CompilerLinux : compile la version Linux dans Build/Linux.
/// </summary>
public static class ConstruireProjet
{
    const string DOSSIER_REGLAGES = "Assets/Reglages";
    const string SCENE = "Assets/Scenes/Jeu.unity";

    [MenuItem("Siege Evolutif/Construire la scene")]
    public static void ConstruireScene()
    {
        Directory.CreateDirectory(DOSSIER_REGLAGES);
        Directory.CreateDirectory("Assets/Scenes");

        var attaquant = Charger($"{DOSSIER_REGLAGES}/Attaquant.asset", ScriptableObject.CreateInstance<ReglagesAttaquant>);
        var tours = new ReglagesTour[3];
        for (int i = 0; i < 3; i++)
        {
            var type = (TypeTour)i;
            tours[i] = Charger($"{DOSSIER_REGLAGES}/Tour{type}.asset", () => ReglagesTour.ParDefaut(type));
        }

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var cam = new GameObject("Main Camera", typeof(Camera));
        cam.tag = "MainCamera";
        var c = cam.GetComponent<Camera>();
        c.orthographic = true;
        c.orthographicSize = 8.2f;
        cam.transform.position = new Vector3(14f, 7f, -10f);

        var jeu = new GameObject("Jeu").AddComponent<Jeu>();
        jeu.reglagesAttaquant = attaquant;
        jeu.reglagesTours = tours;

        EditorSceneManager.SaveScene(scene, SCENE);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(SCENE, true) };
        AssetDatabase.SaveAssets();
        Debug.Log("[ConstruireProjet] scene et reglages crees");
    }

    static T Charger<T>(string chemin, System.Func<T> creer) where T : ScriptableObject
    {
        var a = AssetDatabase.LoadAssetAtPath<T>(chemin);
        if (a != null) return a; // ne pas écraser un réglage déjà équilibré à la main
        a = creer();
        AssetDatabase.CreateAsset(a, chemin);
        return a;
    }

    [MenuItem("Siege Evolutif/Compiler Linux")]
    public static void CompilerLinux()
    {
        var r = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { SCENE },
            locationPathName = "Build/Linux/SiegeEvolutif.x86_64",
            target = BuildTarget.StandaloneLinux64,
            options = BuildOptions.None,
        });
        Debug.Log($"[ConstruireProjet] build : {r.summary.result}, {r.summary.totalErrors} erreur(s)");
        if (Application.isBatchMode) EditorApplication.Exit(r.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded ? 0 : 1);
    }
}
