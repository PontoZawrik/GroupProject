using System;
using System.Collections.Generic;
using System.Text;

namespace GroupProject
{
    internal class Paper
    {
        public string Title { get; set; }
        public Person Author { get; set; }
        public DateTime Date { get; set; }

        public Paper(string title, Person author, DateTime date)
        {
            Title = title;
            Author = author;
            Date = date;
        }

        public Paper() : this("NoName", new Person(), new DateTime()) { }


        public override string ToString()
        {
            return $"Title: {Title}\nAuthor: {Author}\nPublication date: {Date.ToString("dd.MM.yyyy")}";
        }

        public object DeepCopy()
        {
            return new Paper(Title, Author.DeepCopy() as Person, Date);
        }
    }
}
