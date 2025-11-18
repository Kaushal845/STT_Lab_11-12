using System;
using System.Drawing;
using System.Windows.Forms;

namespace EventPlayground
{
    public partial class Form1 : Form
    {
        private EventPublisher publisher;

        public Form1()
        {
            InitializeComponent();

            publisher = new EventPublisher();

            // ------- MULTIPLE SUBSCRIBERS -------
            publisher.ColorChangedEvent += UpdateLabelColor;
            publisher.ColorChangedEvent += ShowNotification;

            publisher.TextChangedEvent += UpdateLabelText;

            // ------- UI Setup -------
            cmbColors.Items.Add("Red");
            cmbColors.Items.Add("Green");
            cmbColors.Items.Add("Blue");
            cmbColors.SelectedIndex = 0;

            btnChangeColor.Click += BtnChangeColor_Click;
            btnChangeText.Click += BtnChangeText_Click;
        }

        private void BtnChangeColor_Click(object? sender, EventArgs e)
        {
            string? color = cmbColors.SelectedItem?.ToString();
            if (color != null)
            {
                publisher.RaiseColorChanged(color);
            }
        }

        private void BtnChangeText_Click(object? sender, EventArgs e)
        {
            string newText = "Updated at: " + DateTime.Now.ToString("dddd, dd MMM yyyy HH:mm:ss");
            publisher.RaiseTextChanged(newText);
        }

        // =======================
        // SUBSCRIBERS
        // MUST MATCH THE DELEGATE SIGNATURE EXACTLY:
        // (object sender, ColorEventArgs e)
        // =======================

        private void UpdateLabelColor(object sender, ColorEventArgs e)
        {
            switch (e.SelectedColor)
            {
                case "Red": lblDisplay.ForeColor = Color.Red; break;
                case "Green": lblDisplay.ForeColor = Color.Green; break;
                case "Blue": lblDisplay.ForeColor = Color.Blue; break;
            }
        }

        private void ShowNotification(object sender, ColorEventArgs e)
        {
            MessageBox.Show("Color selected: " + e.SelectedColor, "Notification");
        }

        private void UpdateLabelText(object sender, TextEventArgs e)
        {
            lblDisplay.Text = e.UpdatedText;
        }
    }
}
