using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelLibrary.Utility
{
    public class CollectionTool
    {
        public static T GetRandom<T>(List<T> items)
        {
            Random random = new Random();
            var index = random.Next(0, items.Count);
            return items[index];
        }
    }
}
