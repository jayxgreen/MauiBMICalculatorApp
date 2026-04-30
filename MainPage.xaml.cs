namespace MauiBMICalculatorApp;

public partial class MainPage : ContentPage
{
    private string selectedGender = "Male";

    public MainPage()
    {
        InitializeComponent();
        UpdateSliderLabels();
    }

    private void OnMaleTapped(object sender, TappedEventArgs e)
    {
        selectedGender = "Male";
        UpdateGenderHighlight();
    }

    private void OnFemaleTapped(object sender, TappedEventArgs e)
    {
        selectedGender = "Female";
        UpdateGenderHighlight();
    }

    private void OnSliderChanged(object sender, ValueChangedEventArgs e)
    {
        UpdateSliderLabels();
    }

    private void UpdateSliderLabels()
    {
        if (WeightLabel == null || HeightLabel == null)
            return;

        WeightLabel.Text = $"Weight: {WeightSlider.Value:F0} lbs";
        HeightLabel.Text = $"Height: {HeightSlider.Value:F0} inches";
    }

    private void UpdateGenderHighlight()
    {
        bool maleSelected = selectedGender == "Male";

        MaleBorder.Stroke = maleSelected ? Color.FromArgb("#4F46E5") : Color.FromArgb("#CBD5E1");
        MaleBorder.StrokeThickness = maleSelected ? 3 : 2;
        MaleBorder.Opacity = maleSelected ? 1.0 : 0.65;

        FemaleBorder.Stroke = !maleSelected ? Color.FromArgb("#DB2777") : Color.FromArgb("#CBD5E1");
        FemaleBorder.StrokeThickness = !maleSelected ? 3 : 2;
        FemaleBorder.Opacity = !maleSelected ? 1.0 : 0.65;
    }

    private void OnCalculateClicked(object sender, EventArgs e)
    {
        double weight = WeightSlider.Value;
        double height = HeightSlider.Value;

        if (height <= 0 || weight <= 0)
        {
            BmiResultLabel.Text = "BMI: --";
            StatusLabel.Text = "Status: Please choose a height and weight above 0.";
            RecommendationLabel.Text = "Recommendation: Move the sliders to realistic values before calculating.";
            return;
        }

        double bmi = (weight / (height * height)) * 703;
        string status = GetStatus(bmi);
        string recommendation = GetRecommendation(status, bmi, weight, height);

        BmiResultLabel.Text = $"BMI: {bmi:F1}";
        StatusLabel.Text = $"Status: {status} ({selectedGender})";
        RecommendationLabel.Text = $"Recommendation: {recommendation}";
    }

    private string GetStatus(double bmi)
    {
        if (selectedGender == "Male")
        {
            if (bmi < 18.5) return "Underweight";
            if (bmi < 25) return "Normal weight";
            if (bmi < 30) return "Overweight";
            return "Obese";
        }

        if (bmi < 18) return "Underweight";
        if (bmi < 24) return "Normal weight";
        if (bmi < 29) return "Overweight";
        return "Obese";
    }

    private string GetRecommendation(string status, double bmi, double weight, double height)
    {
        return status switch
        {
            "Underweight" => $"At {weight:F0} lbs and {height:F0} inches, try adding balanced meals with protein, healthy carbs, and strength training. Consider speaking with a health professional if weight gain is difficult.",
            "Normal weight" => $"At {weight:F0} lbs and {height:F0} inches, keep your current healthy habits. Continue regular activity, balanced meals, hydration, and good sleep.",
            "Overweight" => $"At {weight:F0} lbs and {height:F0} inches, consider small changes like walking more, reducing sugary drinks, and choosing balanced portions. Focus on steady progress.",
            "Obese" => $"At {weight:F0} lbs and {height:F0} inches, it may help to create a safe plan with a doctor or nutrition professional. Start with low-impact activity and simple meal changes.",
            _ => "Enter your information and calculate your BMI."
        };
    }
}
