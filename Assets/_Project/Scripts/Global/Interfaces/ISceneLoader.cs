using Cysharp.Threading.Tasks;

public interface ISceneLoaderService
{
    UniTask LoadSceneAsync(string sceneName);
    UniTask LoadSceneAsync(int sceneIndex);
}