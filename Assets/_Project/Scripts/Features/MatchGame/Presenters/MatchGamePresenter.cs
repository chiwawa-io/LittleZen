using Zenject;
using Cysharp.Threading.Tasks;

public class MatchGamePresenter : IInitializable, System.IDisposable
{
    private readonly MatchGameView _view;
    private readonly MatchBoardGenerator _generator;
    private readonly MatchGameConfig _config;
    private readonly IAudioService _audio;
    private readonly IUserProfileService _profile;
    private readonly ISceneLoaderService _sceneLoader;

    private MatchCardView _firstSelection;
    private bool _isProcessing;
    private int _matchesFound;
    private int _totalPairs;

    public MatchGamePresenter(
        MatchGameView view,
        MatchBoardGenerator generator,
        MatchGameConfig config,
        IAudioService audio,
        IUserProfileService profile,
        ISceneLoaderService sceneLoader)
    {
        _view = view;
        _generator = generator;
        _config = config;
        _audio = audio;
        _profile = profile;
        _sceneLoader = sceneLoader;
    }

    public void Initialize()
    {
        _audio.PlaySound(SoundType.Background_Game);
        
        _view.OnCardClicked += HandleCardClick;
        _view.OnQuitClicked += HandleQuit;

        StartGame();
    }

    public void Dispose()
    {
        _view.OnCardClicked -= HandleCardClick;
        _view.OnQuitClicked -= HandleQuit;
    }

    private void StartGame()
    {
        _matchesFound = 0;
        _totalPairs = (_config.Rows * _config.Columns) / 2;
        
        var deck = _generator.GenerateBoard();
        _view.SetupBoard(deck, _config.Rows, _config.Columns, _config.CardBackImage);
    }

    private void HandleCardClick(MatchCardView card)
    {
        if (_isProcessing) return;
        if (card == _firstSelection) return; 

        _audio.PlaySound(SoundType.UI_Click);
        card.FlipOpen();

        if (_firstSelection == null)
        {
            _firstSelection = card;
        }
        else
        {
            CheckMatch(card).Forget();
        }
    }

    private async UniTaskVoid CheckMatch(MatchCardView secondCard)
    {
        _isProcessing = true; 

        if (_firstSelection.GetTypeId() == secondCard.GetTypeId())
        {
            _matchesFound++;
            _audio.PlaySound(SoundType.UI_Success);
            
            _firstSelection.SetMatched();
            secondCard.SetMatched();
            
            _firstSelection = null;
            _isProcessing = false;

            if (_matchesFound >= _totalPairs)
            {
                await UniTask.Delay(1000);
                EndGame();
            }
        }
        else
        {
            _audio.PlaySound(SoundType.UI_Fail);
            
            await UniTask.Delay(1000);
            
            _firstSelection.FlipClosed();
            secondCard.FlipClosed();
            
            _firstSelection = null;
            _isProcessing = false;
        }
    }

    private void EndGame()
    {
        _audio.PlaySound(SoundType.Game_Win);
        _profile.SaveScore(GameType.MatchGame, 100); 
        HandleQuit();
    }

    private void HandleQuit()
    {
        _sceneLoader.LoadSceneAsync("1.Menu").Forget();
    }
}