using System;
using System.Drawing;
using System.Windows.Forms;
using BasketballTeam.Models;

namespace BasketballTeam.Forms
{
    public class PlayerDetailsForm : Form
    {
        private Database db;
        private BasketballPlayer player;
        private bool isViewMode;

        private TextBox txtName;
        private TextBox txtNumber;
        private TextBox txtHeight;
        private TextBox txtExperience;
        private RichTextBox txtLog;

        public PlayerDetailsForm(Database database, BasketballPlayer p, bool viewMode)
        {
            db = database;
            player = p;
            isViewMode = viewMode;

            InitializeUI();
        }

        private void InitializeUI()
        {
            this.Text = $"Игрок: {player.PlayerName}";
            this.Size = new Size(500, 500);

            int y = 20;

            txtName = CreateField("Имя:", player.PlayerName, ref y);
            txtNumber = CreateField("Номер:", player.JerseyNumber.ToString(), ref y);
            txtHeight = CreateField("Рост:", player.Height.ToString(), ref y);
            txtExperience = CreateField("Опыт:", player.Experience.ToString(), ref y);

            Button btnSave = new Button
            {
                Text = "Сохранить",
                Location = new Point(50, y),
                Size = new Size(120, 40)
            };
            btnSave.Click += BtnSave_Click;

            Button btnCancel = new Button
            {
                Text = "Отмена",
                Location = new Point(200, y),
                Size = new Size(120, 40)
            };
            btnCancel.Click += (s, e) => this.DialogResult = DialogResult.Cancel;

            y += 60;

            txtLog = new RichTextBox
            {
                Location = new Point(20, y),
                Size = new Size(440, 150)
            };

            this.Controls.AddRange(new Control[]
            {
                txtName, txtNumber, txtHeight, txtExperience,
                btnSave, btnCancel, txtLog
            });
        }

        private TextBox CreateField(string label, string value, ref int y)
        {
            Label lbl = new Label
            {
                Text = label,
                Location = new Point(20, y),
                Size = new Size(120, 25)
            };

            TextBox txt = new TextBox
            {
                Location = new Point(150, y),
                Size = new Size(200, 25),
                Text = value,
                ReadOnly = isViewMode
            };

            this.Controls.Add(lbl);
            this.Controls.Add(txt);

            y += 30;
            return txt;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                player.PlayerName = txtName.Text;
                player.JerseyNumber = int.Parse(txtNumber.Text);
                player.Height = double.Parse(txtHeight.Text);
                player.Experience = int.Parse(txtExperience.Text);

                db.UpdatePlayer(player);

                MessageBox.Show("Сохранено!");
                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


    }
}