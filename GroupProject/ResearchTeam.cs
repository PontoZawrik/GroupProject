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

    internal class ResearchTeam
    {
        string researchTopic;
        string orgName;
        int registerNumber;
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

        public string OrgName
        {
            get => orgName;
            set
            {
                if (value == null)
                    throw new ArgumentNullException();
                orgName = value;
            }
        }

        public int RegisterNumber
        {
            get => registerNumber;
            set
            {
                if (value < 0 || value > int.MaxValue)
                    throw new ArgumentOutOfRangeException();
                registerNumber = value;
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


        public ResearchTeam(string? researchTopic, string? orgName, int registrNumber, TimeFrame researchDuration)
        {
            ResearchTopic = researchTopic ?? "NoInfo";
            OrgName = orgName ?? "NoName";
            RegisterNumber = registrNumber;
            ResearchDuration = researchDuration;
            PublishList = new List<Paper>();
        }

        public ResearchTeam() : this("NoInfo", "NoName", 0, TimeFrame.Long) { }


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

        public void AddPapers(params Paper[] papers)
        {
            PublishList.AddRange(papers);
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder($"Research Topic: {ResearchTopic} ({ResearchDuration})");
            sb.Append($"\nOrganization name: {OrgName} | id: {RegisterNumber}");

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
    }
}
