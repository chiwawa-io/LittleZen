using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System;

public class MatchGameView : MonoBehaviour
{
    [SerializeField] private GridLayoutGroup grid;
    [SerializeField] private MatchCardView cardPrefab; 
    [SerializeField] private Button quitButton;

    public event Action<MatchCardView> OnCardClicked;
    public event Action OnQuitClicked;

    private List<MatchCardView> spawnedCards = new List<MatchCardView>();

    private void Start()
    {
        quitButton.onClick.AddListener(() => OnQuitClicked?.Invoke());
    }

    public void SetupBoard(List<MatchBoardGenerator.CardData> deck, int rows, int cols, Sprite backImg)
    {
        foreach(var c in spawnedCards) Destroy(c.gameObject);
        spawnedCards.Clear();

        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = cols;

        for (int i = 0; i < deck.Count; i++)
        {
            var card = Instantiate(cardPrefab, grid.transform);
            card.Setup(i, deck[i].TypeId, deck[i].Icon, backImg);
            
            card.OnCardClicked += (c) => OnCardClicked?.Invoke(c);
            
            spawnedCards.Add(card);
        }
    }

    private void OnDisable()
    {
        quitButton.onClick.RemoveAllListeners();
    }
}