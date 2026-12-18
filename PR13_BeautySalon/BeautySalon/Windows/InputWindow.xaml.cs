using System.Windows;

namespace BeautySalon
{
    public partial class InputWindow : Window
    {
        public string Result;

        public InputWindow(string title, string text)
        {
            InitializeComponent();
            TitleText.Text = title;
            InputBox.Text = text;
            InputBox.Focus();
            InputBox.SelectAll();
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            if (InputBox.Text.Trim() == "")
            {
                MessageBox.Show("Поле не должно быть пустым");
                return;
            }
            Result = InputBox.Text.Trim();
            DialogResult = true;
        }
    }
}
