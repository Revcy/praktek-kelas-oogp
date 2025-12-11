class Game
{
    private Player newPlayer;
    private Enemy enemy;
    private string turnReport;
    GameManager gameManager = new GameManager();

    static void Main(string[] args)
    {
        new Game();
    }

    private Game()
    {
        MainMenu();
        enemy = gameManager.generateEnemy();

        // Looping selama player masih hidup, mungkin untuk the whole game loop.
        // Kalo kalah gimana?
        // Ini battle loop
        while (newPlayer.CurrentHP > 0)
        {
            BattleLogic();
        }
        Console.WriteLine("You lose");
        Environment.Exit(0);
    }

    /// <summary>
    /// Logic untuk menentukan apa yang perlu kita lakukan dalam battle
    /// </summary>
    private void BattleLogic()
    {
        switch (gameManager.currentState)
        {
            case GameState.playerTurn:
                newPlayer.CheckEffect();
                BattleMenu(); //PlayerTurn
                printTurnReport();
                gameManager.switchTurn();
                break;
            case GameState.enemyTurn:
                enemy.CheckEffect(enemy);
                enemyTurn();
                printTurnReport();
                gameManager.switchTurn();
                break;
            case GameState.battleEnd:
                turnReport = newPlayer.AddItem(gameManager.generateDrops(), 1);
                turnReport += "\n";
                turnReport += newPlayer.addGold(gameManager.generateGold());
                printTurnReport();
                enemy = gameManager.generateEnemy();
                gameManager.newRound();
                break;
            case GameState.inShop:
                ShopMenu();
                gameManager.newRound();
                break;
            case GameState.gameWin:
                Console.Clear();
                Console.WriteLine("You have vanquished all the enemies and brought peace upon the land!");
                Environment.Exit(0);
                break;
        }
    }


    // Main menu logic
    private void MainMenu()
    {
        /// <summary>
        /// Prints main menu UI
        /// </summary>
        void PrintMainMenu()
        {
            Console.WriteLine("Welcome to Game");
            Console.WriteLine("");
            Console.WriteLine("1. New Game");
            Console.WriteLine("2. Exit Game");
            Console.WriteLine("===============================");
        }


        int input;
        do
        {
            Console.Clear();
            PrintMainMenu();
            if (!int.TryParse(Console.ReadLine(), out input))
            {
                input = -1;
            }
        } while (input == -1);

        switch (input)
        {
            case 1:
                string name;
                do
                {
                    Console.Clear();
                    Console.Write("Input Player Name: ");
                    name = Console.ReadLine();
                } while (name == null);
                newPlayer = gameManager.generatePlayer(name);
                break;
            case 2:
                Environment.Exit(0);
                break;
        }
    }

    private void BattleMenu()
    {
        int input;
        do
        {
            PrintBattleMenu();
            if (!int.TryParse(Console.ReadLine(), out input))
            {
                input = -1;
            }
            switch (input)
            {
                case 1: // Attack
                    turnReport = newPlayer.Attack(enemy);
                    break;
                case 2: // Skill
                    SkillLogic();
                    break;
                case 3: // Inventory
                    OpenInvLogic();
                    break;
                case 4: // Secret Option
                    Environment.Exit(0);
                    break;
            }

        } while (input == -1);

        void PrintBattleMenu()
        {
            Console.Clear();
            Console.Write(newPlayer.Name.CenterString(20));
            Console.Write("|");
            Console.WriteLine(enemy.Name.CenterString(20));

            Console.WriteLine("".PadLeft(41, '='));

            Console.Write($"HP: {newPlayer.CurrentHP} / {newPlayer.MaxHP}".PadRight(20));
            Console.Write("|");
            Console.WriteLine($"HP: {enemy.CurrentHP} / {enemy.MaxHP}".PadRight(20));

            Console.Write($"Damage: {newPlayer.Damage}".PadRight(20));
            Console.Write("|");
            Console.WriteLine($"Damage: {enemy.Damage}".PadRight(20));

            Console.WriteLine("".PadLeft(41, '='));
            Console.WriteLine("1. Attack");
            Console.WriteLine("2. Skill");
            Console.WriteLine("3. Inventory");
            Console.Write("Choose your action: ");
        }

        void SkillLogic()
        {
            int skillOption;
            do
            {
                Console.Clear();
                Console.WriteLine("Choose a skill to cast");
                int skillCounter = 0;
                foreach (Skill skill in newPlayer.playerSkills)
                {
                    skillCounter++;
                    Console.WriteLine($"{skillCounter}. {skill.Name}");
                }
                Console.Write("Choose your skill: ");
                if (!int.TryParse(Console.ReadLine(), out skillOption) || IsInputValid(skillCounter))
                {
                    skillOption = -1;
                }
            } while (skillOption == -1);
            turnReport = newPlayer.CastSkill(newPlayer.playerSkills[skillOption - 1], enemy);

            bool IsInputValid(int skillCount)
            {
                return skillOption < 1 || skillOption > skillCount;
            }
        }

        void OpenInvLogic()
        {
            int itemOption;
            do
            {
                Console.Clear();
                Console.WriteLine("Your Inventory: ");
                int itemCounter = 0;
                foreach (Item item in newPlayer.inventory)
                {
                    itemCounter++;
                    Console.WriteLine($"{itemCounter}. {item.Name} {item.Amount} left");
                }
                Console.Write("Choose which item to use: ");
                if (!int.TryParse(Console.ReadLine(), out itemOption) || itemOption < 1 || itemOption > itemCounter)
                {
                    itemOption = -1;
                }
            } while (itemOption == -1);
            turnReport = newPlayer.UseItem(newPlayer.inventory[itemOption - 1].Name, newPlayer);
        }
    }
    private void enemyTurn()
    {
        turnReport = enemy.Attack(newPlayer);
    }

    private void printTurnReport()
    {
        printTurnReport(turnReport);
    }

    private void printTurnReport(string report)
    {
        Console.WriteLine(report);
        Console.ReadKey();
    }



    private void ShopMenu()
    {
        int input = -1;
        while (input != 0)
        {
            do
            {
                Console.Clear();
                Console.WriteLine("Welcome to Shop");
                Console.WriteLine("");
                Console.WriteLine($"You have {newPlayer.getGold()} Gold left");
                Console.WriteLine("0. Exit");
                Console.WriteLine("1. Buy Better Weapon - 100 Gold");
                Console.WriteLine("2. Buy Better Armor - 75 Gold");
                Console.WriteLine("3. Buy Healing Potion - 50 Gold");
                Console.WriteLine("4. Buy Antidote - 25 Gold");
                Console.WriteLine("===============================");

                if (!int.TryParse(Console.ReadLine(), out input))
                {
                    input = -1;
                }
            } while (input == -1);

            switch (input)
            {
                case 0:
                    break;
                case 1:
                    if (newPlayer.getGold() >= 100)
                    {
                        newPlayer.setDamage(newPlayer.Damage + (newPlayer.Damage * 4 / 10));
                        printTurnReport($"Your weapon was switched out for a better one and you now deal {newPlayer.Damage}");
                        newPlayer.removeGold(100);
                    }
                    else
                    {
                        printTurnReport($"You dont have enough gold to afford this");
                    }
                    break;
                case 2:
                    if (newPlayer.getGold() >= 75)
                    {
                        newPlayer.setMaxHP(newPlayer.MaxHP + (newPlayer.MaxHP * 5 / 10));
                        printTurnReport($"Your armor was switched out for a better one and you now have {newPlayer.MaxHP} Max HP");
                        newPlayer.removeGold(75);
                    }
                    else
                    {
                        printTurnReport($"You dont have enough gold to afford this");
                    }
                    break;
                case 3:
                    if (newPlayer.getGold() >= 50)
                    {
                        turnReport = newPlayer.AddItem(new Potion("Potion", 1, null), 1);
                        printTurnReport();
                        newPlayer.removeGold(50);
                    }
                    else
                    {
                        printTurnReport($"You dont have enough gold to afford this");
                    }
                    break;
                case 4:
                    if (newPlayer.getGold() >= 25)
                    {
                        turnReport = newPlayer.AddItem(new Antidote("Antidote", 1, null), 1);
                        printTurnReport();
                        newPlayer.removeGold(25);
                    }
                    else
                    {
                        printTurnReport($"You dont have enough gold to afford this");
                    }
                    break;
            }
        }
    }
}