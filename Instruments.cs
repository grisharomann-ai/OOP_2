using System;

namespace Music
{
    public abstract class Instruments
    {
        protected int id;
        protected string name;
        protected string brand;
        protected int year;

        // Свойство Tuning – хранит строй, по умолчанию "Стандартный"
        public string Tuning { get; set; } = "Стандартный";

        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        public int Id
        {
            get { return id; }
            set { id = value; }
        }
        public string Brand
        {
            get { return brand; }
            set { brand = value; }
        }

        public int Year
        {
            get { return year; }
            set { year = value; }
        }

        public string InstrumentType => this is Analog ? "Аналоговый" : "Цифровой";
        public virtual string ExtraInfo => "";

        public Instruments(string name, string brand, int year)
        {
            this.name = name;
            this.brand = brand;
            this.year = year;
        }

        // Абстрактные методы (2 override)
        public abstract string playSound();
        public abstract string GetSoundDescription();

        // Базовые методы – не переопределяются в наследниках
        public virtual string tune()
        {
            Tuning="Настроен";
            return $"{name} настраивается (базовый метод)";
        }

        public virtual string printInfo()
        {
            return $"{name} ({brand}, {year})";
        }

        public virtual string DisplayBaseInfo()
        {
            return $"Название: {name}, Бренд: {brand}, Год: {year}";
        }
    }
}