using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MunicipalServiceApp
{
    public static class EventRepository
    {
        public static SortedDictionary<DateTime, List<Event>> EventsByDate = new SortedDictionary<DateTime, List<Event>>();
        public static HashSet<string> Categories = new HashSet<string>();
        public static Queue<Event> UpcomingEvents = new Queue<Event>();

        
        public static List<string> SearchHistory = new List<string>();

        
        public static Dictionary<string, int> CategorySearchCount = new Dictionary<string, int>();
        public static Dictionary<DateTime, int> DateSearchCount = new Dictionary<DateTime, int>();
        public static bool SampleEventsLoaded = false;
    }
}
