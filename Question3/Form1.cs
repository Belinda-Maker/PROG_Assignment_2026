using System;
using System.Windows.Forms;

namespace Question3
{
    public partial class Form1 : Form
    {
        private ListBox lstLanguages;
        private TextBox txtLanguage;
        private Button btnAdd;
        private Button btnRemove;
        private Label lblTitle;
        private Label lblStatus;

        public Form1()
        {
            InitializeComponent();
            this.Text = "Favourite Programming Languages";
            this.Size = new System.Drawing.Size(500, 450);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblTitle.Text = "My Favourite Programming Languages";
            lblTitle.Font = new System.Drawing.Font("Arial", 14, System.Drawing.FontStyle.Bold);
            lblTitle.Location = new System.Drawing.Point(80, 20);
            lblTitle.AutoSize = true;

            lstLanguages = new ListBox();
            lstLanguages.Location = new System.Drawing.Point(50, 60);
            lstLanguages.Size = new System.Drawing.Size(380, 200);
            lstLanguages.Font = new System.Drawing.Font("Arial", 10);

            txtLanguage = new TextBox();
            txtLanguage.Location = new System.Drawing.Point(50, 280);
            txtLanguage.Size = new System.Drawing.Size(380, 25);
            txtLanguage.Font = new System.Drawing.Font("Arial", 10);
            txtLanguage.PlaceholderText = "Enter programming language";

            btnAdd = new Button();
            btnAdd.Text = "Add Language";
            btnAdd.Location = new System.Drawing.Point(50, 320);
            btnAdd.Size = new System.Drawing.Size(120, 35);
            btnAdd.BackColor = System.Drawing.Color.DodgerBlue;
            btnAdd.ForeColor = System.Drawing.Color.White;
            btnAdd.Click += BtnAdd_Click;

            btnRemove = new Button();
            btnRemove.Text = "Remove";
            btnRemove.Location = new System.Drawing.Point(180, 320);
            btnRemove.Size = new System.Drawing.Size(100, 35);
            btnRemove.BackColor = System.Drawing.Color.Firebrick;
            btnRemove.ForeColor = System.Drawing.Color.White;
            btnRemove.Click += BtnRemove_Click;

            lblStatus = new Label();
            lblStatus.Location = new System.Drawing.Point(50, 370);
            lblStatus.Size = new System.Drawing.Size(380, 20);
            lblStatus.Font = new System.Drawing.Font("Arial", 8);
            lblStatus.ForeColor = System.Drawing.Color.Gray;

            this.Controls.Add(lblTitle);
            this.Controls.Add(lstLanguages);
            this.Controls.Add(txtLanguage);
            this.Controls.Add(btnAdd);
            this.Controls.Add(btnRemove);
            this.Controls.Add(lblStatus);
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            string language = txtLanguage.Text.Trim();
            if (string.IsNullOrWhiteSpace(language))
            {
                MessageBox.Show("Please enter a programming language.", "Empty Input", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            foreach (string item in lstLanguages.Items)
            {
                if (item.Equals(language, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("This language is already in the list.", "Duplicate", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            lstLanguages.Items.Add(language);
            lblStatus.Text = $"Added '{language}' at {DateTime.Now:dd MMM yyyy HH:mm:ss}";
            txtLanguage.Clear();
            txtLanguage.Focus();
        }

        private void BtnRemove_Click(object? sender, EventArgs e)
        {
            if (lstLanguages.SelectedItem == null)
            {
                MessageBox.Show("Please select a language to remove.", "No Selection", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string selectedLanguage = lstLanguages.SelectedItem.ToString()!;
            lstLanguages.Items.Remove(lstLanguages.SelectedItem);
            lblStatus.Text = $"Removed '{selectedLanguage}' at {DateTime.Now:dd MMM yyyy HH:mm:ss}";
        }
    }
}