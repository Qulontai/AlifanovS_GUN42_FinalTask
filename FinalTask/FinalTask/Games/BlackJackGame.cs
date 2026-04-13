using FinalTask.Cards;

namespace FinalTask.Games;

public class BlackJackGame : CasinoGameBase
{
    private readonly int _cardsCount;
    private readonly List<Card> _cards;
    private Queue<Card> Deck;

    public BlackJackGame(int cardsCount)
    {
        if (cardsCount < 4)
        {
            throw new ArgumentOutOfRangeException(nameof(cardsCount), "Blackjack needs at least four cards.");
        }

        _cardsCount = cardsCount;
        _cards = new List<Card>(_cardsCount);
        Deck = new Queue<Card>();

        FactoryMethod();
    }

    public override void PlayGame()
    {
        List<Card> playerCards = new() { DrawCard(), DrawCard() };
        List<Card> computerCards = new() { DrawCard(), DrawCard() };

        while (true)
        {
            int playerScore = CalculateScore(playerCards);
            int computerScore = CalculateScore(computerCards);

            if (playerScore == computerScore && playerScore < 21)
            {
                playerCards.Add(DrawCard());
                computerCards.Add(DrawCard());
                continue;
            }

            LastRoundDetails = BuildRoundSummary(playerCards, computerCards, playerScore, computerScore);
            PrintGameResult();

            if (playerScore <= 21 && (computerScore > 21 || computerScore < playerScore))
            {
                OnWinInvoke();
                return;
            }

            if (computerScore <= 21 && (playerScore > 21 || playerScore < computerScore))
            {
                OnLooseInvoke();
                return;
            }

            if (playerScore >= 21 && computerScore >= 21)
            {
                OnDrawInvoke();
                return;
            }
        }
    }

    protected override void FactoryMethod()
    {
        _cards.Clear();

        CardSuit[] suits = Enum.GetValues<CardSuit>();
        CardRank[] ranks = Enum.GetValues<CardRank>();

        int createdCards = 0;

        while (createdCards < _cardsCount)
        {
            foreach (CardSuit suit in suits)
            {
                foreach (CardRank rank in ranks)
                {
                    _cards.Add(new Card(suit, rank));
                    createdCards++;

                    if (createdCards >= _cardsCount)
                    {
                        break;
                    }
                }

                if (createdCards >= _cardsCount)
                {
                    break;
                }
            }
        }

        Shuffle();
    }

    private string BuildRoundSummary(
        IReadOnlyCollection<Card> playerCards,
        IReadOnlyCollection<Card> computerCards,
        int playerScore,
        int computerScore)
    {
        return string.Join(
            Environment.NewLine,
            "Blackjack round:",
            $"Player cards: {string.Join(", ", playerCards)}",
            $"Player score: {playerScore}",
            $"Computer cards: {string.Join(", ", computerCards)}",
            $"Computer score: {computerScore}");
    }

    private int CalculateScore(IEnumerable<Card> cards)
    {
        int score = 0;
        int aceCount = 0;

        foreach (Card card in cards)
        {
            switch (card.Rank)
            {
                case CardRank.Jack:
                case CardRank.Queen:
                case CardRank.King:
                case CardRank.Ten:
                    score += 10;
                    break;
                case CardRank.Ace:
                    score += 11;
                    aceCount++;
                    break;
                default:
                    score += (int)card.Rank;
                    break;
            }
        }

        while (score > 21 && aceCount > 0)
        {
            score -= 10;
            aceCount--;
        }

        return score;
    }

    private Card DrawCard()
    {
        if (Deck.Count == 0)
        {
            Shuffle();
        }

        return Deck.Dequeue();
    }

    private void Shuffle()
    {
        List<Card> shuffledCards = _cards
            .OrderBy(_ => Random.Shared.Next())
            .ToList();

        Deck = new Queue<Card>(shuffledCards);
    }
}
