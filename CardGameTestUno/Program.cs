using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;

namespace UnoOOP
{
    // --- ENUMS ---
    enum CardColor { Red, Blue, Green, Yellow, Wild }

    enum CardValue
    {
        Num0 = 0, Num1 = 1, Num2 = 2, Num3 = 3, Num4 = 4,
        Num5 = 5, Num6 = 6, Num7 = 7, Num8 = 8, Num9 = 9,
        Skip = 20, Reverse = 21, DrawTwo = 22, Wild = 50, WildDrawFour = 51
    }

    // --- CLASS CARD ---
    class Card
    {
        public CardColor Color { get; }
        public CardValue Value { get; }

        public Card(CardColor color, CardValue value)
        {
            Color = color;
            Value = value;
        }

        /// <summary>
        /// Перевіряє, чи можна зіграти цю карту
        /// </summary>
        public bool IsPlayable(Card top, CardColor activeColor)
        {
            // Карти Wild завжди можна грати
            if (Color == CardColor.Wild) return true;

            // Збіг активного кольору АБО збіг значення
            if (Color == activeColor || Value == top.Value) return true;

            return false;
        }

        public void PrintColored()
        {
            ConsoleColor old = Console.ForegroundColor;

            // Встановлюємо колір для виведення
            if (Color == CardColor.Red) Console.ForegroundColor = ConsoleColor.Red;
            else if (Color == CardColor.Blue) Console.ForegroundColor = ConsoleColor.Blue;
            else if (Color == CardColor.Green) Console.ForegroundColor = ConsoleColor.Green;
            else if (Color == CardColor.Yellow) Console.ForegroundColor = ConsoleColor.Yellow;
            else Console.ForegroundColor = ConsoleColor.Magenta; // Для Wild карт

            if ((int)Value >= 0 && (int)Value <= 9)
                Console.Write($"[{Color} {(int)Value}]");
            else if (Color == CardColor.Wild)
                Console.Write($"[{Value}]");
            else
                Console.Write($"[{Color} {Value}]");

            Console.ForegroundColor = old;
        }

        public override string ToString()
        {
            if ((int)Value >= 0 && (int)Value <= 9) return $"{Color} {(int)Value}";
            if (Color == CardColor.Wild) return Value.ToString();
            return $"{Color} {Value}";
        }
    }

    // --- CLASS DECK ---
    class Deck
    {
        private Stack<Card> cards;
        private static Random rand = new Random();

        public Deck()
        {
            cards = new Stack<Card>();
            InitializeDeck();
        }

        private void InitializeDeck()
        {
            List<Card> list = new List<Card>();

            foreach (CardColor color in Enum.GetValues(typeof(CardColor)))
            {
                if (color == CardColor.Wild) continue;

                // 0 (1 шт)
                list.Add(new Card(color, CardValue.Num0));

                for (int i = 1; i <= 9; i++)
                {
                    // 1-9 (по 2 шт)
                    list.Add(new Card(color, (CardValue)i));
                    list.Add(new Card(color, (CardValue)i));
                }

                // Карти дії (по 2 шт)
                list.Add(new Card(color, CardValue.Skip));
                list.Add(new Card(color, CardValue.Skip));
                list.Add(new Card(color, CardValue.Reverse));
                list.Add(new Card(color, CardValue.Reverse));
                list.Add(new Card(color, CardValue.DrawTwo));
                list.Add(new Card(color, CardValue.DrawTwo));
            }

            // Wild карти (по 4 шт)
            for (int i = 0; i < 4; i++)
            {
                list.Add(new Card(CardColor.Wild, CardValue.Wild));
                list.Add(new Card(CardColor.Wild, CardValue.WildDrawFour));
            }

            Shuffle(list);
            cards = new Stack<Card>(list);
        }

        public void Shuffle(List<Card> list)
        {
            // Алгоритм Фішера-Єйтса (Fisher-Yates shuffle)
            int n = list.Count;
            while (n > 1)
            {
                n--;
                int k = rand.Next(n + 1);
                Card value = list[k];
                list[k] = list[n];
                list[n] = value;
            }
        }

        public Card Draw()
        {
            if (cards.Count > 0) return cards.Pop();
            return null;
        }

        public int Count { get { return cards.Count; } }

        public void RefillFrom(List<Card> discard)
        {
            // Беремо всі карти зі скинутих, topCard має залишатися на столі
            List<Card> cardsToShuffle = new List<Card>(discard);
            discard.Clear();
            Shuffle(cardsToShuffle);
            cards = new Stack<Card>(cardsToShuffle);
            Console.WriteLine("♻️ Колода вичерпана. Перемішуємо скинуті карти.");
        }

        // --- ДОДАНО для коректної обробки Wild-карти на старті ---
        public List<Card> GetAllCardsAndClear()
        {
            List<Card> allCards = cards.ToList();
            cards.Clear();
            return allCards;
        }

        public void ReplaceAndShuffle(List<Card> newCards)
        {
            Shuffle(newCards);
            cards = new Stack<Card>(newCards);
        }
        // ---------------------------------------------------------
    }

    // --- CLASS PLAYER ---
    class Player
    {
        public string Name { get; }
        public bool IsHuman { get; }
        public List<Card> Hand { get; private set; }

        public Player(string name, bool human)
        {
            Name = name;
            IsHuman = human;
            Hand = new List<Card>();
        }

        public void Draw(Deck deck, int count, List<Card> discard, bool forceShow = true)
        {
            for (int i = 0; i < count; i++)
            {
                if (deck.Count == 0)
                {
                    if (discard.Count > 0)
                    {
                        deck.RefillFrom(discard);
                    }
                    else
                    {
                        Console.WriteLine("⚠️ Немає карт для взяття.");
                        return;
                    }
                }

                Card card = deck.Draw();
                if (card != null)
                {
                    Hand.Add(card);
                    if (forceShow)
                    {
                        Console.Write($"{Name} взяв карту");
                        if (IsHuman)
                        {
                            Console.Write(": ");
                            card.PrintColored();
                        }
                        Console.WriteLine();
                    }
                }
            }

            if (Hand.Count == 1 && forceShow)
            {
                Console.WriteLine($"!!! {Name} кричить: UNO! !!!");
            }
        }

        // Допоміжний метод для бота
        public CardColor GetMostCommonColor()
        {
            // Групуємо карти за кольором (виключаючи Wild)
            var colorCounts = Hand
                .Where(c => c.Color != CardColor.Wild)
                .GroupBy(c => c.Color)
                .Select(g => new { Color = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .FirstOrDefault();

            if (colorCounts != null)
            {
                return colorCounts.Color;
            }

            // Якщо тільки Wild карти, обираємо випадковий колір
            return (CardColor)new Random().Next(0, 4);
        }
    }

    // --- CLASS GAME ---
    class Game
    {
        private Deck deck;
        private List<Card> discard;
        private Player human;
        private Player bot;
        private Card topCard;
        private CardColor activeColor;
        private bool skipTurn;
        private Player currentPlayer; // Явна змінна для поточного гравця

        public Game()
        {
            deck = new Deck();
            discard = new List<Card>();
            human = new Player("Ви", true);
            bot = new Player("Комп’ютер", false);
        }

        public void Start()
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;
            Console.Clear();
            Console.WriteLine("🎮 Початок гри UNO!");

            human.Draw(deck, 7, discard, false);
            bot.Draw(deck, 7, discard, false);

            // Визначаємо першу карту
            Card firstCard = deck.Draw();

            // Виправлено: якщо перша карта Wild, повертаємо її у колоду, перемішуємо та беремо нову
            while (firstCard.Color == CardColor.Wild)
            {
                Console.WriteLine("Перша карта — Wild. Перемішуємо назад та беремо нову.");

                // 1. Беремо всі карти, що залишилися в колоді
                List<Card> cardsToReShuffle = deck.GetAllCardsAndClear();

                // 2. Додаємо назад Wild-карту
                cardsToReShuffle.Add(firstCard);

                // 3. Замінюємо та перемішуємо колоду
                deck.ReplaceAndShuffle(cardsToReShuffle);

                firstCard = deck.Draw();
            }
            topCard = firstCard;
            activeColor = topCard.Color;

            Console.Write("\nUNO почалась! Верхня карта: ");
            topCard.PrintColored();
            Console.WriteLine($" | Активний колір: {activeColor}");

            // Визначаємо хто ходить перший (нехай завжди людина)
            currentPlayer = human;

            while (true)
            {
                if (human.Hand.Count == 0) { Console.WriteLine("\n*** 🎉 Ви виграли! ***"); break; }
                if (bot.Hand.Count == 0) { Console.WriteLine("\n*** 🤖 Комп’ютер виграв! ***"); break; }

                if (skipTurn)
                {
                    Console.WriteLine($"\n--- ХІД {currentPlayer.Name} ПРОПУЩЕНО ---");
                    skipTurn = false;
                    currentPlayer = NextPlayer(currentPlayer);
                    continue; // Починаємо наступний цикл з новим гравцем
                }

                if (currentPlayer.IsHuman) HumanTurn();
                else BotTurn();

                // Якщо гравець зіграв, переходимо до наступного (якщо не було ефектів)
                currentPlayer = NextPlayer(currentPlayer);
            }
        }

        private Player NextPlayer(Player p) => p == human ? bot : human;

        private void HumanTurn()
        {
            while (true)
            {
                Console.WriteLine("\n--- ВАШ ХІД ---");
                Console.Write("Верхня карта: ");
                topCard.PrintColored();
                Console.WriteLine($" | Активний колір: {activeColor}");
                Console.WriteLine($"Карт у комп’ютера: {bot.Hand.Count}");

                Console.WriteLine("Ваші карти:");
                // Сортування для кращого відображення
                var sortedHand = currentPlayer.Hand
                    .OrderBy(c => c.Color)
                    .ThenBy(c => (int)c.Value)
                    .ToList();

                for (int i = 0; i < sortedHand.Count; i++)
                {
                    Console.Write($"{i + 1}: ");
                    sortedHand[i].PrintColored();
                    if (sortedHand[i].IsPlayable(topCard, activeColor))
                    {
                        Console.Write(" (✅)");
                    }
                    Console.WriteLine();
                }

                Console.Write($"\nВиберіть карту (1-{sortedHand.Count}) або 0 — взяти карту: ");

                int choice;
                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("❌ Будь ласка, введіть коректний номер.");
                    continue;
                }

                if (choice == 0)
                {
                    Console.WriteLine("Ви вирішили взяти карту.");
                    currentPlayer.Draw(deck, 1, discard, true);

                    Card drawnCard = currentPlayer.Hand.LastOrDefault();
                    if (drawnCard != null && drawnCard.IsPlayable(topCard, activeColor))
                    {
                        bool isValid = false;
                        while (!isValid)
                        {
                            Console.Write("Хочете зіграти щойно взяту карту? (y/n): ");
                            string response = Console.ReadLine().Trim().ToLower();

                            if (response == "y")
                            {
                                PlayCard(currentPlayer, bot, drawnCard, true);
                                isValid = true;
                            }
                            else if (response == "n")
                            {
                                Console.WriteLine("Добре, хід завершено.");
                                isValid = true;
                            }
                            else
                            {
                                Console.WriteLine("Будь ласка, введіть 'y' (так) або 'n' (ні).");
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine("Хід завершено.");
                    }
                    break;
                }

                if (choice < 1 || choice > sortedHand.Count)
                {
                    Console.WriteLine($"❌ Невірний номер. Введіть число від 1 до {sortedHand.Count} або 0.");
                    continue;
                }

                Card card = sortedHand[choice - 1]; // Беремо карту з відсортованого списку

                if (!card.IsPlayable(topCard, activeColor))
                {
                    Console.WriteLine("❌ Цю карту не можна зіграти за поточними правилами. Спробуйте іншу карту або візьміть (0).");
                    continue;
                }

                PlayCard(currentPlayer, bot, card, true);
                break;
            }
        }

        // --- Логіка пріоритетів для бота ---
        private int GetCardPriority(Card card, Player bot, Card top)
        {
            // Пріоритет 5: Wild Draw Four - завжди добре
            if (card.Value == CardValue.WildDrawFour) return 5;

            // Пріоритет 4: Draw Two, Skip, Reverse (карти дії) - щоб вплинути на опонента
            if (card.Value == CardValue.DrawTwo || card.Value == CardValue.Skip || card.Value == CardValue.Reverse)
                return 4;

            // Пріоритет 3: Wild (якщо немає інших карт або це єдиний варіант)
            if (card.Value == CardValue.Wild)
            {
                // Перевіряємо, чи є інші грабельні карти (крім Wild)
                if (bot.Hand.Any(c => c.IsPlayable(top, activeColor) && c.Color != CardColor.Wild))
                {
                    return 1; // Зберігаємо на "чорний день"
                }
                return 3; // Якщо це єдиний варіант
            }

            // Пріоритет 2: Числові карти, що відповідають активному кольору
            if ((int)card.Value >= 0 && (int)card.Value <= 9 && card.Color == activeColor)
                return 2;

            // Пріоритет 1: Карти, що відповідають значенню (для зміни кольору)
            if ((int)card.Value >= 0 && (int)card.Value <= 9 && card.Value == top.Value)
                return 1;

            return 0;
        }

        private void BotTurn()
        {
            Console.WriteLine("\n--- ХІД КОМП’ЮТЕРА ---");
            Thread.Sleep(700);

            // 1. Фільтруємо всі карти, які можна зіграти
            var playableCards = bot.Hand
                .Where(c => c.IsPlayable(topCard, activeColor))
                .ToList();

            // 2. Сортуємо за пріоритетом
            Card cardToPlay = playableCards
                .OrderByDescending(c => GetCardPriority(c, bot, topCard))
                .FirstOrDefault();

            if (cardToPlay == null)
            {
                // Немає придатних карт, беремо
                Console.WriteLine("Комп’ютер взяв карту.");
                bot.Draw(deck, 1, discard, false);

                // Перевіряємо, чи можна зіграти взяту карту
                Card drawnCard = bot.Hand.Last();
                if (drawnCard.IsPlayable(topCard, activeColor))
                {
                    Console.Write("Комп’ютер зіграв взяту карту: ");
                    drawnCard.PrintColored();
                    Console.WriteLine();
                    PlayCard(bot, human, drawnCard, false);
                }
                else
                {
                    Console.WriteLine("Комп’ютер не може зіграти взяту карту і пропускає хід.");
                }

                // Пауза для читабельності
                Thread.Sleep(500);
                return; // Хід завершено
            }

            PlayCard(bot, human, cardToPlay, false);
            Thread.Sleep(500);
        }

        private void PlayCard(Player from, Player to, Card card, bool show)
        {
            // Скидаємо стару topCard (якщо це не перша карта в грі)
            if (topCard != null)
            {
                discard.Add(topCard);
            }

            // Нова карта стає topCard
            topCard = card;
            from.Hand.Remove(card);

            if (show)
            {
                Console.Write("Ви зіграли: ");
                card.PrintColored();
                Console.WriteLine();
            }
            else
            {
                Console.Write("Комп’ютер зіграв: ");
                card.PrintColored();
                Console.WriteLine();
            }

            // Оновлення активного кольору та застосування ефектів
            if (card.Color == CardColor.Wild)
            {
                activeColor = ChooseColor(from.IsHuman, from);
                Console.WriteLine($"Новий активний колір: {activeColor}");
            }
            else
            {
                activeColor = card.Color;
            }

            // Карти дії
            if (card.Value == CardValue.Skip || card.Value == CardValue.Reverse)
            {
                skipTurn = true;
                Console.WriteLine($"Ефект: Хід {to.Name} пропущено.");
            }

            if (card.Value == CardValue.DrawTwo)
            {
                Console.WriteLine($"Ефект: {to.Name} бере 2 карти.");
                to.Draw(deck, 2, discard, true);
                skipTurn = true;
            }

            if (card.Value == CardValue.WildDrawFour)
            {
                Console.WriteLine($"Ефект: {to.Name} бере 4 карти.");
                to.Draw(deck, 4, discard, true);
                skipTurn = true;
            }

            if (from.Hand.Count == 1)
                Console.WriteLine($"!!! {from.Name} кричить: UNO! !!!");
        }

        private CardColor ChooseColor(bool human, Player player)
        {
            if (!human)
            {
                // Бот обирає найбільш вигідний для нього колір
                CardColor chosenColor = player.GetMostCommonColor();
                Console.WriteLine($"Комп'ютер обрав колір: {chosenColor}");
                return chosenColor;
            }

            Console.WriteLine("Оберіть новий колір: 1-Red 2-Blue 3-Green 4-Yellow");
            int c;
            while (!int.TryParse(Console.ReadLine(), out c) || c < 1 || c > 4)
            {
                Console.WriteLine("Будь ласка, введіть число від 1 до 4:");
            }
            return (CardColor)(c - 1);
        }
    }

    // --- CLASS MENU ---
    class Menu
    {
        public void Show()
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=========================");
                Console.WriteLine("===== 🃏 UNO GAME 🃏 =====");
                Console.WriteLine("=========================");
                Console.WriteLine("1. Почати нову гру (Проти Комп'ютера)");
                Console.WriteLine("2. Правила гри");
                Console.WriteLine("3. Вийти");
                Console.Write("Виберіть опцію: ");

                string input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        new Game().Start();
                        Console.WriteLine("\nНатисніть Enter, щоб повернутися до меню...");
                        Console.ReadLine();
                        break;
                    case "2":
                        ShowRules();
                        break;
                    case "3":
                        Console.WriteLine("Дякуємо за гру! До побачення.");
                        return;
                    default:
                        Console.WriteLine("Невірний вибір. Натисніть Enter і спробуйте ще раз.");
                        Console.ReadLine();
                        break;
                }
            }
        }

        private void ShowRules()
        {
            Console.Clear();
            Console.WriteLine("=== 📜 ПРАВИЛА UNO (На двох гравців) 📜 ===");
            Console.WriteLine("1. Мета гри: першим позбутися всіх своїх карт.");
            Console.WriteLine("2. Хід: гравець викладає карту, що збігається за **активним кольором** або **значенням**.");
            Console.WriteLine("3. Взяти карту: якщо неможливо зіграти, гравець бере одну карту з колоди. Якщо взяту карту можна зіграти, він має можливість це зробити.");
            Console.WriteLine("4. Карти дії:");
            Console.WriteLine("   - **Skip (Пропуск)**: Наступний гравець пропускає хід.");
            Console.WriteLine("   - **Reverse (Зворотний хід)**: Працює як Skip у грі на двох.");
            Console.WriteLine("   - **Draw Two (+2)**: Наступний гравець бере дві карти і пропускає хід.");
            Console.WriteLine("   - **Wild (Зміна кольору)**: Можна зіграти будь-коли, ви вибираєте новий активний колір.");
            Console.WriteLine("   - **Wild Draw Four (+4)**: Можна зіграти будь-коли, ви вибираєте колір, а наступний гравець бере 4 карти і пропускає хід.");
            Console.WriteLine("5. UNO!: Якщо залишається одна карта, гравець кричить UNO!");
            Console.WriteLine("\nНатисніть Enter для повернення до меню...");
            Console.ReadLine();
        }

        public void Credits()
        {
            Console.Clear();
            Console.WriteLine();
        }
        // ----------------------------
    }
    class Program
    {
        static void Main()
        {
            new Menu().Show(); // Запускаємо гру через меню
        }
    }
}