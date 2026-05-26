using System;
using System.Drawing;
using System.Windows.Forms;
using BasketballTeam.Models;

namespace BasketballTeam.Forms
{
    public class AddPlayerForm : Form
    {
        private Database db;

        private TextBox txtName;
        private TextBox txtNumber;
        private TextBox txtHeight;
        private TextBox txtExperience;
        private ComboBox cmbPosition;

        public AddPlayerForm(Database database)
        {
            db = database;
            InitializeUI();
        }

        private void InitializeUI()
        {
            this.Text = "Добавить игрока";
            this.Size = new Size(400, 350);

            int y = 20;

            txtName = CreateField("Имя:", ref y);
            txtNumber = CreateField("Номер:", ref y);
            txtHeight = CreateField("Рост:", ref y);
            txtExperience = CreateField("Опыт:", ref y);

            // 🔥 Добавляем выбор позиции
            Label lblPosition = new Label
            {
                Text = "Позиция:",
                Location = new Point(20, y),
                Size = new Size(100, 25)
            };

            cmbPosition = new ComboBox
            {
                Location = new Point(130, y),
                Size = new Size(200, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            cmbPosition.Items.AddRange(new string[]
            {
                "Разыгрывающий",
                "Центровой"
            });

            cmbPosition.SelectedIndex = 0;

            this.Controls.Add(lblPosition);
            this.Controls.Add(cmbPosition);

            y += 40;

            Button btnAdd = new Button
            {
                Text = "Добавить",
                Location = new Point(50, y),
                Size = new Size(120, 40)
            };
            btnAdd.Click += BtnAdd_Click;

            Button btnCancel = new Button
            {
                Text = "Отмена",
                Location = new Point(200, y),
                Size = new Size(120, 40)
            };
            btnCancel.Click += (s, e) => this.DialogResult = DialogResult.Cancel;

            this.Controls.AddRange(new Control[]
            {
                btnAdd, btnCancel
            });
        }

        private TextBox CreateField(string label, ref int y)
        {
            Label lbl = new Label
            {
                Text = label,
                Location = new Point(20, y),
                Size = new Size(100, 25)
            };

            TextBox txt = new TextBox
            {
                Location = new Point(130, y),
                Size = new Size(200, 25)
            };

            this.Controls.Add(lbl);
            this.Controls.Add(txt);

            y += 30;
            return txt;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtName.Text))
                {
                    MessageBox.Show("Введите имя");
                    return;
                }

                if (!int.TryParse(txtNumber.Text, out int number))
                {
                    MessageBox.Show("Неверный номер");
                    return;
                }

                if (!double.TryParse(txtHeight.Text.Replace(',', '.'),
                    System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out double height))
                {
                    MessageBox.Show("Неверный рост");
                    return;
                }

                if (!int.TryParse(txtExperience.Text, out int experience))
                {
                    MessageBox.Show("Неверный опыт");
                    return;
                }

                BasketballPlayer player;

                if (cmbPosition.SelectedIndex == 0)
                {
                    player = new PointGuard
                    {
                        PlayerName = txtName.Text,
                        JerseyNumber = number,
                        Height = height,
                        Experience = experience,
                        AssistsPerGame = 0,
                        StealsPerGame = 0,
                        ThreePointPercent = 0,
                        BasketballIQ = 5
                    };
                }
                else
                {
                    player = new Center
                    {
                        PlayerName = txtName.Text,
                        JerseyNumber = number,
                        Height = height,
                        Experience = experience,
                        ReboundsPerGame = 0,
                        BlocksPerGame = 0,
                        DunkPower = 5,
                        PostSkill = 5
                    };
                }

                db.AddPlayer(player);

                MessageBox.Show("Игрок добавлен!");
                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }
    }
}