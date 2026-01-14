using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MunicipalServiceApp
{
    public static class AnnouncementRepository
    {
        // Dictionary where key = Date, value = list of announcements on that date
        public static Dictionary<DateTime, List<string>> AnnouncementsByDate { get; private set; } = new Dictionary<DateTime, List<string>>();

        public static bool SampleAnnouncementsLoaded { get; set; } = false;

        public static void LoadSampleAnnouncements()
        {
            if (SampleAnnouncementsLoaded)
                return;

            AddAnnouncement(DateTime.Now.AddDays(1), "Water supply interruption in Zone 3.");
            AddAnnouncement(DateTime.Now.AddDays(3), "Public consultation meeting on city planning.");
            AddAnnouncement(DateTime.Now.AddDays(5), "Electricity maintenance from 9 AM to 4 PM.");
            AddAnnouncement(DateTime.Now.AddDays(7), "Library summer reading program starts.");
            AddAnnouncement(DateTime.Now.AddDays(2), "Local traffic updates: Road closures at Main Street.");

            SampleAnnouncementsLoaded = true;
        }

        public static void AddAnnouncement(DateTime date, string text)
        {
            if (!AnnouncementsByDate.ContainsKey(date))
                AnnouncementsByDate[date] = new List<string>();

            AnnouncementsByDate[date].Add(text);
        }
    }
}

