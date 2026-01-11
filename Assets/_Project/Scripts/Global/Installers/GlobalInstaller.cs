using Zenject;
using UnityEngine;

public class GlobalInstaller : MonoInstaller
{
    [SerializeField] private GameObject _audioServicePrefab; 
    [SerializeField] private SceneTransitionOverlay _transitionOverlayPrefab; 

    public override void InstallBindings()
    {
        Container.Bind<ISaveService>().To<JsonSaveService>().AsSingle();

        Container.BindInterfacesAndSelfTo<UserProfileService>().AsSingle();

        Container.Bind<IAudioService>()
            .To<AudioService>()
            .FromComponentInNewPrefab(_audioServicePrefab)
            .AsSingle()
            .NonLazy();

        Container.BindInterfacesAndSelfTo<SceneLoaderService>()
            .AsSingle()
            .WithArguments(_transitionOverlayPrefab);
    }
}