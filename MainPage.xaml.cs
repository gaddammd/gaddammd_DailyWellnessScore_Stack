namespace gaddammd_DailyWellnessScore_Stack;

public partial class MainPage : ContentPage
{
    string gender;
    public MainPage()
    {
        InitializeComponent();
    }
    
        private void MaleTapped(object sender, TappedEventArgs e)
    {
        gender = "Male";
        HighlightBorder(MaleBorder);
    }

    private void FemaleTapped(object sender, TappedEventArgs e)
    {
        gender = "Female";
        HighlightBorder(FemaleBorder);
    }

    private void HighlightBorder(Border selectedBorder)
    {
        // Reset all borders to transparent
        MaleBorder.Stroke = Colors.Transparent;
        FemaleBorder.Stroke = Colors.Transparent;

        // Highlight the selected border
        selectedBorder.Stroke = Colors.DeepSkyBlue; 
    }

    private void OnCalculateButtonClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(gender))
        {
            DisplayAlert("Missing Information", "Please select your gender to continue.", "OK");
            return; // Stop the method execution
        }
        double sleepHours = double.Parse(LblSleepHours.Text);
        int stressLevel = int.Parse(LblStressLevel.Text);
        double activityMinutes = double.Parse(LblActivityMinutes.Text);
        Navigation.PushAsync(new WellnessResultPage(sleepHours, stressLevel, activityMinutes, gender));
    }
}