using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WordTypingGame
{
    public partial class Form1 : Form
    {
      
        private string[] words = {
            "Дом", "Холодильник", "Группа",
             "Форма", 
        };

        private Random random = new Random();
        private int correctCount = 0;
        private int incorrectCount = 0;
        private string currentWord = "";

        private Label lblCorrect;
        private Label lblIncorrect;
        private Label lblCurrentWord;
        private TextBox textBoxInput;
        private Label lblInstruction;

        public Form1()
        {
          
            InitializeGame();
        }

        private void InitializeComponent()
        {
          
            this.lblCorrect = new Label();
            this.lblIncorrect = new Label();
            this.lblCurrentWord = new Label();
            this.textBoxInput = new TextBox();
            this.lblInstruction = new Label();
            this.SuspendLayout();

            // 
            // lblCorrect
            // 
            this.lblCorrect.AutoSize = true;
            this.lblCorrect.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(204)));
            this.lblCorrect.Location = new Point(20, 20);
            this.lblCorrect.Name = "lblCorrect";
            this.lblCorrect.Size = new Size(140, 17);
            this.lblCorrect.TabIndex = 0;
            this.lblCorrect.Text = "Правильных слов: 0";
            // 
            // lblIncorrect
            // 
            this.lblIncorrect.AutoSize = true;
            this.lblIncorrect.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(204)));
            this.lblIncorrect.Location = new Point(200, 20);
            this.lblIncorrect.Name = "lblIncorrect";
            this.lblIncorrect.Size = new Size(150, 17);
            this.lblIncorrect.TabIndex = 1;
            this.lblIncorrect.Text = "Неправильных слов: 0";
            // 
            // lblCurrentWord
            // 
            this.lblCurrentWord.AutoSize = true;
            this.lblCurrentWord.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(204)));
            this.lblCurrentWord.Location = new Point(150, 80);
            this.lblCurrentWord.Name = "lblCurrentWord";
            this.lblCurrentWord.Size = new Size(100, 26);
            this.lblCurrentWord.TabIndex = 2;
            this.lblCurrentWord.Text = "СЛОВО";
            this.lblCurrentWord.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // textBoxInput
            // 
            this.textBoxInput.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(204)));
            this.textBoxInput.Location = new Point(100, 130);
            this.textBoxInput.Name = "textBoxInput";
            this.textBoxInput.Size = new Size(200, 23);
            this.textBoxInput.TabIndex = 3;
            // 
            // lblInstruction
            // 
            this.lblInstruction.AutoSize = true;
            this.lblInstruction.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(204)));
            this.lblInstruction.ForeColor = Color.Gray;
            this.lblInstruction.Location = new Point(100, 160);
            this.lblInstruction.Name = "lblInstruction";
            this.lblInstruction.Size = new Size(200, 15);
            this.lblInstruction.TabIndex = 4;
            this.lblInstruction.Text = "Нажмите Enter чтобы ввести слово";
            // 
            // Form1
            // 
            this.ClientSize = new Size(400, 250);
            this.Controls.Add(this.lblInstruction);
            this.Controls.Add(this.textBoxInput);
            this.Controls.Add(this.lblCurrentWord);
            this.Controls.Add(this.lblIncorrect);
            this.Controls.Add(this.lblCorrect);
            this.Name = "Form1";
            this.Text = "Игра набора слов";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void InitializeGame()
        {
           
            correctCount = 0;
            incorrectCount = 0;

            lblCorrect.Text = "Правильных слов: 0";
            lblIncorrect.Text = "Неправильных слов: 0";
            lblInstruction.Text = "Нажмите Enter чтобы ввести слово";

         
            textBoxInput.KeyDown += new KeyEventHandler(TextBoxInput_KeyDown);

       
            GenerateNewWord();

         
            textBoxInput.Focus();
        }

        private void GenerateNewWord()
        {
            currentWord = words[random.Next(words.Length)];
            lblCurrentWord.Text = currentWord;
            textBoxInput.Text = "";
            textBoxInput.Focus();
        }

        private void TextBoxInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                CheckWord();
                e.Handled = true;
                e.SuppressKeyPress = true; 
            }
        }

        private void CheckWord()
        {
            string userInput = textBoxInput.Text.Trim().ToUpper();

            if (userInput == currentWord)
            {
                correctCount++;
                lblCorrect.Text = $"Правильных слов: {correctCount}";
            }
            else
            {
                incorrectCount++;
                lblIncorrect.Text = $"Неправильных слов: {incorrectCount}";
            }

            GenerateNewWord();
        }
    }
}