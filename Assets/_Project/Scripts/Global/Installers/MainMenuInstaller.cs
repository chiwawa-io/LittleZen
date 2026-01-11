using UnityEngine;
using Zenject;

public class MainMenuInstaller : MonoInstaller
{
    [SerializeField] private MainMenuView _mainMenuView;
    [SerializeField] private GameResultView _gameResultView;
    [SerializeField] private Transform _canvasRoot;

    public override void InstallBindings()
    {
        Container.Bind<MainMenuView>()
            .FromComponentInNewPrefab(_mainMenuView)
            .UnderTransform(_canvasRoot)
            .AsSingle();

        Container.BindInterfacesAndSelfTo<MainMenuPresenter>().AsSingle().NonLazy();
        
        Container.Bind<GameResultView>().
            FromComponentInNewPrefab(_gameResultView)
            .UnderTransform(_canvasRoot)
            .AsSingle();
    }
}
