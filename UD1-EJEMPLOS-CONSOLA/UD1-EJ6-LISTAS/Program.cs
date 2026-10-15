using System;
using System.Collections.Generic;

namespace UD1_EJ6_LISTAS
{
    internal class Program
    {

        static List<Card> ListCard = new List<Card>();
        static void Main(string[] args)
        {
            //VAMOS A CREAR UN CROMO Y LO VAMOS A AÑADIR A LA LISTA
            Card card1 = new Card(10, "Messi", Card.CategoryCard.Oro);
            ListCard.Add(card1);
            ListCard.Add(new Card(7, "Cristiano Ronaldo", Card.CategoryCard.Bronce));

            //MOSTRALOS POR PANTALLA
            Console.ForegroundColor = ConsoleColor.Blue;
            CheckListCard();

            //VAMOS A REALIZAR OTRAS OPERACIONES
            List<Card> AuxList = new List<Card>() { new Card(67, "Ferran", Card.CategoryCard.Bronce), new Card(11, "Neymar", Card.CategoryCard.Oro) };

            ListCard.Remove(card1);
            ListCard.AddRange(AuxList);

            Console.ForegroundColor = ConsoleColor.Red;
            CheckListCard();

            Console.ResetColor();

        }

        private static void CheckListCard()
        {
            foreach (Card card in ListCard)
            {
                Console.WriteLine($"Número: {card.NumberCard}, Nombre: {card.NameCard}, Categoría: {card.MyCategoryCard}");
            }

        }
    }
}
