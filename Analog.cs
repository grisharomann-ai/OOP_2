using System;

namespace Music
{
    public class Analog : Instruments
    {
        private string type;
        private int count;

        public string Type
        {
            get { return type; }
            set { type = value; }
        }

        public int Count
        {
            get { return count; }
            set { count = value; }
        }

        // Свойство Tuning унаследовано из Instruments – его и используем

        // Конструкторы
        public Analog(string name, string brand, int year, string type) 
            : base(name, brand, year)
        {
            this.type = type;
            this.count = 0;
            // Tuning уже "Стандартный" по умолчанию
        }

        public Analog(string name, string brand, int year, string type, int count) 
            : base(name, brand, year)
        {
            this.type = type;
            this.count = count;
        }

        public Analog(string name, string brand, int year, string type, int count, string tuning) 
            : base(name, brand, year)
        {
            this.type = type;
            this.count = count;
            this.Tuning = tuning; // устанавливаем переданный строй
        }

        // Переопределённые методы (override)
        public override string playSound()
        {
            if (type == null) return $"{name}: *НЕИЗВЕСТНЫЙ ЗВУК* (аналоговый)";
            switch (type)
            {
                case "струнный": return $"{name}: *ЗВУК СТРУН* (аналоговый)";
                case "клавишный": return $"{name}: *ЗВУК ПИАНИНО* (аналоговый)";
                case "духовой": return $"{name}: *ЗВУК ТРУБЫ* (аналоговый)";
                case "ударный": return $"{name}: *ЗВУК БАРАБАНА* (аналоговый)";
                default: return $"{name}: *НЕИЗВЕСТНЫЙ ЗВУК* (аналоговый)";
            }
        }

        public override string GetSoundDescription()
        {
            string soundType = (type != null && type == "струнный") ? "тёплый" : "яркий";
            return $"Аналоговый {name}: звук {soundType}, строй {Tuning}";
        }

        // Собственные методы (2)
        // Метод для расстройки – изменяет Tuning
        public string tuneInstrument()
        {
            Tuning = "Расстроен";
            return $"{name} расстроен (специально)";
        }

        public string cleanInstrument()
        {
            return $"{name} очищен";
        }
    }
}