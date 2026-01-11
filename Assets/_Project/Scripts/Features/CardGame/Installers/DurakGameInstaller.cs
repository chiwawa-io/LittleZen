using UnityEngine;
using Zenject;

public class DurakGameInstaller : MonoInstaller
{
    [Header("Settings")]
    [SerializeField] private CardAssetLibrary cardLibrary;
    [SerializeField] private DurakGameView view;
    [SerializeField] private DurakCardView cardPrefab; 
    [SerializeField] private DurakCardDropZone dropZone; 

    public override void InstallBindings()
    {
        Container.BindInstance(cardLibrary).AsSingle();

        Container.Bind<DurakLogic>().AsSingle();

        Container.BindInstance(view).AsSingle();
        Container.BindInstance(dropZone).AsSingle();

        Container.BindInstance(cardPrefab).AsSingle();

        Container.BindInterfacesAndSelfTo<DurakGamePresenter>().AsSingle();
    }
}