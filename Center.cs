using System;

namespace BasketballTeam.Models
{
    public class Center : BasketballPlayer
    {
        // Собственные поля
        private double reboundsPerGame;
        private double blocksPerGame;
        private double dunkPower;
        private double postSkill;

        // Свойства
        public double ReboundsPerGame
        {
            get { return reboundsPerGame; }
            set { reboundsPerGame = value; }
        }

        public double BlocksPerGame
        {
            get { return blocksPerGame; }
            set { blocksPerGame = value; }
        }

        public double DunkPower
        {
            get { return dunkPower; }
            set { dunkPower = value; }
        }

        public double PostSkill
        {
            get { return postSkill; }
            set { postSkill = value; }
        }

        // Конструкторы
        public Center(string name, int number, double h, int exp,
                     double rebounds, double blocks, double dunk, double post)
            : base(name, number, h, exp)
        {
            reboundsPerGame = rebounds;
            blocksPerGame = blocks;
            dunkPower = dunk;
            postSkill = post;
        }

        public Center() : base() { }

        // Переопределенные методы
        public override void PlayGame()
        {
            isActive = true;
            Console.WriteLine($"{playerName} (центровой) вышел на паркет!");
        }

        public override void StopGame()
        {
            isActive = false;
            Console.WriteLine($"{playerName} (центровой) завершил игру.");
        }

        public override string GetInfo()
        {
            return $"Игрок: {playerName} | Позиция: Центровой | Номер: #{jerseyNumber} | " +
                   $"Рост: {height}м | Подборы: {reboundsPerGame} | Блоки: {blocksPerGame}";
        }

        // Уникальные методы
        public string DominatePaint()
        {
            if (!isActive) return "Сначала выйдите на площадку!";
            DunkPower += 2;

            if (dunkPower > 8)
                return $"{playerName} доминирует в краске! Данк с силой {dunkPower}!";
            else
                return $"{playerName} уверенно играет под кольцом.";
        }

        public string SetScreen()
        {
            if (!isActive) return "Сначала выйдите на площадку!";

            PostSkill += 5;

            return $"{playerName} ставит мощный заслон! Рост {height}м создает стену.";
        }

        public string BlockShot()
        {
            if (!isActive) return "Сначала выйдите на площадку!";

            blocksPerGame += 2;
            Experience += 1;

            Random rand = new Random();
            bool isBlock = rand.Next(100) < 60;

            if (isBlock)
                return $"{playerName} СТАВИТ БЛОК! Мяч улетает на трибуны!";
            else
                return $"{playerName} пытается блокировать, но не дотягивается.";
        }
    }
}