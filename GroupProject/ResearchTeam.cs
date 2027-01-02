using System;
using System.Collections.Generic;
using System.Text;

namespace GroupProject
{
    enum TimeFrame
    {
        Year,
        TwoYear,
        Long
    }

    internal class ResearchTeam : Team, INameAndCopy
    {
        string researchTopic;
        TimeFrame researchDuration;
        List<Paper> publishList;


        public string ResearchTopic
        {
            get => researchTopic;
            set
            {
                if (value == null)
                    throw new ArgumentNullException();
                researchTopic = value;
            }
        }

        public TimeFrame ResearchDuration
        {
            get => researchDuration;
            set => researchDuration = value;
        }

        public List<Paper> PublishList
        {
            get => publishList;
            set
            {
                if (value == null)
                    throw new ArgumentNullException();
                publishList = value;
            }
        }


        public ResearchTeam(string? researchTopic, string? orgName, int registrNumber, TimeFrame researchDuration) : base(orgName, registrNumber)
        {
            ResearchTopic = researchTopic ?? "NoInfo";
            ResearchDuration = researchDuration;
            PublishList = new List<Paper>();
        }

        public ResearchTeam() : this("NoInfo", "NoName", 1, TimeFrame.Long) { }


        public Paper? LatestPaper
        {
            get
            {
                if (PublishList == null || PublishList.Count == 0)
                    return null;

                Paper latest = PublishList[0];
                foreach (Paper p in PublishList)
                {
                    if (p.Date > latest.Date)
                        latest = p;
                }
                return latest;
            }
        }

        public bool this[TimeFrame timeFrame]
        {
            get => timeFrame == this.ResearchDuration;
        }

        public Team Team
        {
            get => new Team(OrgName, RegisterNumber);
            set
            {
                if (!(value is Team))
                    throw new ArgumentException();

                OrgName = value.OrgName;
                RegisterNumber = value.RegisterNumber;
            }
        }

        public List<Paper> this[int years]
        {
            get
            {
                List<Paper> list = new List<Paper>();
                foreach (Paper p in PublishList)
                {
                    int currentYear = DateTime.Today.Year;
                    if (currentYear - p.Date.Year <= years)
                        list.Add(p);
                }
                return list;
            }
        }


        public void AddPapers(params Paper[] papers)
        {
            PublishList.AddRange(papers);
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder($"Research Topic: {ResearchTopic} ({ResearchDuration})");
            sb.Append($"\n{base.ToString()}");

            sb.Append("\nList of publications: ");
            if (PublishList == null || PublishList.Count == 0)
                sb.Append("Empty");
            else
            {
                foreach (Paper p in PublishList)
                    sb.Append($"\n\t{p}");
            }

            return sb.ToString();
        }

        public virtual string ToShortString()
        {
            return $"Research Topic: {ResearchTopic} ({ResearchDuration})\nOrganization name: {OrgName} | {RegisterNumber}";
        }

        // Поля и методы для работы с массивом Person'ов не добавлялись, т.к. они уже частично встроены в класс Paper,
        // а если это требуется для получения только авторов проекта, то разумнее сделать это при помощи "вычисляемого" свойства

        public override object DeepCopy()
        {
            ResearchTeam copy = MemberwiseClone() as ResearchTeam; // отвечает за перенос значимых полей
            copy.PublishList = new List<Paper>();

            foreach (Paper p in PublishList)
            {
                copy.PublishList.Add(p.DeepCopy() as Paper);
            }

            return copy;
        }
    }
}
