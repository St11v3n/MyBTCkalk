namespace MyEpicBTCalc
{
    partial class Form1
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
            bitcoinAmountInput = new TextBox();
            btcLabel = new Label();
            currencySelector = new ComboBox();
            label1 = new Label();
            getRate = new Button();
            label2 = new Label();
            bitcoinResultLabel = new Label();
            SuspendLayout();
            // 
            // bitcoinAmountInput
            // 
            bitcoinAmountInput.Location = new Point(51, 50);
            bitcoinAmountInput.Name = "bitcoinAmountInput";
            bitcoinAmountInput.Size = new Size(143, 25);
            bitcoinAmountInput.TabIndex = 0;
            // 
            // btcLabel
            // 
            btcLabel.AutoSize = true;
            btcLabel.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 186);
            btcLabel.ForeColor = SystemColors.ButtonHighlight;
            btcLabel.Location = new Point(51, 29);
            btcLabel.Name = "btcLabel";
            btcLabel.Size = new Size(107, 21);
            btcLabel.TabIndex = 1;
            btcLabel.Text = "Bitcoini kogus";
            // 
            // currencySelector
            // 
            currencySelector.FormattingEnabled = true;
            currencySelector.Items.AddRange(new object[] { "EUR", "USD" });
            currencySelector.Location = new Point(51, 137);
            currencySelector.Name = "currencySelector";
            currencySelector.Size = new Size(143, 25);
            currencySelector.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 186);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(51, 117);
            label1.Name = "label1";
            label1.Size = new Size(88, 21);
            label1.TabIndex = 3;
            label1.Text = "Sihtvaluuta";
            // 
            // getRate
            // 
            getRate.Location = new Point(157, 202);
            getRate.Name = "getRate";
            getRate.Size = new Size(75, 23);
            getRate.TabIndex = 6;
            getRate.Text = "Arvuta";
            getRate.UseVisualStyleBackColor = true;
            getRate.Click += getRate_Click_1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 186);
            label2.ForeColor = SystemColors.ButtonHighlight;
            label2.Location = new Point(32, 444);
            label2.Name = "label2";
            label2.RightToLeft = RightToLeft.No;
            label2.Size = new Size(162, 25);
            label2.TabIndex = 7;
            label2.Text = "Arvutuse tulemus:";
            label2.TextAlign = ContentAlignment.TopCenter;
            // 
            // bitcoinResultLabel
            // 
            bitcoinResultLabel.AutoSize = true;
            bitcoinResultLabel.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 186);
            bitcoinResultLabel.ForeColor = SystemColors.ButtonHighlight;
            bitcoinResultLabel.Location = new Point(32, 478);
            bitcoinResultLabel.Name = "bitcoinResultLabel";
            bitcoinResultLabel.Size = new Size(63, 25);
            bitcoinResultLabel.TabIndex = 5;
            bitcoinResultLabel.Text = "label1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveBorder;
            ClientSize = new Size(235, 510);
            Controls.Add(label2);
            Controls.Add(getRate);
            Controls.Add(bitcoinResultLabel);
            Controls.Add(label1);
            Controls.Add(currencySelector);
            Controls.Add(btcLabel);
            Controls.Add(bitcoinAmountInput);
            Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 186);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox bitcoinAmountInput;
        private Label btcLabel;
        private ComboBox currencySelector;
        private Label label1;
        private Button getRate;
        private Label label2;
        private Label bitcoinResultLabel;
    }
}
