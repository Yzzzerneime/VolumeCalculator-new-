namespace VolumeCalculator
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
            txtFirst = new TextBox();
            txtSecond = new TextBox();
            txtResult = new TextBox();
            cmbOperation = new ComboBox();
            cmbFirstType = new ComboBox();
            cmbSecondType = new ComboBox();
            cmbResultType = new ComboBox();
            SuspendLayout();
            // 
            // txtFirst
            // 
            txtFirst.Location = new Point(62, 12);
            txtFirst.Name = "txtFirst";
            txtFirst.Size = new Size(100, 23);
            txtFirst.TabIndex = 0;
            txtFirst.TextChanged += txtFirst_TextChanged;
            // 
            // txtSecond
            // 
            txtSecond.Location = new Point(62, 41);
            txtSecond.Name = "txtSecond";
            txtSecond.Size = new Size(100, 23);
            txtSecond.TabIndex = 1;
            txtSecond.TextChanged += txtSecond_TextChanged;
            // 
            // txtResult
            // 
            txtResult.Location = new Point(12, 70);
            txtResult.Name = "txtResult";
            txtResult.Size = new Size(150, 23);
            txtResult.TabIndex = 2;
            // 
            // cmbOperation
            // 
            cmbOperation.FormattingEnabled = true;
            cmbOperation.Items.AddRange(new object[] { "+", "-" });
            cmbOperation.Location = new Point(12, 28);
            cmbOperation.Name = "cmbOperation";
            cmbOperation.Size = new Size(44, 23);
            cmbOperation.TabIndex = 3;
            cmbOperation.Text = "+";
            cmbOperation.SelectedIndexChanged += cmbOperation_SelectedIndexChanged;
            // 
            // cmbFirstType
            // 
            cmbFirstType.FormattingEnabled = true;
            cmbFirstType.Location = new Point(168, 12);
            cmbFirstType.Name = "cmbFirstType";
            cmbFirstType.Size = new Size(53, 23);
            cmbFirstType.TabIndex = 4;
            cmbFirstType.SelectedIndexChanged += cmbFirstType_SelectedIndexChanged;
            // 
            // cmbSecondType
            // 
            cmbSecondType.FormattingEnabled = true;
            cmbSecondType.Location = new Point(168, 41);
            cmbSecondType.Name = "cmbSecondType";
            cmbSecondType.Size = new Size(53, 23);
            cmbSecondType.TabIndex = 5;
            cmbSecondType.SelectedIndexChanged += cmbSecondType_SelectedIndexChanged;
            // 
            // cmbResultType
            // 
            cmbResultType.FormattingEnabled = true;
            cmbResultType.Location = new Point(168, 70);
            cmbResultType.Name = "cmbResultType";
            cmbResultType.Size = new Size(53, 23);
            cmbResultType.TabIndex = 6;
            cmbResultType.SelectedIndexChanged += cmbResultType_SelectedIndexChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(233, 109);
            Controls.Add(cmbResultType);
            Controls.Add(cmbSecondType);
            Controls.Add(cmbFirstType);
            Controls.Add(cmbOperation);
            Controls.Add(txtResult);
            Controls.Add(txtSecond);
            Controls.Add(txtFirst);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtFirst;
        private TextBox txtSecond;
        private TextBox txtResult;
        private ComboBox cmbOperation;
        private ComboBox cmbFirstType;
        private ComboBox cmbSecondType;
        private ComboBox cmbResultType;
    }
}
