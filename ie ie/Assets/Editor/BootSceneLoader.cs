#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class BootSceneLoaderHelper : MonoBehaviour
{
    private static BootSceneLoaderHelper instance;
    private string originalSceneName;
    private bool bootSceneLoaded = false;
    private bool originalSceneLoaded = false;
    private int frameCounter = 0;

    private void Start()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            StartCoroutine(LoadScenesProcess());
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private IEnumerator LoadScenesProcess()
    {
        // Wait for Boot scene to be fully loaded
        yield return new WaitForSeconds(0.1f);

        // Load the original scene additively
        if (!string.IsNullOrEmpty(originalSceneName) && originalSceneName != "Boot")
        {
            SceneManager.LoadScene(originalSceneName, LoadSceneMode.Additive);
            originalSceneLoaded = true;
            yield return new WaitForSeconds(0.1f);
        }

        // Unload Boot scene
        Scene bootScene = SceneManager.GetSceneByName("Boot");
        if (bootScene.isLoaded)
        {
            SceneManager.UnloadSceneAsync("Boot");
        }

        Destroy(gameObject);
    }

    public void SetOriginalSceneName(string sceneName)
    {
        originalSceneName = sceneName;
    }
}

[InitializeOnLoad]
public class BootSceneLoader
{
    static BootSceneLoader()
    {
        EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
    }

    private static void OnPlayModeStateChanged(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.EnteredPlayMode)
        {
            EditorApplication.update += LoadBootSceneOnEnterPlayMode;
        }
    }

    private static void LoadBootSceneOnEnterPlayMode()
    {
        EditorApplication.update -= LoadBootSceneOnEnterPlayMode;

        // Get the currently active scene
        Scene activeScene = SceneManager.GetActiveScene();
        string originalSceneName = activeScene.name;

        // Load Boot scene additively
        SceneManager.LoadScene("Boot", LoadSceneMode.Additive);

        // Create a helper object to manage the scene loading sequence
        GameObject helperObject = new GameObject("BootSceneLoaderHelper");
        BootSceneLoaderHelper helper = helperObject.AddComponent<BootSceneLoaderHelper>();
        helper.SetOriginalSceneName(originalSceneName);
    }
}
#endif


