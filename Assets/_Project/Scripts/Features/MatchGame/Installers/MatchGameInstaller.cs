using UnityEngine;
using Zenject;

public class MatchGameInstaller : MonoInstaller
{
    [SerializeField] private MatchGameView viewPrefab;
    [SerializeField] private MatchGameConfig config;
    [SerializeField] private Transform canvasRoot;

    public override void InstallBindings()
    {
        Container.BindInstance(config);
        Container.Bind<MatchBoardGenerator>().AsSingle();
        
        Container.Bind<MatchGameView>()
            .FromComponentInNewPrefab(viewPrefab)
            .UnderTransform(canvasRoot)
            .AsSingle();

        Container.BindInterfacesAndSelfTo<MatchGamePresenter>().AsSingle();
    }
}