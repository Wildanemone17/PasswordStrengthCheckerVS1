namespace PasswordStrengthAutenticator
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.howStrong = new System.Windows.Forms.Label();
            this.roundedPanel1 = new RoundedPanel();
            this.showPass = new System.Windows.Forms.Button();
            this.userinput = new System.Windows.Forms.TextBox();
            this.passAdvice = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.passStrengthBar = new System.Windows.Forms.ProgressBar();
            this.label2 = new System.Windows.Forms.Label();
            this.containsLowercase = new System.Windows.Forms.CheckBox();
            this.label1 = new System.Windows.Forms.Label();
            this.twelvePlusLetters = new System.Windows.Forms.CheckBox();
            this.containsSymbol = new System.Windows.Forms.CheckBox();
            this.containsNumber = new System.Windows.Forms.CheckBox();
            this.containsCapital = new System.Windows.Forms.CheckBox();
            this.roundedPanel2 = new RoundedPanel();
            this.roundedPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // howStrong
            // 
            this.howStrong.AutoSize = true;
            this.howStrong.Location = new System.Drawing.Point(26, 203);
            this.howStrong.Name = "howStrong";
            this.howStrong.Size = new System.Drawing.Size(76, 13);
            this.howStrong.TabIndex = 13;
            this.howStrong.Text = "No Password?";
            this.howStrong.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // roundedPanel1
            // 
            this.roundedPanel1.BackColor = System.Drawing.SystemColors.WindowFrame;
            this.roundedPanel1.Controls.Add(this.howStrong);
            this.roundedPanel1.Controls.Add(this.showPass);
            this.roundedPanel1.Controls.Add(this.userinput);
            this.roundedPanel1.Controls.Add(this.passAdvice);
            this.roundedPanel1.Controls.Add(this.label3);
            this.roundedPanel1.Controls.Add(this.passStrengthBar);
            this.roundedPanel1.Controls.Add(this.label2);
            this.roundedPanel1.Controls.Add(this.containsLowercase);
            this.roundedPanel1.Controls.Add(this.label1);
            this.roundedPanel1.Controls.Add(this.twelvePlusLetters);
            this.roundedPanel1.Controls.Add(this.containsSymbol);
            this.roundedPanel1.Controls.Add(this.containsNumber);
            this.roundedPanel1.Controls.Add(this.containsCapital);
            this.roundedPanel1.CornerRadius = 20;
            this.roundedPanel1.Location = new System.Drawing.Point(91, 90);
            this.roundedPanel1.Name = "roundedPanel1";
            this.roundedPanel1.Size = new System.Drawing.Size(750, 348);
            this.roundedPanel1.TabIndex = 15;
            // 
            // showPass
            // 
            this.showPass.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.showPass.Location = new System.Drawing.Point(403, 167);
            this.showPass.Name = "showPass";
            this.showPass.Size = new System.Drawing.Size(41, 23);
            this.showPass.TabIndex = 13;
            this.showPass.Text = "View";
            this.showPass.UseVisualStyleBackColor = true;
            this.showPass.Click += new System.EventHandler(this.showPass_Click);
            // 
            // userinput
            // 
            this.userinput.Font = new System.Drawing.Font("Times New Roman", 19.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.userinput.Location = new System.Drawing.Point(28, 159);
            this.userinput.Margin = new System.Windows.Forms.Padding(2);
            this.userinput.Name = "userinput";
            this.userinput.Size = new System.Drawing.Size(421, 38);
            this.userinput.TabIndex = 0;
            this.userinput.TextChanged += new System.EventHandler(this.userinput_TextChanged);
            // 
            // passAdvice
            // 
            this.passAdvice.AutoSize = true;
            this.passAdvice.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.passAdvice.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.passAdvice.Location = new System.Drawing.Point(28, 249);
            this.passAdvice.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.passAdvice.Name = "passAdvice";
            this.passAdvice.Size = new System.Drawing.Size(48, 13);
            this.passAdvice.TabIndex = 11;
            this.passAdvice.Text = "Waiting";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Baskerville Old Face", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(279, 79);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(267, 18);
            this.label3.TabIndex = 1;
            this.label3.Text = "and see how long it would take to crack it";
            // 
            // passStrengthBar
            // 
            this.passStrengthBar.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.passStrengthBar.ForeColor = System.Drawing.Color.Crimson;
            this.passStrengthBar.Location = new System.Drawing.Point(28, 219);
            this.passStrengthBar.Margin = new System.Windows.Forms.Padding(2);
            this.passStrengthBar.Name = "passStrengthBar";
            this.passStrengthBar.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.passStrengthBar.Size = new System.Drawing.Size(350, 15);
            this.passStrengthBar.TabIndex = 10;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.SystemColors.WindowFrame;
            this.label2.Font = new System.Drawing.Font("Baskerville Old Face", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label2.Location = new System.Drawing.Point(70, 25);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(603, 54);
            this.label2.TabIndex = 0;
            this.label2.Text = "Create a STRONG password";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // containsLowercase
            // 
            this.containsLowercase.AutoSize = true;
            this.containsLowercase.BackColor = System.Drawing.Color.Transparent;
            this.containsLowercase.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.containsLowercase.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.containsLowercase.Location = new System.Drawing.Point(481, 230);
            this.containsLowercase.Margin = new System.Windows.Forms.Padding(2);
            this.containsLowercase.Name = "containsLowercase";
            this.containsLowercase.Size = new System.Drawing.Size(217, 25);
            this.containsLowercase.TabIndex = 12;
            this.containsLowercase.Text = "Contains a Lowercase letter";
            this.containsLowercase.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.SystemColors.Menu;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(28, 128);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(189, 25);
            this.label1.TabIndex = 1;
            this.label1.Text = "Enter Password here:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // twelvePlusLetters
            // 
            this.twelvePlusLetters.AutoSize = true;
            this.twelvePlusLetters.BackColor = System.Drawing.Color.Transparent;
            this.twelvePlusLetters.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.twelvePlusLetters.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.twelvePlusLetters.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.twelvePlusLetters.Location = new System.Drawing.Point(481, 130);
            this.twelvePlusLetters.Margin = new System.Windows.Forms.Padding(2);
            this.twelvePlusLetters.Name = "twelvePlusLetters";
            this.twelvePlusLetters.Size = new System.Drawing.Size(157, 25);
            this.twelvePlusLetters.TabIndex = 6;
            this.twelvePlusLetters.Text = "Has 12+ Charaters";
            this.twelvePlusLetters.UseVisualStyleBackColor = false;
            // 
            // containsSymbol
            // 
            this.containsSymbol.AutoSize = true;
            this.containsSymbol.BackColor = System.Drawing.Color.Transparent;
            this.containsSymbol.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.containsSymbol.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.containsSymbol.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.containsSymbol.Location = new System.Drawing.Point(481, 155);
            this.containsSymbol.Margin = new System.Windows.Forms.Padding(2);
            this.containsSymbol.Name = "containsSymbol";
            this.containsSymbol.Size = new System.Drawing.Size(226, 25);
            this.containsSymbol.TabIndex = 7;
            this.containsSymbol.Text = "Contains at least one symbol";
            this.containsSymbol.UseVisualStyleBackColor = false;
            // 
            // containsNumber
            // 
            this.containsNumber.AutoSize = true;
            this.containsNumber.BackColor = System.Drawing.Color.Transparent;
            this.containsNumber.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.containsNumber.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.containsNumber.Location = new System.Drawing.Point(481, 205);
            this.containsNumber.Margin = new System.Windows.Forms.Padding(2);
            this.containsNumber.Name = "containsNumber";
            this.containsNumber.Size = new System.Drawing.Size(162, 25);
            this.containsNumber.TabIndex = 9;
            this.containsNumber.Text = "Contains a Number";
            this.containsNumber.UseVisualStyleBackColor = false;
            // 
            // containsCapital
            // 
            this.containsCapital.AutoSize = true;
            this.containsCapital.BackColor = System.Drawing.Color.Transparent;
            this.containsCapital.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.containsCapital.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.containsCapital.Location = new System.Drawing.Point(481, 180);
            this.containsCapital.Margin = new System.Windows.Forms.Padding(2);
            this.containsCapital.Name = "containsCapital";
            this.containsCapital.Size = new System.Drawing.Size(192, 25);
            this.containsCapital.TabIndex = 8;
            this.containsCapital.Text = "Contains a Capital letter";
            this.containsCapital.UseVisualStyleBackColor = false;
            // 
            // roundedPanel2
            // 
            this.roundedPanel2.BackColor = System.Drawing.Color.Blue;
            this.roundedPanel2.CornerRadius = 20;
            this.roundedPanel2.Location = new System.Drawing.Point(89, 88);
            this.roundedPanel2.Name = "roundedPanel2";
            this.roundedPanel2.Size = new System.Drawing.Size(755, 353);
            this.roundedPanel2.TabIndex = 16;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDark;
            this.ClientSize = new System.Drawing.Size(930, 542);
            this.Controls.Add(this.roundedPanel1);
            this.Controls.Add(this.roundedPanel2);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.roundedPanel1.ResumeLayout(false);
            this.roundedPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TextBox userinput;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox twelvePlusLetters;
        private System.Windows.Forms.CheckBox containsSymbol;
        private System.Windows.Forms.CheckBox containsCapital;
        private System.Windows.Forms.CheckBox containsNumber;
        private System.Windows.Forms.ProgressBar passStrengthBar;
        private System.Windows.Forms.Label passAdvice;
        private System.Windows.Forms.CheckBox containsLowercase;
        private System.Windows.Forms.Label howStrong;
        private RoundedPanel roundedPanel1;
        private RoundedPanel roundedPanel2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button showPass;
    }
}

