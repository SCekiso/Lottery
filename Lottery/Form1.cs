using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lottery
{
    public partial class Form1 : Form
    {
        // Class-level variables (these stay alive as long as the app is open)
        private Random random = new Random();
        private int attempts = 0;
        private const int  MaxAttempts = 3;
        public Form1()
        {
            InitializeComponent();
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            // 1. Generate the winning number (1 to 20)
            int winningNumber = random.Next(1, 21);
            // 2. Try-Catch for input validation
            try
            {
                int userGuess = int.Parse(txtUserGuess.Text);

                // Check if number is in valid range
                if (userGuess < 1 || userGuess > 20)
                {
                    MessageBox.Show("Please enter a number between 1 and 20.");
                    return; // Stop the code here so it doesn't count as an attempt
                }

                attempts++; // Valid guess, so count the attempt

                // 3. Logic: If-Else to check result
                if (userGuess == winningNumber)
                {
                    lblResult.Text = "JACKPOT WINNER!";
                    lblResult.ForeColor = System.Drawing.Color.Green;
                    btnPlay.Enabled = false; // Stop game if they win
                }
                else
                {
                    lblResult.Text = $"Try Again! (Winning number was {winningNumber})";
                    lblResult.ForeColor = System.Drawing.Color.Red;
                }

                // 4. & 5. Attempt Tracking and Disabling Button
                if (attempts >= MaxAttempts && userGuess != winningNumber)
                {
                    lblResult.Text = "Game Over! 3 attempts used.";
                    btnPlay.Enabled = false; // Disable the button
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Invalid input! Please enter a numeric value.");
            }
        }

   
    }
}
