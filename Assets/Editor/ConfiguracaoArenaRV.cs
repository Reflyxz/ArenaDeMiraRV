using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEditor.XR.Management;
using UnityEditor.XR.Management.Metadata;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Management;

/// <summary>
/// Utilidades de editor da Arena de Mira RV:
/// - abre a cena ArenaMira automaticamente na primeira abertura do projeto;
/// - garante que a cena seja a primeira da lista de build;
/// - cria os templates Gradle exigidos pelo Cardboard a partir dos templates da
///   SUA versão do Unity (evita incompatibilidade entre versões);
/// - menu "Arena de Mira RV" para reaplicar as configurações de Android/Cardboard.
/// </summary>
[InitializeOnLoad]
public static class ConfiguracaoArenaRV
{
    public const string CaminhoCena = "Assets/Scenes/ArenaMira.unity";

    private const string PastaAndroid = "Assets/Plugins/Android";
    private const string MainTemplate = PastaAndroid + "/mainTemplate.gradle";
    private const string PropertiesTemplate = PastaAndroid + "/gradleTemplate.properties";
    private const string ChaveSessao = "ArenaDeMiraRV.Inicializado";
    private const string LoaderCardboard = "Google.XR.Cardboard.XRLoader";

    // Dependências indicadas no quickstart do Google Cardboard para Unity.
    private static readonly string[] DependenciasGradle =
    {
        "implementation 'androidx.appcompat:appcompat:1.6.1'",
        "implementation 'com.google.android.gms:play-services-vision:20.1.3'",
        "implementation 'com.google.android.material:material:1.12.0'",
        "implementation 'com.google.protobuf:protobuf-javalite:3.19.4'",
    };

    private static readonly string[] PropriedadesGradle =
    {
        "android.enableJetifier=true",
        "android.useAndroidX=true",
    };

    static ConfiguracaoArenaRV()
    {
        EditorApplication.delayCall += AoCarregarProjeto;
    }

    private static void AoCarregarProjeto()
    {
        if (Application.isBatchMode || EditorApplication.isPlayingOrWillChangePlaymode)
            return;

        if (SessionState.GetBool(ChaveSessao, false))
            return;
        SessionState.SetBool(ChaveSessao, true);

        GarantirCenaNoBuild();
        AplicarPlayerSettingsAndroid();
        AtribuirLoaderCardboard();
        GarantirTemplatesGradle(false);
        AbrirCenaSeNenhumaAberta();
    }

    private static void AbrirCenaSeNenhumaAberta()
    {
        Scene ativa = SceneManager.GetActiveScene();
        bool semCena = string.IsNullOrEmpty(ativa.path) && !ativa.isDirty;
        if (semCena && File.Exists(CaminhoCena))
            EditorSceneManager.OpenScene(CaminhoCena, OpenSceneMode.Single);
    }

    private static void GarantirCenaNoBuild()
    {
        EditorBuildSettingsScene[] cenas = EditorBuildSettings.scenes;
        if (cenas.Length > 0 && cenas[0].path == CaminhoCena && cenas[0].enabled)
            return;

        var lista = cenas.Where(c => c.path != CaminhoCena).ToList();
        lista.Insert(0, new EditorBuildSettingsScene(CaminhoCena, true));
        EditorBuildSettings.scenes = lista.ToArray();
    }

    [MenuItem("Arena de Mira RV/Abrir cena ArenaMira", false, 0)]
    public static void AbrirCena()
    {
        if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            EditorSceneManager.OpenScene(CaminhoCena, OpenSceneMode.Single);
    }

    [MenuItem("Arena de Mira RV/Reaplicar configurações Android + Cardboard", false, 20)]
    public static void ConfigurarAndroid()
    {
        GarantirCenaNoBuild();
        AplicarPlayerSettingsAndroid();

        bool loaderOk = AtribuirLoaderCardboard();
        bool gradleOk = GarantirTemplatesGradle(true);

        AssetDatabase.SaveAssets();

        string msg = "Configurações de Android aplicadas.\n\n" +
                     (loaderOk ? "✓ Cardboard XR Plugin ativo para Android.\n"
                               : "✗ Ative manualmente: Project Settings > XR Plug-in Management > Android > Cardboard XR Plugin.\n") +
                     (gradleOk ? "✓ Templates Gradle do Cardboard prontos."
                               : "✗ Instale o módulo Android Build Support no Unity Hub e repita este menu.");
        EditorUtility.DisplayDialog("Arena de Mira RV", msg, "OK");
    }

    /// <summary>
    /// Player Settings recomendados no quickstart do Cardboard. Só altera o que estiver diferente.
    /// </summary>
    private static void AplicarPlayerSettingsAndroid()
    {
        try
        {
            NamedBuildTarget android = NamedBuildTarget.Android;
            if (string.IsNullOrEmpty(PlayerSettings.GetApplicationIdentifier(android)) ||
                PlayerSettings.GetApplicationIdentifier(android).StartsWith("com.DefaultCompany", StringComparison.Ordinal))
                PlayerSettings.SetApplicationIdentifier(android, "com.faculdade.arenademirarv");
            if (PlayerSettings.GetScriptingBackend(android) != ScriptingImplementation.IL2CPP)
                PlayerSettings.SetScriptingBackend(android, ScriptingImplementation.IL2CPP);
            if (PlayerSettings.Android.targetArchitectures != AndroidArchitecture.ARM64)
                PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            if (PlayerSettings.Android.minSdkVersion < AndroidSdkVersions.AndroidApiLevel26)
                PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
            if (!PlayerSettings.Android.forceInternetPermission)
                PlayerSettings.Android.forceInternetPermission = true;
            if (PlayerSettings.Android.applicationEntry != AndroidApplicationEntry.Activity)
                PlayerSettings.Android.applicationEntry = AndroidApplicationEntry.Activity;
            if (PlayerSettings.defaultInterfaceOrientation != UIOrientation.LandscapeLeft)
                PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;

            var apis = PlayerSettings.GetGraphicsAPIs(BuildTarget.Android);
            if (PlayerSettings.GetUseDefaultGraphicsAPIs(BuildTarget.Android) || apis.Length != 1 ||
                apis[0] != UnityEngine.Rendering.GraphicsDeviceType.OpenGLES3)
            {
                PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
                PlayerSettings.SetGraphicsAPIs(BuildTarget.Android,
                    new[] { UnityEngine.Rendering.GraphicsDeviceType.OpenGLES3 });
            }
        }
        catch (Exception e)
        {
            Debug.LogWarning("[Arena de Mira RV] Não foi possível aplicar Player Settings de Android: " + e.Message);
        }
    }

    private static bool AtribuirLoaderCardboard()
    {
        try
        {
            XRGeneralSettings android =
                XRGeneralSettingsPerBuildTarget.XRGeneralSettingsForBuildTarget(BuildTargetGroup.Android);
            if (android == null || android.Manager == null)
                return false;

            android.InitManagerOnStart = true;
            if (!XRPackageMetadataStore.IsLoaderAssigned(LoaderCardboard, BuildTargetGroup.Android))
                return XRPackageMetadataStore.AssignLoader(android.Manager, LoaderCardboard, BuildTargetGroup.Android);
            return true;
        }
        catch (Exception e)
        {
            Debug.LogWarning("[Arena de Mira RV] Não foi possível configurar o XR: " + e.Message);
            return false;
        }
    }

    /// <summary>
    /// Cria/atualiza Assets/Plugins/Android/mainTemplate.gradle e gradleTemplate.properties
    /// a partir dos templates da versão do Unity instalada, acrescentando o que o Cardboard exige.
    /// </summary>
    public static bool GarantirTemplatesGradle(bool avisar)
    {
        string pastaTemplates = PastaTemplatesUnity();
        if (pastaTemplates == null)
        {
            if (avisar)
                Debug.LogWarning("[Arena de Mira RV] Módulo Android Build Support não encontrado. " +
                                 "Instale-o pelo Unity Hub para gerar o APK.");
            return false;
        }

        Directory.CreateDirectory(PastaAndroid);
        bool alterou = false;

        // mainTemplate.gradle
        string main = File.Exists(MainTemplate)
            ? File.ReadAllText(MainTemplate)
            : File.ReadAllText(Path.Combine(pastaTemplates, "mainTemplate.gradle"));
        string mainNovo = InserirDependencias(main);
        if (!File.Exists(MainTemplate) || mainNovo != main)
        {
            File.WriteAllText(MainTemplate, mainNovo);
            alterou = true;
        }

        // gradleTemplate.properties
        string props = File.Exists(PropertiesTemplate)
            ? File.ReadAllText(PropertiesTemplate)
            : File.ReadAllText(Path.Combine(pastaTemplates, "gradleTemplate.properties"));
        string propsNovo = AjustarPropriedades(props);
        if (!File.Exists(PropertiesTemplate) || propsNovo != props)
        {
            File.WriteAllText(PropertiesTemplate, propsNovo);
            alterou = true;
        }

        AtivarTemplatesNoPlayerSettings();

        if (alterou)
        {
            AssetDatabase.Refresh();
            Debug.Log("[Arena de Mira RV] Templates Gradle do Cardboard criados em " + PastaAndroid);
        }

        return true;
    }

    private static string PastaTemplatesUnity()
    {
        try
        {
            string motor = BuildPipeline.GetPlaybackEngineDirectory(BuildTarget.Android, BuildOptions.None);
            if (!string.IsNullOrEmpty(motor))
            {
                string pasta = Path.Combine(motor, "Tools", "GradleTemplates");
                if (File.Exists(Path.Combine(pasta, "mainTemplate.gradle")))
                    return pasta;
            }
        }
        catch (Exception)
        {
            // Módulo Android não instalado.
        }

        string alternativa = Path.Combine(EditorApplication.applicationContentsPath,
            "PlaybackEngines", "AndroidPlayer", "Tools", "GradleTemplates");
        return File.Exists(Path.Combine(alternativa, "mainTemplate.gradle")) ? alternativa : null;
    }

    private static string InserirDependencias(string texto)
    {
        string faltando = string.Concat(DependenciasGradle
            .Where(d => !texto.Contains(d))
            .Select(d => "    " + d + "\n"));
        if (faltando.Length == 0)
            return texto;

        int marcador = texto.IndexOf("**DEPS**", StringComparison.Ordinal);
        if (marcador >= 0)
            return texto.Insert(marcador, faltando);

        int bloco = texto.IndexOf("dependencies {", StringComparison.Ordinal);
        if (bloco >= 0)
        {
            int fimLinha = texto.IndexOf('\n', bloco);
            return texto.Insert(fimLinha + 1, faltando);
        }

        return texto + "\ndependencies {\n" + faltando + "}\n";
    }

    private static string AjustarPropriedades(string texto)
    {
        foreach (string linha in PropriedadesGradle)
        {
            string chave = linha.Substring(0, linha.IndexOf('='));
            string[] linhas = texto.Replace("\r\n", "\n").Split('\n');
            bool existe = false;
            for (int i = 0; i < linhas.Length; i++)
            {
                if (linhas[i].Trim().StartsWith(chave + "=", StringComparison.Ordinal))
                {
                    linhas[i] = linha;
                    existe = true;
                }
            }

            texto = string.Join("\n", linhas);
            if (!existe)
                texto = texto.TrimEnd('\n') + "\n" + linha + "\n";
        }

        return texto;
    }

    private static void AtivarTemplatesNoPlayerSettings()
    {
        UnityEngine.Object[] objetos = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset");
        if (objetos == null || objetos.Length == 0)
            return;

        var so = new SerializedObject(objetos[0]);
        bool mudou = false;
        foreach (string nome in new[] { "useCustomMainGradleTemplate", "useCustomGradlePropertiesTemplate" })
        {
            SerializedProperty prop = so.FindProperty(nome);
            if (prop != null && !prop.boolValue)
            {
                prop.boolValue = true;
                mudou = true;
            }
        }

        if (mudou)
            so.ApplyModifiedPropertiesWithoutUndo();
    }
}

/// <summary>Antes de gerar o APK, garante os templates Gradle do Cardboard.</summary>
public class PreBuildArenaRV : IPreprocessBuildWithReport
{
    public int callbackOrder => 0;

    public void OnPreprocessBuild(BuildReport report)
    {
        if (report.summary.platform == BuildTarget.Android)
            ConfiguracaoArenaRV.GarantirTemplatesGradle(true);
    }
}
