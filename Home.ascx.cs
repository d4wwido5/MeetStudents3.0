using MeetStudents3._0.Controllers;
using System;

namespace MeetStudents3._0
{
    public partial class Home : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadPopularEvents();
                LoadLatestEvents();
                LoadRecommendedEvents();
            }
        }

        private void LoadPopularEvents()
        {
            var popularEvents = EventServices.GetPopularEvents();
            PopularEventsRepeater.DataSource = popularEvents;
            PopularEventsRepeater.DataBind();
        }

        private void LoadLatestEvents()
        {
            var latestEvents = EventServices.GetLatestEvents();
            LatestEventsRepeater.DataSource = latestEvents;
            LatestEventsRepeater.DataBind();
        }

        private void LoadRecommendedEvents()
        {
            if (Session["UserID"] != null)
            {
                int userId = GetCurrentUserId();
                var recommendedEvents = EventServices.GetRecommendedEvents(userId);
                RecommendedEventsRepeater.DataSource = recommendedEvents;
                RecommendedEventsRepeater.DataBind();
            }
        }

        private int GetCurrentUserId()
        {
            // Assuming you have some way to get the current logged-in user's ID
            // This is a placeholder method
            return 1; // Replace with actual logic to get user ID
        }
    }
}