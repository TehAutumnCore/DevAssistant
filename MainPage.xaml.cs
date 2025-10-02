using DevAssistant.ViewModels;

namespace DevAssistant;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        BindingContext = new ChatViewModel();
    }
    private void Entry_Completed(object sender, EventArgs e)
    {
        if (BindingContext is DevAssistant.ViewModels.ChatViewModel vm)
        {
            if (vm.SendMessageCommand.CanExecute(null))
                vm.SendMessageCommand.Execute(null);
        }
    }
}
