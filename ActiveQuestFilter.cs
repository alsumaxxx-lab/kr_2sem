using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp52
{
    internal class ActiveQuestFilter : IFilter<Quest>
    {
        public bool IsMatch(Quest quest)
        {
            return quest.Status == "Active";
        }
    }

}
