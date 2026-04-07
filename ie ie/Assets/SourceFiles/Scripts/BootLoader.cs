using UnityEngine;
using UnityEngine.SceneManagement;

// Este código garante que, ao apertar Play no Editor, a cena "Boot"
// seja carregada de forma aditiva antes da cena que estava aberta,
// e depois seja descarregada. NÃO usa UnityEditor namespace.
// Não requer alterações em nenhuma cena.
static class BootLoader
{
    // Será executado antes do carregamento da cena inicial quando o Play for pressionado
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void OnBeforeSceneLoad()
    {
        // Executar apenas dentro do Editor (não afeta builds)
        if (!Application.isEditor)
            return;

        // Começa a carregar a cena Boot de forma aditiva
        AsyncOperation bootOp = null;
        try
        {
            bootOp = SceneManager.LoadSceneAsync("Boot", LoadSceneMode.Additive);
        }
        catch
        {
            // Se não existir cena chamada "Boot" nas configurações, apenas aborta silenciosamente
            return;
        }

        bool bootLoaded = false;
        bool pendingUnload = false;

        if (bootOp != null)
        {
            bootOp.completed += _ =>
            {
                bootLoaded = true;
                if (pendingUnload)
                {
                    UnloadBoot();
                }
            };
        }

        // Registrar callback para detectar quando a cena inicial (ou qualquer outra cena não-Boot)
        // for carregada pelo ciclo normal do Play no Editor.
        SceneManager.sceneLoaded += OnSceneLoaded;

        void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            // Ignora notificações enquanto não estiver em play
            if (!Application.isPlaying)
                return;

            // Ignora o próprio Boot
            if (scene.name == "Boot")
                return;

            // Se a Boot já terminou de carregar, descarrega-a agora.
            if (bootLoaded)
            {
                SceneManager.sceneLoaded -= OnSceneLoaded;
                UnloadBoot();
            }
            else
            {
                // Caso a cena inicial seja carregada antes da Boot terminar, marca para descarregar
                // assim que a Boot terminar de carregar.
                pendingUnload = true;
            }
        }

        void UnloadBoot()
        {
            // Tenta descarregar por nome; se não for válido, busca a cena e descarrega.
            var bootScene = SceneManager.GetSceneByName("Boot");
            if (bootScene.IsValid())
            {
                SceneManager.UnloadSceneAsync(bootScene);
            }
            else
            {
                // Tenta descarregar por string caso GetSceneByName não encontre
                SceneManager.UnloadSceneAsync("Boot");
            }
        }
    }
}

