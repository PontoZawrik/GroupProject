using System;
using System.Collections.Generic;
using System.Text;

namespace GroupProject
{
    internal class Person
    {
        string name;
        string surname;
        DateTime birthdate;

        public string Name { get => name; }
        public string Surname { get => surname; }
        public DateTime Birthdate { get => birthdate; }
        public int Year
        {
            get => birthdate.Year;
            set
            {
                int currentYear = DateTime.Today.Year;
                if (value > currentYear || currentYear - value > 120)
                    throw new ArgumentOutOfRangeException("Недопустимый год рождения.");

                birthdate = birthdate.AddYears(value - Year);
            }
        }


        public Person() : this("Unknown", "Unknown", new DateTime()) { }

        public Person(string name, string surname, DateTime birthdate)
        {
            this.name = name ?? "Unknown";
            this.surname = surname ?? "Unknown";
            this.birthdate = birthdate;
        }

        public override string ToString()
        {
            return $"{Name} {Surname} ({Birthdate.ToString("dd.MM.yyyy")})";
        }

        public virtual string ToShortString()
        {
            return $"{Name} {Surname}";
        }


        // ПЕРЕПИСАТЬ МЕТОД! (ВРЕМЕННАЯ ЗАГЛУШКА)
        public object DeepCopy()
        {
            return new Person();
        }
    }
}
