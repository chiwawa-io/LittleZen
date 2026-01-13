using System.Collections.Generic;
using System.Linq; 
using UnityEngine;
using Zenject;
using Cysharp.Threading.Tasks;

public class DurakGamePresenter : IInitializable, System.IDisposable
{
    private readonly DurakGameView _view;
    private readonly DurakLogic _logic; 
    private readonly DurakCardDropZone _dropZone;
    private readonly IAudioService _audioService;
    private readonly ISceneLoaderService _sceneLoader;
    private readonly IUserProfileService _profileService;
    private readonly CardAssetLibrary _library;
    private readonly DurakCardView _cardPrefab;
    private readonly DiContainer _container;

    private List<CardModel> _deck = new();
    private List<CardModel> _humanHand = new();
    private List<CardModel> _botHand = new(); 
    private List<CardModel> _tableCards = new();

    private Dictionary<CardModel, DurakCardView> _viewLookup = new();

    private CardSuit _trumpSuit;
    private CardModel _currentAttackCard;
    private bool _isHumanAttacking; 

    public DurakGamePresenter(
        DurakGameView view,
        DurakLogic logic,
        DurakCardDropZone dropZone,
        IAudioService audioService,
        IUserProfileService profileService,
        CardAssetLibrary library,
        DurakCardView cardPrefab,
        DiContainer container,
        ISceneLoaderService sceneLoader)
    {
        _view = view;
        _logic = logic;
        _dropZone = dropZone;
        _audioService = audioService;
        _profileService = profileService;
        _library = library;
        _cardPrefab = cardPrefab;
        _container = container;
        _sceneLoader = sceneLoader;
    }

    public void Initialize()
    {
        _audioService.PlaySound(SoundType.Background_Game);
        
        _view.OnQuitClicked += HandleQuit;
        _view.OnActionButtonClicked += HandleActionButtonClick;
        _dropZone.OnCardDrop += HandleDrop;
        StartGame();
    }

    public void Dispose()
    {
        _view.OnQuitClicked -= HandleQuit;
        _view.OnActionButtonClicked -= HandleActionButtonClick;
        _dropZone.OnCardDrop -= HandleDrop;
    }

    private void StartGame()
    {
        GenerateDeck();
        _trumpSuit = _deck.Last().Suit;
        
        var sprite = _library.GetSprite(_trumpSuit, _deck.Last().Rank);
        
        _view.SetTrump(_trumpSuit, sprite);   
        
        DealCardsTo(_humanHand, _view.HumanHandRoot, 6);
        DealCardsTo(_botHand, _view.BotLeftHandRoot, 6);

        _isHumanAttacking = true; 
        _view.UpdateStatus("Your Turn: Attack!");
        _view.AnimateTutorialButton();
    }

    private void GenerateDeck()
    {
        _deck.Clear();
        foreach (CardSuit s in System.Enum.GetValues(typeof(CardSuit)))
            foreach (CardRank r in System.Enum.GetValues(typeof(CardRank)))
                _deck.Add(new CardModel(s, r));
        
        _deck = _deck.OrderBy(x => Random.value).ToList();
    }

    private void DealCardsTo(List<CardModel> handList, Transform handRoot, int count)
    {
        for (int i = 0; i < count; i++)
        {
            if (_deck.Count == 0) return;

            var cardModel = _deck[0];
            _deck.RemoveAt(0);
            handList.Add(cardModel);

            var view = _container.InstantiatePrefabForComponent<DurakCardView>(_cardPrefab, handRoot);
            view.Init(cardModel, _library.GetSprite(cardModel.Suit, cardModel.Rank), _library.CardBack);
            
            _viewLookup.Add(cardModel, view);

            view.SetFaceUp(handList == _humanHand);
        }
    }

    private void HandleDrop(DurakCardView cardView)
{
    var droppedCard = cardView.Model;
    var isValid = false;

    if (!_isHumanAttacking)
    {
        _view.ToggleActionButton(true, "TAKE");
        bool sameSuit = droppedCard.Suit == _currentAttackCard.Suit && droppedCard.Rank > _currentAttackCard.Rank;
        bool trumped = droppedCard.Suit == _trumpSuit && _currentAttackCard.Suit != _trumpSuit;
        isValid = sameSuit || trumped;
        
        
    }
    else
    {
        if (_tableCards.Count == 0 || _tableCards.Any(u => u.Rank == droppedCard.Rank))
            isValid = true;
    }

    if (isValid)
    {
        _humanHand.Remove(droppedCard);
        _tableCards.Add(droppedCard);

        cardView.transform.SetParent(_dropZone.transform);
        cardView.GetComponent<CanvasGroup>().blocksRaycasts = false; 
        _audioService.PlaySound(SoundType.UI_Success);

        if (_deck.Count == 0 && _humanHand.Count == 0)
        {
             _audioService.PlaySound(SoundType.Game_Win);
            _view.UpdateStatus("YOU WIN!");
            _view.ToggleActionButton(false, "");
            _profileService.SaveScore(GameType.DurakGame, 100);
            AsyncQuit().Forget();
            return; 
        }
        
        

        if (_isHumanAttacking)
        {
            if (_isHumanAttacking) _view.ToggleActionButton(true, "DONE");
            _currentAttackCard = droppedCard;
            BotDefendTurn().Forget();
        }
        else
        {
            EndTurn(successfulDefense: true).Forget();
        }
    }
    else
    {
        cardView.ResetToHand();
        _audioService.PlaySound(SoundType.UI_Fail);
    }
}

    private async UniTaskVoid BotDefendTurn()
    {
        _view.UpdateStatus("Bot is thinking...");
        await UniTask.Delay(1000);

        var defenseCard = _logic.DefendAttack(_botHand,_trumpSuit, _currentAttackCard);

        if (defenseCard != null)
        {
            var botView = _viewLookup[defenseCard];

            _botHand.Remove(defenseCard);
            _tableCards.Add(defenseCard);

            botView.SetFaceUp(true); 
            botView.MoveTo(_dropZone.transform); 

            _audioService.PlaySound(SoundType.UI_Success);
            
            EndTurn(successfulDefense: true).Forget();
        }
        else
        {
            // Bot Fails
            _view.UpdateStatus("Bot takes the cards!");
            await BotTakeCards();
            EndTurn(successfulDefense: false).Forget();
        }
    }


    private async UniTask BotTakeCards()
    {
        await UniTask.Delay(500);

        foreach (var card in _tableCards)
        {
            _botHand.Add(card);
            
            if (_viewLookup.TryGetValue(card, out var view))
            {
                view.SetFaceUp(false); 
                view.MoveTo(_view.BotLeftHandRoot);
            }
        }
        _tableCards.Clear();
    }

    private async UniTask EndTurn(bool successfulDefense)
    {
        _view.ToggleActionButton(false, "");
        
        await UniTask.Delay(1000);

        if (successfulDefense)
        {
            foreach (var card in _tableCards)
            {
                if (_viewLookup.TryGetValue(card, out var view))
                {
                    _viewLookup.Remove(card); 
                    GameObject.Destroy(view.gameObject); 
                }
            }
            _tableCards.Clear();
            
            _isHumanAttacking = !_isHumanAttacking;
        }

        int cardsNeededHuman = 6 - _humanHand.Count;
        if (cardsNeededHuman > 0) DealCardsTo(_humanHand, _view.HumanHandRoot, cardsNeededHuman);

        int cardsNeededBot = 6 - _botHand.Count;
        if (cardsNeededBot > 0) DealCardsTo(_botHand, _view.BotLeftHandRoot, cardsNeededBot);


        if (_isHumanAttacking)
        {
            _view.UpdateStatus("Your Turn: Attack!");
        }
        else
        {
            _view.UpdateStatus("Bot is Attacking!");
            BotAttackTurn().Forget();
        }
    }

    private async UniTaskVoid BotAttackTurn()
    {
        await UniTask.Delay(1000);
        
        var attackCard = _logic.ChooseAttack(_botHand, _trumpSuit);
        if (attackCard != null)
        {
            var view = _viewLookup[attackCard];
            _botHand.Remove(attackCard);
            _tableCards.Add(attackCard);
            _currentAttackCard = attackCard;

            view.SetFaceUp(true);
            view.MoveTo(_dropZone.transform);
            
            _view.UpdateStatus("Defend yourself!");
            _view.ToggleActionButton(true, "TAKE");
            
            if (_deck.Count == 0 && _botHand.Count == 0)
            {
                _audioService.PlaySound(SoundType.Game_Lose);
                _view.UpdateStatus("You Lose!");
                _view.ToggleActionButton(false, "");
                _profileService.SaveScore(GameType.DurakGame, 0);
                AsyncQuit().Forget();
                return; 
            }
        }
        else
        {
            _isHumanAttacking = true;
            _view.UpdateStatus("Bot Passes. Your Turn.");
        }
    }
    
    private void HandleActionButtonClick()
    {
        if (!_isHumanAttacking)
        {
            HumanTakeCards().Forget();
        }
        else
        {
            EndTurn(successfulDefense: true).Forget();
        }
    }

    private async UniTask HumanTakeCards()
    {
        _view.UpdateStatus("You took the cards!");
        _view.ToggleActionButton(false, ""); 

        await UniTask.Delay(500);

        foreach (var card in _tableCards)
        {
            _humanHand.Add(card);

            if (_viewLookup.TryGetValue(card, out var view))
            {
                view.SetFaceUp(true); 
                view.GetComponent<CanvasGroup>().blocksRaycasts = true; 
            
                view.MoveTo(_view.HumanHandRoot);
            }
        }
        _tableCards.Clear();

        EndTurn(successfulDefense: false).Forget();
    }

    private async UniTask AsyncQuit()
    {
        await UniTask.Delay(500);
        _audioService.PlaySound(SoundType.UI_Click);
        _sceneLoader.LoadSceneAsync("1.Menu").Forget();
    }

    private void HandleQuit()
    {
        _audioService.PlaySound(SoundType.UI_Click);
        _sceneLoader.LoadSceneAsync("1.Menu").Forget();
    }
}