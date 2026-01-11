using UnityEngine;
using Zenject;
using Cysharp.Threading.Tasks;

public class BootController : MonoBehaviour
{
    private ISceneLoaderService _sceneLoader;

    [Inject]
    public void Construct(ISceneLoaderService sceneLoader)
    {
        _sceneLoader = sceneLoader;
    }

    private void Start()
    {
        InitializeGame().Forget();
    }

    private async UniTaskVoid InitializeGame()
    {
        await UniTask.Delay(1000); 

        await _sceneLoader.LoadSceneAsync(1);
    }
}