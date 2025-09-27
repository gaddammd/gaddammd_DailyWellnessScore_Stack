namespace gaddammd_DailyWellnessScore_Stack;

public partial class RecommendationsPage : ContentPage
{
    public RecommendationsPage(string status, string gender)
    {
        InitializeComponent();
            if(status == "Excellent")
            {
                LblRecommendations.Text = gender == "Male" ? "Maintain routine; include resistance training 2–3×/week; ensure protein intake across meals." : "Keep strong habits; add yoga/pilates for recovery; prioritize calcium + vitamin D intake.";
            }
            else if(status == "Good")
            {
                LblRecommendations.Text = gender == "Male" ? "Earlier bedtime for recovery; add 15 min light cardio/stretching; maintain hydration." : "Balanced breakfast; add 15 min walking; focus on iron-rich foods if feeling low.";
            }
            else if(status == "Fair")
            {
                LblRecommendations.Text = gender == "Male" ? "Aim for +1 hour sleep; reduce caffeine after noon; schedule light mobility/easy walk." : "Improve sleep consistency; reduce evening screen time; add calming routines (meditation/journaling).";
            }
            else // Poor
            {
                LblRecommendations.Text = gender == "Male" ? "Rest today; avoid strenuous workouts; hydrate and take 20–30 min gentle walk." : "Prioritize rest/self-care; short nap if possible; gentle yoga/stretching only.";
            }
            
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            Navigation.PopToRootAsync();
        }

            private void Button_Clicked_1(object sender, EventArgs e)
        {
            Navigation.PopAsync();
        }
}
