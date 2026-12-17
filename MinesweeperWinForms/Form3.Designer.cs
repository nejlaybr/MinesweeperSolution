namespace MinesweeperWinForms
{
    partial class Form3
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblWinnerName = new Label();
            txtWinnerName = new TextBox();
            btnSubmit = new Button();
            lblConratulations = new Label();
            SuspendLayout();
            // 
            // lblWinnerName
            // 
            lblWinnerName.AutoSize = true;
            lblWinnerName.Location = new Point(134, 218);
            lblWinnerName.Name = "lblWinnerName";
            lblWinnerName.Size = new Size(199, 32);
            lblWinnerName.TabIndex = 0;
            lblWinnerName.Text = "Enter Your Name:";
            // 
            // txtWinnerName
            // 
            txtWinnerName.Location = new Point(124, 289);
            txtWinnerName.Name = "txtWinnerName";
            txtWinnerName.Size = new Size(200, 39);
            txtWinnerName.TabIndex = 1;
            // 
            // btnSubmit
            // 
            btnSubmit.Location = new Point(124, 388);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(150, 46);
            btnSubmit.TabIndex = 2;
            btnSubmit.Text = "Submit";
            btnSubmit.UseVisualStyleBackColor = true;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // lblConratulations
            // 
            lblConratulations.AutoSize = true;
            lblConratulations.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblConratulations.Location = new Point(124, 118);
            lblConratulations.Name = "lblConratulations";
            lblConratulations.Size = new Size(423, 45);
            lblConratulations.TabIndex = 3;
            lblConratulations.Text = "Congratulations! You Won!";
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lblConratulations);
            Controls.Add(btnSubmit);
            Controls.Add(txtWinnerName);
            Controls.Add(lblWinnerName);
            Name = "Form3";
            Size = new Size(1183, 1074);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblWinnerName;
        private TextBox txtWinnerName;
        private Button btnSubmit;
        private Label lblConratulations;
    }
}
