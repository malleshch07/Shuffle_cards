using System.Diagnostics;
using System.Reflection.Metadata.Ecma335;

namespace Shuffle_cards
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Deck objDeck = new Deck();

            objDeck.Shuffle();


            int players = 4;
            int cardsperPalyer = 5;

        var player= objDeck.Distribute(players, cardsperPalyer);


            for (int i = 0; i < player.Count; i++)
            {
                Console.WriteLine($"player {i + 1}");
                foreach (var item in player[i])
                {
                    Console.WriteLine($"=========== {item}");
                }
            }

        }
    }




    public class Deck
    {

        List<string> Cards;
        Random Rm;

        public Deck()
        {

            Cards = new List<string>();

            Rm = new Random();

            PrepareCards();
        }
        public void PrepareCards()
        {

            string[] type = { "HEARTS", "CLUB", "DIAMOND", "SPADE" };
            string[] cardNo = { "ACE", "TWO", "THREE", "FOUR", "FIVE", "SIX", "SEVEN", "EIGHT", "NINE", "TEN", "JACK", "QUEEN", "KING" };


            foreach (var item in type)
            {
                foreach (var card in cardNo)
                {
                    Cards.Add($"{item} of {card}");
                }
            }
        }

        public void Shuffle()

        {


            for (int i = Cards.Count - 1; i >0; i--)
            {


                string temp;
                temp = Cards[i];
               int j =  Rm.Next(i + 1);

                Cards[i] = Cards[j];

                Cards[j] = temp;
            }
        
        }

      public List<List<string>>   Distribute(int playerCount, int cardsperPalyer)
        {

            List<List<string>> players = new List<List<string>>();


            for (int i = 0; i < playerCount; i++)
            {
                players.Add( new List<string>());
            }


            int cardIndex = 0;
            for (int i = 0; i < cardsperPalyer; i++)
            {
                for (int j = 0; j < playerCount; j++)
                {
                    players[j].Add(Cards[cardIndex]);
                    cardIndex++;

                }
            }

            return players;
        
        }

    }
}
