using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FallingLettersGame
{
    public partial class Form1 : Form
    {
        Random rnd = new Random();
        Label[] letterBoxes;
        int score = 0;
        int speedLevel = 0;   // speed increases every +5 score

        public Form1()
        {
            InitializeComponent();
            letterBoxes = new Label[] { lbl1, lbl2, lbl3 };
            ResetLetters();
        }

        private void ResetLetters()
        {
            foreach (Label lbl in letterBoxes)
            {
                ResetSingleLabel(lbl);
            }
        }

        private void ResetSingleLabel(Label lbl)
        {
            lbl.Text = RandomLetter().ToString();
            lbl.Left = rnd.Next(0, gameArea.Width - lbl.Width);
            lbl.Top = 0;
        }

        private char RandomLetter()
        {
            return (char)rnd.Next('A', 'Z' + 1);
        }

        private void timerMove_Tick(object sender, EventArgs e)
        {
            foreach (Label lbl in letterBoxes)
            {
                lbl.Top += 5; // movement speed

                // Reached bottom
                if (lbl.Top + lbl.Height >= gameArea.Height)
                {
                    score -= 5;
                    UpdateScore();

                    ResetSingleLabel(lbl);

                    if (score < 0)
                    {
                        EndGame();
                        return;
                    }
                }
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            char keyPressed = Char.ToUpper((char)e.KeyValue);

            bool foundMatch = false;

            foreach (Label lbl in letterBoxes)
            {
                if (lbl.Text == keyPressed.ToString())
                {
                    foundMatch = true;

                    score += 1;
                    UpdateScore();
                    ResetSingleLabel(lbl);

                    // Increase speed every +5 points
                    if (score / 5 > speedLevel)
                    {
                        speedLevel = score / 5;
                        timerMove.Interval = Math.Max(10, timerMove.Interval - 50);
                    }

                    return;
                }
            }

            // No match
            score -= 1;
            UpdateScore();

            if (score < 0)
            {
                EndGame();
            }
        }

        private void UpdateScore()
        {
            lblScore.Text = $"Score: {score}";
        }

        private void EndGame()
        {
            timerMove.Stop();
            MessageBox.Show("Game Over! Your score went below zero.");
            this.Close();
        }
    }
}
