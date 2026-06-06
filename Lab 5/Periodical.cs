using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_5
{
    internal class Periodical : Item
    {
        private long issueNum;

        public Periodical()
        {
            issueNum = 0;
        }

        public Periodical(string t, long num) : base(t)
        {
            issueNum = num;
        }

        public long getIssueNum()
        {
            return issueNum;
        }

        public void setIssueNum(long num)
        {
            issueNum = num;
        }

        public override string getListing()
        {
            return "Periodical Title - " + getTitle() + "\nIssue# - " + issueNum;
        }
    }
}
