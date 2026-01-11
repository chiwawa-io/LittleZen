using UnityEngine;
using Zenject;

public class MathGameInstaller : MonoInstaller
{
    [SerializeField] private MathGameView _viewPrefab;
    [SerializeField] private Transform _canvasRoot;
    [SerializeField] private MathLevelConfig _config; 

    public override void InstallBindings()
    {
        Container.BindInstance(_config);

        Container.Bind<MathProblemGenerator>().AsSingle();

        Container.Bind<MathGameView>()
            .FromComponentInNewPrefab(_viewPrefab)
            .UnderTransform(_canvasRoot)
            .AsSingle();

        Container.BindInterfacesAndSelfTo<MathGamePresenter>().AsSingle();
    }
}