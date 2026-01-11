using Cysharp.Threading.Tasks;

public interface ISaveService
{
    UserData Load();
    UniTask SaveAsync(UserData data);
}

