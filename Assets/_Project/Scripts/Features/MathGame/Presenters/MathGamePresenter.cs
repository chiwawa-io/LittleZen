using Zenject;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class MathGamePresenter : IInitializable, System.IDisposable
{
    private readonly MathGameView _view;
    private readonly MathProblemGenerator _generator;
    private readonly MathLevelConfig _config;
    private readonly IUserProfileService _profile;
    private readonly IAudioService _audio;
    private readonly ISceneLoaderService _sceneLoader;

    private MathProblemGenerator.Problem _currentProblem;
    private bool _isAcceptingInput = true;
    private int _correctAnswersCount;

    public MathGamePresenter(
        MathGameView view,
        MathProblemGenerator generator,
        MathLevelConfig config,
        IUserProfileService profile,
        IAudioService audio,
        ISceneLoaderService sceneLoader)
    {
        _view = view;
        _generator = generator;
        _config = config;
        _profile = profile;
        _audio = audio;
        _sceneLoader = sceneLoader;
    }

    public void Initialize()
    {
        _audio.PlaySound(SoundType.Background_Game);
        
        _view.OnAnswerSubmitted += HandleSubmit;
        _view.OnQuitClicked += HandleQuit;
        
        HandleCounter();
        GenerateQuestion();
    }

    private void GenerateQuestion()
    {
        _isAcceptingInput = true;
        
        var randomSign = Random.Range(0, 3);

        switch (randomSign)
        {
            case 0:
                _currentProblem = _generator.GenerateAddition();
                break;
            case 1:
                _currentProblem = _generator.GenerateSubtraction();
                break;
            case 2:
                _currentProblem = _generator.GenerateMultiplication();
                break;
            case 3:
                _currentProblem = _generator.GenerateDivision();
                break;
            default:
                _currentProblem = _generator.GenerateAddition();
                break;
        }
        
        _view.ShowProblem(_currentProblem);
    }

    public void Dispose()
    {
        _view.OnAnswerSubmitted -= HandleSubmit;
        _view.OnQuitClicked -= HandleQuit;
    }

    private void HandleSubmit(string input)
    {
        if (!_isAcceptingInput) return;

        if (int.TryParse(input, out int result))
        {
            _isAcceptingInput = false; 

            if (result == _currentProblem.CorrectAnswer)
            {
                _audio.PlaySound(SoundType.UI_Success);
                _view.AnimateSuccess();
                _correctAnswersCount++;
                HandleCounter();
                
                GenerateQuestion();
            }
            else
            {
                _audio.PlaySound(SoundType.UI_Fail); 
                _view.AnimateError();
                
                _isAcceptingInput = true;
            }
        }
    }

    private void HandleCounter()
    {
        _view.ShowCounter(_correctAnswersCount,_config.TotalNumberOfQuestions);
        
        if (_correctAnswersCount == _config.TotalNumberOfQuestions)
        {
            _audio.PlaySound(SoundType.Game_Win);
            HandleQuit();
        }
    }

    private void HandleQuit()
    {
        _profile.SaveScore(GameType.MathGame, _correctAnswersCount*100);
        _sceneLoader.LoadSceneAsync("1.Menu").Forget();
    }
}