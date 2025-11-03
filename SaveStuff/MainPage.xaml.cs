namespace SaveStuff;

public partial class MainPage : ContentPage
{
    

    public MainPage()
    {
        InitializeComponent();
        txtInput.Text = Preferences.Get("Username", "");
        swConfig.IsToggled = (bool)Preferences.Get("SwitchValue",false);
    }


    private void Save_OnClicked(object sender, EventArgs e)
    {
        Preferences.Set("Username",txtInput.Text);
    }

    private void Read_OnClicked(object sender, EventArgs e)
    {
        txtInput.Text = Preferences.Get("Username", "");
    }

    private void Clear_OnClicked(object sender, EventArgs e)
    {
        txtInput.Text = string.Empty;
    }

    private void Switch_OnToggled(object sender, ToggledEventArgs e)
    {
        Preferences.Set("SwitchValue",swConfig.IsToggled);
    }

   
}