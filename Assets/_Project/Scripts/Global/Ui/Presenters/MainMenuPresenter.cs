using System;
using UnityEngine;
using Zenject;
using Cysharp.Threading.Tasks;

public class MainMenuPresenter : IInitializable, IDisposable
{
    private readonly MainMenuView _view;
    private readonly ISceneLoaderService _sceneLoader;
    private readonly IUserProfileService _profileService;
    private readonly IAudioService _audioService;
    private readonly GameResultView _gameResultView;

    public MainMenuPresenter(
        MainMenuView view,
        ISceneLoaderService sceneLoader,
        IUserProfileService profileService,
        IAudioService audioService,
        GameResultView gameResultView)
    {
        _view = view;
        _sceneLoader = sceneLoader;
        _profileService = profileService;
        _audioService = audioService;
        _gameResultView = gameResultView;
    }

    public void Initialize() 
    {
        _view.OnMathGameClicked += HandleMathGame;
        _view.OnMatchGameClicked += HandleMatchGame;
        _view.OnDurakGameClicked += HandleDurakGame;
        _view.OnEditUsernameClicked += HandleEditUsername;
        _view.OnResultsClicked += HandleResultsPanel;
        _view.OnQuitClicked += HandleQuit;
        _view.OnNameChanged += HandleNameChange;

        var savedName = _profileService.CurrentUserName;
        _view.UpdateNameDisplay(savedName);

        _audioService.PlaySound(SoundType.Background_Menu);
    }

    public void Dispose() 
    {
        _view.OnMathGameClicked -= HandleMathGame;
        _view.OnMatchGameClicked -= HandleMatchGame;
        _view.OnQuitClicked -= HandleQuit;
        _view.OnNameChanged -= HandleNameChange;
    }

    private void HandleMathGame()
    {
        _audioService.PlaySound(SoundType.UI_Click);
        _sceneLoader.LoadSceneAsync("2.MathGame").Forget();
    }

    private void HandleMatchGame()
    {
        _audioService.PlaySound(SoundType.UI_Click);
        _sceneLoader.LoadSceneAsync("3.MatchGame").Forget();
    }

    private void HandleDurakGame()
    {
        _audioService.PlaySound(SoundType.UI_Click);
        _sceneLoader.LoadSceneAsync("4.DurakGame").Forget();
    }

    private void HandleEditUsername()
    {
        _audioService.PlaySound(SoundType.UI_Click);
    }

    private void HandleResultsPanel()
    {
        var lastGame = _profileService.GetLastGameType();
        var score = _profileService.GetHighScore(lastGame);
        
        _gameResultView.Show(lastGame, score);
    }

    private void HandleNameChange(string newName)
    {
        if(!string.IsNullOrEmpty(newName))
        {
            _profileService.CurrentUserName = newName; 
            _view.UpdateNameDisplay(newName);
            _audioService.PlaySound(SoundType.UI_Success);
        }
    }

    private void HandleQuit()
    {
        _audioService.PlaySound(SoundType.UI_Click);
        Application.Quit();
    }
}