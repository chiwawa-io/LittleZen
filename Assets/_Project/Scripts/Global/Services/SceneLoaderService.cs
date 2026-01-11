using UnityEngine.SceneManagement;
using Cysharp.Threading.Tasks;
using Zenject;

public class SceneLoaderService : ISceneLoaderService, IInitializable
{
    private readonly SceneTransitionOverlay _overlayPrefab;
    private readonly DiContainer _container; 
    
    private SceneTransitionOverlay _currentOverlay;

    public SceneLoaderService(SceneTransitionOverlay overlayPrefab, DiContainer container)
    {
        _overlayPrefab = overlayPrefab;
        _container = container;
    }

    public void Initialize()
    {
        _currentOverlay = _container.InstantiatePrefabForComponent<SceneTransitionOverlay>(_overlayPrefab);
    }

    public async UniTask LoadSceneAsync(string sceneName)
    {
        await _currentOverlay.FadeInAsync(0.5f);

        await SceneManager.LoadSceneAsync(sceneName).ToUniTask();

        await UniTask.Delay(500); 

        await _currentOverlay.FadeOutAsync(0.5f);
    }

    public async UniTask LoadSceneAsync(int sceneIndex)
    {
        await _currentOverlay.FadeInAsync(0.5f);
        await SceneManager.LoadSceneAsync(sceneIndex).ToUniTask();
        await UniTask.Delay(500); 
        await _currentOverlay.FadeOutAsync(0.5f);
    }
}