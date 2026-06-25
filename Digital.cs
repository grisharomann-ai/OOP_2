using System;

namespace Music
{
    public class Digital : Instruments
    {
        private string type;
        private bool hasModulation;
        private string filter;

        public string Type
        {
            get { return type; }
            set { type = value; }
        }

        public bool HasModulation
        {
            get { return hasModulation; }
            set { hasModulation = value; }
        }

        public string Filter
        {
            get { return filter; }
            set { filter = value; }
        }

        public Digital(string name, string brand, int year, string type) 
            : base(name, brand, year)
        {
            this.type = type;
            this.hasModulation = false;
            this.filter = "Нет";
        }

        public Digital(string name, string brand, int year, string type, bool hasModulation) 
            : base(name, brand, year)
        {
            this.type = type;
            this.hasModulation = hasModulation;
            this.filter = "Нет";
        }

        public Digital(string name, string brand, int year, string type, bool hasModulation, string filter) 
            : base(name, brand, year)
        {
            this.type = type;
            this.hasModulation = hasModulation;
            this.filter = filter;
        }

        public override string playSound()
        {
            string sound = $"{name}: играет цифровой звук";
            if (hasModulation) sound += " с модуляцией";
            if (filter != "Нет") sound += $" (фильтр {filter})";
            return sound;
        }

        public override string GetSoundDescription()
{
    return $"Цифровой {name}: чистый звук{(hasModulation ? " с модуляцией" : "")}, фильтр {filter}";
}

        public string updateSoftware()
        {
            return $"{name} обновлён до последней версии";
        }

        public string savePreset()
        {
            return $"Пресет {name} сохранён";
        }
    }
}