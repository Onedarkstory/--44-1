using System;
using System.Collections.Generic;
using System.Threading;

namespace ColiseumArena
{
    public interface IDamageable
    {
        void TakeDamage(int damage);
    }

    public static class UserUtils
    {
        private static readonly Random s_random = new Random();

        public static int GenerateRandomNumber(int min, int max)
        {
            return s_random.Next(min, max);
        }

        public static int GenerateRandomNumber(int max)
        {
            return s_random.Next(max);
        }

        public static bool GenerateRandomBool(int chancePercent = 50)
        {
            return s_random.Next(100) < chancePercent;
        }
    }

    public abstract class Fighter : IDamageable
    {
        protected const int MinimumDamage = 1;

        public string Name { get; protected set; }
        public int MaxHealth { get; protected set; }
        public int Health { get; protected set; }
        public int Damage { get; protected set; }
        public int Defense { get; protected set; }
        public string Type { get; protected set; }
        public bool IsAlive => Health > 0;

        protected Fighter(string name, int health, int damage, int defense, string type)
        {
            Name = name;
            MaxHealth = health;
            Health = health;
            Damage = damage;
            Defense = defense;
            Type = type;
        }

        protected Fighter(Fighter other)
        {
            Name = other.Name;
            MaxHealth = other.MaxHealth;
            Health = other.Health;
            Damage = other.Damage;
            Defense = other.Defense;
            Type = other.Type;
        }

        public abstract Fighter Clone();
        public abstract void Attack(IDamageable target);

        public virtual void TakeDamage(int damage)
        {
            int mitigatedDamage = Math.Max(MinimumDamage, damage - Defense);
            Health = Math.Max(0, Health - mitigatedDamage);
            Console.WriteLine($"{Name} получает {mitigatedDamage} урона (ослаблено на {Defense})");
        }

        public virtual void ShowStats()
        {
            Console.WriteLine($"Боец: {Name} ({Type})");
            Console.WriteLine($"Здоровье: {Health}/{MaxHealth}");
            Console.WriteLine($"Урон: {Damage}");
            Console.WriteLine($"Защита: {Defense}");
            Console.WriteLine();
        }

        public virtual void Reset()
        {
            Health = MaxHealth;
        }
    }

    public class CriticalStriker : Fighter
    {
        private const int CriticalChancePercent = 25;
        private const int CriticalMultiplier = 2;

        public CriticalStriker(string name) : base(name, 100, 15, 10, "Критический боец") { }

        protected CriticalStriker(CriticalStriker other) : base(other) { }

        public override Fighter Clone()
        {
            return new CriticalStriker(this);
        }

        public override void Attack(IDamageable target)
        {
            int actualDamage = Damage;
            bool isCritical = UserUtils.GenerateRandomBool(CriticalChancePercent);

            if (isCritical == true)
            {
                actualDamage *= CriticalMultiplier;
                Console.WriteLine($"{Name} наносит КРИТИЧЕСКИЙ удар!");
            }

            Console.WriteLine($"{Name} атакует с силой {actualDamage} урона");
            target.TakeDamage(actualDamage);
        }
    }

    public class TripleAttacker : Fighter
    {
        private const int EveryNAttack = 3;
        private const int StrongAttackMultiplier = 2;

        private int attackCount = 0;

        public TripleAttacker(string name) : base(name, 120, 10, 15, "Тройной атакующий") { }

        protected TripleAttacker(TripleAttacker other) : base(other)
        {
            attackCount = other.attackCount;
        }

        public override Fighter Clone()
        {
            return new TripleAttacker(this);
        }

        public override void Attack(IDamageable target)
        {
            attackCount++;

            if (attackCount % EveryNAttack == 0)
            {
                Console.WriteLine($"{Name} использует ДВОЙНУЮ атаку! (третья по счету)");

                for (int i = 0; i < 2; i++)
                {
                    Console.WriteLine($"{Name} атакует с силой {Damage} урона");
                    target.TakeDamage(Damage);
                }
            }
            else
            {
                Console.WriteLine($"{Name} атакует с силой {Damage} урона");
                target.TakeDamage(Damage);
            }
        }

        public override void Reset()
        {
            base.Reset();
            attackCount = 0;
        }
    }

    public class Berserker : Fighter
    {
        private const int MaxRage = 100;
        private const int RagePerDamage = 10;
        private const int HealAmount = 30;

        private int rage = 0;

        public Berserker(string name) : base(name, 150, 12, 5, "Берсерк") { }

        protected Berserker(Berserker other) : base(other)
        {
            rage = other.rage;
        }

        public override Fighter Clone()
        {
            return new Berserker(this);
        }

        public override void Attack(IDamageable target)
        {
            Console.WriteLine($"{Name} атакует с силой {Damage} урона");
            target.TakeDamage(Damage);
        }

        public override void TakeDamage(int damage)
        {
            int mitigatedDamage = Math.Max(MinimumDamage, damage - Defense);
            Health = Math.Max(0, Health - mitigatedDamage);

            rage = Math.Min(MaxRage, rage + mitigatedDamage * RagePerDamage);
            Console.WriteLine($"{Name} получает {mitigatedDamage} урона и накапливает ярость: {rage}/{MaxRage}");

            if (rage >= MaxRage)
            {
                Health = Math.Min(MaxHealth, Health + HealAmount);
                rage = 0;
                Console.WriteLine($"{Name} ИСПОЛЬЗУЕТ ЯРОСТЬ и восстанавливает {HealAmount} здоровья!");
            }
        }

        public override void ShowStats()
        {
            base.ShowStats();
            Console.WriteLine($"Ярость: {rage}/{MaxRage}");
            Console.WriteLine();
        }

        public override void Reset()
        {
            base.Reset();
            rage = 0;
        }
    }

    public class Mage : Fighter
    {
        private const int MaxMana = 100;
        private const int FireballCost = 40;
        private const int FireballDamageMultiplier = 2;
        private const int ManaRegenPerTurn = 10;

        private int mana;

        public Mage(string name) : base(name, 80, 8, 8, "Маг")
        {
            mana = MaxMana;
        }

        protected Mage(Mage other) : base(other)
        {
            mana = other.mana;
        }

        public override Fighter Clone()
        {
            return new Mage(this);
        }

        public override void Attack(IDamageable target)
        {
            mana = Math.Min(MaxMana, mana + ManaRegenPerTurn);

            if (mana >= FireballCost)
            {
                mana -= FireballCost;
                int fireballDamage = Damage * FireballDamageMultiplier;
                Console.WriteLine($"{Name} кастует ОГНЕННЫЙ ШАР! Урон: {fireballDamage}, осталось маны: {mana}/{MaxMana}");
                target.TakeDamage(fireballDamage);
            }
            else
            {
                Console.WriteLine($"{Name} атакует посохом с силой {Damage} урона, мана: {mana}/{MaxMana}");
                target.TakeDamage(Damage);
            }
        }

        public override void ShowStats()
        {
            base.ShowStats();
            Console.WriteLine($"Мана: {mana}/{MaxMana}");
            Console.WriteLine();
        }

        public override void Reset()
        {
            base.Reset();
            mana = MaxMana;
        }
    }

    public class Dodger : Fighter
    {
        private const int DodgeChancePercent = 30;

        public Dodger(string name) : base(name, 90, 14, 7, "Ловкач") { }

        protected Dodger(Dodger other) : base(other) { }

        public override Fighter Clone()
        {
            return new Dodger(this);
        }

        public override void Attack(IDamageable target)
        {
            Console.WriteLine($"{Name} атакует с силой {Damage} урона");
            target.TakeDamage(Damage);
        }

        public override void TakeDamage(int damage)
        {
            bool dodged = UserUtils.GenerateRandomBool(DodgeChancePercent);

            if (dodged == true)
            {
                Console.WriteLine($"{Name} УКЛОНЯЕТСЯ от атаки!");
                return;
            }

            base.TakeDamage(damage);
        }
    }

    public class ColiseumArena
    {
        private List<Fighter> availableFighters;

        private const int MainMenuShowFighters = 1;
        private const int MainMenuStartFight = 2;
        private const int MainMenuExit = 3;

        private const string ShowFightersCommand = "1";
        private const string StartFightCommand = "2";
        private const string ExitCommand = "3";

        private ColiseumArena(List<Fighter> fighters)
        {
            availableFighters = fighters;
        }

        public ColiseumArena() : this(InitializeFighters())
        {
        }

        private static List<Fighter> InitializeFighters()
        {
            return new List<Fighter>
            {
                new CriticalStriker("Гладиатор"),
                new TripleAttacker("Лучник"),
                new Berserker("Конан"),
                new Mage("Гендальф"),
                new Dodger("Леголас")
            };
        }

        public void ShowWelcomeMessage()
        {
            Console.Clear();
            Console.WriteLine("╔══════════════════════════════════════╗");
            Console.WriteLine("║        ДОБРО ПОЖАЛОВАТЬ НА          ║");
            Console.WriteLine("║           АРЕНУ КОЛИЗЕЯ!            ║");
            Console.WriteLine("╚══════════════════════════════════════╝");
            Console.WriteLine();
        }

        public void ShowMainMenu()
        {
            Console.WriteLine("ГЛАВНОЕ МЕНЮ:");
            Console.WriteLine($"{ShowFightersCommand} - Посмотреть список бойцов");
            Console.WriteLine($"{StartFightCommand} - Начать бой");
            Console.WriteLine($"{ExitCommand} - Выйти из программы");
            Console.WriteLine();
            Console.Write("Выберите действие: ");
        }

        public void ShowFightersList()
        {
            Console.Clear();
            Console.WriteLine("╔══════════════════════════════════════╗");
            Console.WriteLine("║       СПИСОК ДОСТУПНЫХ БОЙЦОВ       ║");
            Console.WriteLine("╚══════════════════════════════════════╝");
            Console.WriteLine();

            for (int i = 0; i < availableFighters.Count; i++)
            {
                Console.Write($"{i + 1}. ");
                availableFighters[i].ShowStats();
            }

            Console.WriteLine("Нажмите любую клавишу для возврата в меню...");
            Console.ReadKey();
        }

        private bool IsValidFighterChoice(string input, out int choice)
        {
            bool isValidNumber = int.TryParse(input, out choice);
            bool isInRange = choice >= 1 && choice <= availableFighters.Count;
            return isValidNumber && isInRange;
        }

        public Fighter SelectFighter(string message)
        {
            Console.Clear();
            Console.WriteLine(message);
            Console.WriteLine();

            for (int i = 0; i < availableFighters.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {availableFighters[i].Name} - {availableFighters[i].Type}");
            }

            Console.WriteLine();
            Console.Write("Введите номер бойца: ");

            bool isValidChoice = false;
            Fighter selectedFighter = null;

            while (isValidChoice == false)
            {
                string input = Console.ReadLine();

                if (IsValidFighterChoice(input, out int choice))
                {
                    selectedFighter = availableFighters[choice - 1].Clone();
                    isValidChoice = true;
                }
                else
                {
                    Console.WriteLine($"Неверный ввод! Пожалуйста, введите число от 1 до {availableFighters.Count}");
                    Console.Write("Введите номер бойца: ");
                }
            }

            return selectedFighter;
        }

        public void ExecuteFight()
        {
            Console.Clear();
            Console.WriteLine("╔══════════════════════════════════════╗");
            Console.WriteLine("║           ПОДГОТОВКА К БОЮ          ║");
            Console.WriteLine("╚══════════════════════════════════════╝");
            Console.WriteLine();

            Fighter fighter1 = SelectFighter("Выберите ПЕРВОГО бойца:");
            Fighter fighter2 = SelectFighter("Выберите ВТОРОГО бойца:");

            fighter1.Reset();
            fighter2.Reset();

            Console.Clear();
            Console.WriteLine("╔══════════════════════════════════════╗");
            Console.WriteLine("║             НАЧАЛО БОЯ!             ║");
            Console.WriteLine("╚══════════════════════════════════════╝");
            Console.WriteLine();

            Console.WriteLine($"{fighter1.Name} ({fighter1.Type}) vs {fighter2.Name} ({fighter2.Type})");
            Console.WriteLine();

            int round = 1;
            bool fightEnded = false;

            while (fightEnded == false)
            {
                Console.WriteLine($"════════════ РАУНД {round} ════════════");

                if (fighter1.IsAlive == true)
                {
                    Console.WriteLine();
                    fighter1.Attack(fighter2);
                }

                Thread.Sleep(1000);

                if (fighter2.IsAlive == false)
                {
                    Console.WriteLine();
                    Console.WriteLine($"╔══════════════════════════════════════╗");
                    Console.WriteLine($"║        ПОБЕДИТЕЛЬ: {fighter1.Name,-25}║");
                    Console.WriteLine($"╚══════════════════════════════════════╝");
                    fightEnded = true;
                    break;
                }

                if (fighter2.IsAlive == true)
                {
                    Console.WriteLine();
                    fighter2.Attack(fighter1);
                }

                Thread.Sleep(1000);

                if (fighter1.IsAlive == false)
                {
                    Console.WriteLine();
                    Console.WriteLine($"╔══════════════════════════════════════╗");
                    Console.WriteLine($"║        ПОБЕДИТЕЛЬ: {fighter2.Name,-25}║");
                    Console.WriteLine($"╚══════════════════════════════════════╝");
                    fightEnded = true;
                    break;
                }

                Console.WriteLine();
                Console.WriteLine("Текущее состояние бойцов:");
                Console.WriteLine($"{fighter1.Name}: {fighter1.Health}/{fighter1.MaxHealth} HP");
                Console.WriteLine($"{fighter2.Name}: {fighter2.Health}/{fighter2.MaxHealth} HP");
                Console.WriteLine();

                Thread.Sleep(1500);
                round++;
            }

            Console.WriteLine();
            Console.WriteLine("Бой завершен! Нажмите любую клавишу для возврата в меню...");
            Console.ReadKey();
        }

        public void Run()
        {
            bool running = true;

            while (running == true)
            {
                ShowWelcomeMessage();
                ShowMainMenu();

                string input = Console.ReadLine();

                switch (input)
                {
                    case ShowFightersCommand:
                        ShowFightersList();
                        break;

                    case StartFightCommand:
                        ExecuteFight();
                        break;

                    case ExitCommand:
                        Console.WriteLine();
                        Console.WriteLine("Спасибо за посещение Колизея! До свидания!");
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Неверный ввод! Пожалуйста, выберите 1, 2 или 3.");
                        Console.WriteLine("Нажмите любую клавишу для продолжения...");
                        Console.ReadKey();
                        break;
                }
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            ColiseumArena arena = new ColiseumArena();
            arena.Run();
        }
    }
}