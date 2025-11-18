namespace EventPlayground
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
            btnChangeColor = new Button();
            btnChangeText = new Button();
            lblDisplay = new Label();
            cmbColors = new ComboBox();
            SuspendLayout();
            // 
            // btnChangeColor
            // 
            btnChangeColor.Location = new Point(30, 150);
            btnChangeColor.Name = "btnChangeColor";
            btnChangeColor.Size = new Size(148, 35);
            btnChangeColor.TabIndex = 0;
            btnChangeColor.Text = "Change Color";
            btnChangeColor.UseVisualStyleBackColor = true;
            // 
            // btnChangeText
            // 
            btnChangeText.Location = new Point(589, 160);
            btnChangeText.Name = "btnChangeText";
            btnChangeText.Size = new Size(143, 34);
            btnChangeText.TabIndex = 1;
            btnChangeText.Text = "Change Text";
            btnChangeText.UseVisualStyleBackColor = true;
            // 
            // lblDisplay
            // 
            lblDisplay.AutoSize = true;
            lblDisplay.Location = new Point(308, 19);
            lblDisplay.Name = "lblDisplay";
            lblDisplay.Size = new Size(196, 25);
            lblDisplay.TabIndex = 2;
            lblDisplay.Text = "Welcome to Events Lab";
            // 
            // cmbColors
            // 
            cmbColors.FormattingEnabled = true;
            cmbColors.Items.AddRange(new object[] { "Red", "Green", "Blue" });
            cmbColors.Location = new Point(30, 257);
            cmbColors.Name = "cmbColors";
            cmbColors.Size = new Size(182, 33);
            cmbColors.TabIndex = 3;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(cmbColors);
            Controls.Add(lblDisplay);
            Controls.Add(btnChangeText);
            Controls.Add(btnChangeColor);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnChangeColor;
        private Button btnChangeText;
        private Label lblDisplay;
        private ComboBox cmbColors;
    }
}