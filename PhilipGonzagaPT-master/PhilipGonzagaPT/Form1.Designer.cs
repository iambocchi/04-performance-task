namespace PhilipGonzagaPT
{
    partial class frmGuessWord
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            wordPlaceHolder = new Label();
            InputBox = new TextBox();
            GuessButton = new Button();
            WrongGuessLabel = new Label();
            WrongGuesses = new ListBox();
            SuspendLayout();
            // 
            // wordPlaceHolder
            // 
            wordPlaceHolder.BackColor = Color.DarkSeaGreen;
            wordPlaceHolder.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            wordPlaceHolder.ForeColor = Color.White;
            wordPlaceHolder.Location = new Point(80, 87);
            wordPlaceHolder.Name = "wordPlaceHolder";
            wordPlaceHolder.Size = new Size(330, 70);
            wordPlaceHolder.TabIndex = 0;
            wordPlaceHolder.Text = "PlaceHolder";
            wordPlaceHolder.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // InputBox
            // 
            InputBox.Font = new Font("Segoe UI", 14F);
            InputBox.Location = new Point(80, 171);
            InputBox.Name = "InputBox";
            InputBox.Size = new Size(330, 32);
            InputBox.TabIndex = 1;
            // 
            // GuessButton
            // 
            GuessButton.BackColor = Color.DarkSeaGreen;
            GuessButton.FlatStyle = FlatStyle.Flat;
            GuessButton.ForeColor = Color.White;
            GuessButton.Location = new Point(184, 209);
            GuessButton.Name = "GuessButton";
            GuessButton.Size = new Size(124, 39);
            GuessButton.TabIndex = 2;
            GuessButton.Text = "Guess";
            GuessButton.UseVisualStyleBackColor = false;
            GuessButton.Click += GuessButton_Click;
            // 
            // WrongGuessLabel
            // 
            WrongGuessLabel.BackColor = Color.DarkSeaGreen;
            WrongGuessLabel.Font = new Font("Segoe UI", 12F);
            WrongGuessLabel.ForeColor = Color.White;
            WrongGuessLabel.Location = new Point(508, 69);
            WrongGuessLabel.Name = "WrongGuessLabel";
            WrongGuessLabel.Size = new Size(238, 31);
            WrongGuessLabel.TabIndex = 3;
            WrongGuessLabel.Text = "Wrong Guesses";
            WrongGuessLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // WrongGuesses
            // 
            WrongGuesses.FormattingEnabled = true;
            WrongGuesses.ItemHeight = 15;
            WrongGuesses.Location = new Point(508, 103);
            WrongGuesses.Name = "WrongGuesses";
            WrongGuesses.Size = new Size(238, 214);
            WrongGuesses.TabIndex = 4;
            // 
            // frmGuessWord
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(WrongGuesses);
            Controls.Add(WrongGuessLabel);
            Controls.Add(GuessButton);
            Controls.Add(InputBox);
            Controls.Add(wordPlaceHolder);
            Name = "frmGuessWord";
            Text = "Guess The Word";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label wordPlaceHolder;
        private TextBox InputBox;
        private Button GuessButton;
        private Label WrongGuessLabel;
        private ListBox WrongGuesses;
    }
}
