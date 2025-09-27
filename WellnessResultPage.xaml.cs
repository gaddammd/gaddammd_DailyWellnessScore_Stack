namespace gaddammd_DailyWellnessScore_Stack;

public partial class WellnessResultPage : ContentPage
{
    double sleepHours;
    int stressLevel;
    double activityMinutes;
    string gender;
    double wellnessScore;
    string status;
    public WellnessResultPage(double sleepHours, int stressLevel, double activityMinutes, string gender)
    {

        InitializeComponent();

        this.sleepHours = sleepHours;
        this.stressLevel = stressLevel;
        this.activityMinutes = activityMinutes;
        this.gender = gender;
        // Display the results
        wellnessScore = (double)CalculateWellnessScore(sleepHours, stressLevel, activityMinutes);
        if (wellnessScore > 100) wellnessScore = 100;
        else if (wellnessScore < 0) wellnessScore = 0;
        LblWellnessScore.Text = wellnessScore.ToString();
        status = CalculateStatus(wellnessScore).ToString();
        LblStatus.Text = status;
    }

    private object CalculateStatus(double wellnessScore)
    {
        if (wellnessScore >= 80 && wellnessScore <= 100)
            return "Excellent";
        else if (wellnessScore >= 60 && wellnessScore < 80)
            return "Good";
        else if (wellnessScore >= 40 && wellnessScore < 60)
            return "Fair";
        else
            return "Poor";
    }

    private object CalculateWellnessScore(double sleepHours, int stressLevel, double activityMinutes)
    {
        // Simple formula to calculate wellness score
        double score = (sleepHours * 8) - (stressLevel * 5) + (activityMinutes * 0.5);
        return score;
    }

    private void Button_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new RecommendationsPage(status, gender));
    }

        private void Button_Clicked_1(object sender, EventArgs e)
    {
        Navigation.PopAsync();
    }
}
