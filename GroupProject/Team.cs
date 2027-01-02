using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.ConstrainedExecution;
using System.Text;

namespace GroupProject
{
    interface INameAndCopy
    {
        string OrgName { get; set; }
        object DeepCopy();
    }


    internal class Team : INameAndCopy
    {
        protected string orgName;
        protected int registerNumber;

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
                if (value <= 0 || value > int.MaxValue)
                    throw new ArgumentOutOfRangeException();
                registerNumber = value;
            }
        }


        public Team(string? orgName, int registrNumber)
        {
            OrgName = orgName ?? "NoName";
            RegisterNumber = registrNumber;
        }

        public Team() : this("NoName", 1) { }


        public virtual object DeepCopy()
        {
            return new Team(OrgName, RegisterNumber);
        }

        public override bool Equals(object? obj)
        {
            if (obj == null || !(obj is Team))
                return false;
            else
                return OrgName == (obj as Team).OrgName
                    && RegisterNumber == (obj as Team).RegisterNumber;
        }

        public static bool operator ==(Team a, Team b)
        {
            if (ReferenceEquals(a, b)) return true;
            return a.Equals(b);
        }

        public static bool operator !=(Team a, Team b)
        {
            return !(a == b);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(OrgName, RegisterNumber);
        }

        public override string ToString()
        {
            return $"Organization name: {OrgName} | id: {RegisterNumber}";
        }
    }
}