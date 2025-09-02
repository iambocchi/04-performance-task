using System.Collections;
using System.Text;
using System.Text.RegularExpressions;

namespace PhilipGonzagaPT
{
    public partial class frmGuessWord : Form
    {
        ArrayList words = new ArrayList() { "laptop", "desktop", "mobile"};
        string word;
        StringBuilder Input = new StringBuilder();
        public frmGuessWord()
        {
            InitializeComponent();
            Random rand = new Random();
            int index = rand.Next(words.Count);
            word = (string) words[index];
            wordPlaceHolder.Text = Regex.Replace(word, @"(?<=.)(.*)(?=.)", m => new string('*', m.Length));
        }

        private void GuessButton_Click(object sender, EventArgs e)
        {
            Input.Append(InputBox.Text);
            if (word.Equals(Input.ToString().ToLower().Trim())) 
            {
                wordPlaceHolder.Text = word;
                MessageBox.Show("Congratulations! You guessed the word.");
                Application.Restart();
            } else
            {
                MessageBox.Show("Sorry, that's not correct. Try again!");
                WrongGuesses.Items.Add(Input.ToString());
                Input.Clear();
            }
        }
    }
}
