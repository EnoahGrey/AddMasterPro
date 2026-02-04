namespace AddMaster;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        Title = "Add Master Pro";
    }
    private void Clear_OnClicked(object sender, EventArgs e)
    {
        txtFirstNumber.Text = string.Empty;
        txtSecondNumber.Text = string.Empty;
        lblDisplayResult.Text = "0";
    }
    private void Add_OnClicked(object sender, EventArgs e)
    {
        double dblFirstNumber, dblSecondNumber;
        Double.TryParse(txtFirstNumber.Text, out dblFirstNumber);
        Double.TryParse(txtSecondNumber.Text, out dblSecondNumber);

        lblDisplayResult.Text = (dblFirstNumber + dblSecondNumber).ToString();
    }
}