using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO.Pipes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PasswordStrengthAutenticator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        bool hasCaptial;
        bool hasLowercase;
        bool hasNumber;
        bool hasSymbol;
        bool hasTwelvePlus;


        private void userinput_TextChanged(object sender, EventArgs e)
        {
            userinput.UseSystemPasswordChar = true;
            //reset values
            passStrengthBar.Value = 0;
            containsCapital.Checked = false;
            containsSymbol.Checked = false;
            containsLowercase.Checked = false;
            containsNumber.Checked = false;
            twelvePlusLetters.Checked = false;
            containsSymbol.BackColor = Color.LightSlateGray;
            containsCapital.BackColor = Color.LightSlateGray;
            containsLowercase.BackColor = Color.LightSlateGray;
            containsNumber.BackColor = Color.LightSlateGray;
            twelvePlusLetters.BackColor = Color.LightSlateGray;
            string stringUserInput = userinput.Text;
            passAdvice.Text = "Waiting";


            // strength checker 
            if (stringUserInput.Any(char.IsSymbol) || stringUserInput.Any(char.IsPunctuation)){
                containsSymbol.Checked = true;
                containsSymbol.BackColor = Color.LimeGreen;
                passStrengthBar.Value += 20;
            }
            if (stringUserInput.Any(char.IsUpper))
            {
                containsCapital.Checked = true;
                containsCapital.BackColor = Color.LimeGreen;
                passStrengthBar.Value += 20;
            }
            if (stringUserInput.Any(char.IsLower))
            {
                containsLowercase.Checked = true;
                containsLowercase.BackColor = Color.LimeGreen;
                passStrengthBar.Value += 20;
            }
            if (stringUserInput.Any(char.IsNumber))
            {
                containsNumber.Checked = true;
                containsNumber.BackColor = Color.LimeGreen;
                passStrengthBar.Value += 20;

            }
            if (stringUserInput.Length >= 12)
            {
                twelvePlusLetters.Checked = true;
                twelvePlusLetters.BackColor = Color.LimeGreen;
                passStrengthBar.Value += 20;

            }

            // Progress bar text
            if (passStrengthBar.Value == 0)
            {
                howStrong.Text = "No Password?";
            }
            else if (passStrengthBar.Value < 30)
            {
                howStrong.Text = "Weak";
            }
            else if (passStrengthBar.Value < 60)
            {
                howStrong.Text = "Better";
            }
            else if (passStrengthBar.Value < 90)
            {
                howStrong.Text = "Getting there";
            }
            else
            {
                howStrong.Text = "Great Job";
            }
            
            // How long would take to crack math
            int amountOfPossChar = 0;
            
            if (containsSymbol.Checked) { amountOfPossChar += 32;  }
            if (containsCapital.Checked) { amountOfPossChar += 26;  }
            if (containsLowercase.Checked) { amountOfPossChar += 26;  }
            if (containsNumber.Checked) { amountOfPossChar += 10; }

            double amountOfPossComb = Math.Pow(amountOfPossChar, (stringUserInput.Length));
            double guessPerSec = 1000000000;
            double estTimeToCrack = amountOfPossComb / 2 / guessPerSec;
            passAdvice.Text = estTimeToCrack.ToString();

            //Convert seconds
            double seconds = estTimeToCrack;

            double years = Math.Floor(seconds / (60 * 60 * 24 * 365));
            seconds %= (60 * 60 * 24 * 365);

            double months = Math.Floor(seconds / (60 * 60 * 24 * 30));
            seconds %= (60 * 60 * 24 * 30);

            double weeks = Math.Floor(seconds / (60 * 60 * 24 * 7));
            seconds %= (60 * 60 * 24 * 7);

            double days = Math.Floor(seconds / (60 * 60 * 24));
            seconds %= (60 * 60 * 24);

            double hours = Math.Floor(seconds / (60 * 60));
            seconds %= (60 * 60);

            double minutes = Math.Floor(seconds / 60);
            seconds %= 60;

            passAdvice.Text = ($"This would take the average hacker \n{years} year(s), {months} month(s), {weeks} week(s), {days} day(s), {hours} hour(s), {minutes} minute(s), {Math.Ceiling(seconds)} second(s),\nto crack");
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void showPass_Click(object sender, EventArgs e)
        {
            if (userinput.UseSystemPasswordChar)
            {
                userinput.UseSystemPasswordChar = false;
            }
            else
            {
                userinput.UseSystemPasswordChar = true;
            }
        }
    }
}
