using System;

namespace BasketballTeam.Models
{
    public class PointGuard : BasketballPlayer
    {
        // Собственные поля
        private double assistsPerGame;
        private double stealsPerGame;
        private double threePointPercent;
        private int basketballIQ;

        // Свойства
        public double AssistsPerGame
        {
            get { return assistsPerGame; }
            set { assistsPerGame = value; }
        }

        public double StealsPerGame
        {
            get { return stealsPerGame; }
            set { stealsPerGame = value; }
        }

        public double ThreePointPercent
        {
            get { return threePointPercent; }
            set { threePointPercent = value; }
        }

        public int BasketballIQ
        {
            get { return basketballIQ; }
            set { basketballIQ = value; }
        }

        // Конструкторы
        public PointGuard(string name, int number, double h, int exp,
                         double assists, double steals, double threePct, int iq)
            : base(name, number, h, exp)
        {
            assistsPerGame = assists;
            stealsPerGame = steals;
            threePointPercent = threePct;
            basketballIQ = iq;
        }

        public PointGuard() : base() { }

        // Переопределенные методы
        public override void PlayGame()
        {
            isActive = true;
            Console.WriteLine($"{playerName} (разыгрывающий) вышел на паркет!");
        }

        public override void StopGame()
        {
            isActive = false;
            Console.WriteLine($"{playerName} (разыгрывающий) завершил игру.");
        }

        public override string GetInfo()
        {
            return $"Игрок: {playerName} | Позиция: Разыгрывающий | Номер: #{jerseyNumber} | " +
                   $"Рост: {height}м | Передачи: {assistsPerGame} | 3-очковые: {threePointPercent}%";
        }

        // Уникальные методы
        public string OrganizeFastBreak()
        {
            if (!isActive) return "Сначала выйдите на площадку!";
            AssistsPerGame += 1;
            Experience += 2;

            if (basketballIQ > 8)
                
                return $"{playerName} организует идеальный быстрый прорыв с IQ {basketballIQ}!";
            
            else
                return $"{playerName} организует быстрый прорыв.";
        }

        public string CallPlay()
        {
            if (!isActive) return "Сначала выйдите на площадку!";

            AssistsPerGame += 5;
            Experience += 1;

            return $"{playerName} вызывает комбинацию: 'Pick and roll справа!'";
        }

        public string ShootThreePointer()
        {
            if (!isActive) return "Сначала выйдите на площадку!";

            threePointPercent += 5;
            Experience += 1;

            Random rand = new Random();
            bool isMade = rand.Next(100) < threePointPercent;

            if (isMade)
                return $"{playerName} забивает трехочковый! (+3 очка)";
            else
                return $"{playerName} промахивается из-за дуги.";
        }
    }
}