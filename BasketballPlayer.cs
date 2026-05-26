using System;

namespace BasketballTeam.Models
{
    public abstract class BasketballPlayer
    {
        // Поля с защищенным доступом
        protected int id;
        protected string playerName;
        protected int jerseyNumber;
        protected double height;
        protected int experience;
        protected bool isActive;

        // Свойства (геттеры/сеттеры)
        public int Id
        {
            get { return id; }
            set { id = value; }
        }

        public string PlayerName
        {
            get { return playerName; }
            set { playerName = value; }
        }

        public int JerseyNumber
        {
            get { return jerseyNumber; }
            set { jerseyNumber = value; }
        }

        public double Height
        {
            get { return height; }
            set { height = value; }
        }

        public int Experience
        {
            get { return experience; }
            set { experience = value; }
        }

        public bool IsActive
        {
            get { return isActive; }
            set { isActive = value; }
        }

        // Конструктор
        public BasketballPlayer(string name, int number, double h, int exp)
        {
            playerName = name;
            jerseyNumber = number;
            height = h;
            experience = exp;
            isActive = false;
        }

        // Пустой конструктор для загрузки из БД
        public BasketballPlayer() { }

        // Виртуальные методы (для полиморфизма)
        public abstract void PlayGame();
        public abstract void StopGame();
        public abstract string GetInfo();
        public virtual void Train()
        {
            experience++;
            Console.WriteLine($"{playerName} тренируется. Опыт: {experience}");
        }
    }
}