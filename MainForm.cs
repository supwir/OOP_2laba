using BasketballTeam.Models;
using BasketballTeam.Forms;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace BasketballTeam.Forms
{
    public partial class MainForm : Form
    {
        private Database db;
        private List<BasketballPlayer> players;
        private DataGridView dgvPlayers;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnRefresh;
        private Button btnPlay;
        private Button btnStop;
        private Button btnUniqueAction;
        private Label lblStatus;
        private ComboBox cmbFilter;
        private TextBox txtSearch;

        public MainForm()
        {
            InitializeComponent();
            InitializeDatabase();
            LoadPlayers();
        }

        private void InitializeComponent()
        {
            this.Text = "Баскетбольная команда - управление игроками";
            this.Size = new Size(1000, 700);
            this.StartPosition = FormStartPosition.CenterScreen;

            // DataGridView
            dgvPlayers = new DataGridView
            {
                Location = new Point(10, 60),
                Size = new Size(960, 400),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgvPlayers.CellClick += DgvPlayers_CellClick;

            // Поиск
            Label lblSearch = new Label
            {
                Text = "Поиск:",
                Location = new Point(10, 20),
                Size = new Size(50, 25)
            };

            txtSearch = new TextBox
            {
                Location = new Point(70, 20),
                Size = new Size(200, 25)
            };
            txtSearch.TextChanged += TxtSearch_TextChanged;

            // Фильтр по позиции
            Label lblFilter = new Label
            {
                Text = "Фильтр:",
                Location = new Point(280, 20),
                Size = new Size(50, 25)
            };

            cmbFilter = new ComboBox
            {
                Location = new Point(340, 20),
                Size = new Size(150, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbFilter.Items.AddRange(new object[] { "Все", "Разыгрывающие", "Центровые" });
            cmbFilter.SelectedIndex = 0;
            cmbFilter.SelectedIndexChanged += CmbFilter_SelectedIndexChanged;

            // Кнопки
            btnAdd = new Button
            {
                Text = "Добавить игрока",
                Location = new Point(10, 480),
                Size = new Size(120, 40),
                BackColor = Color.LightGreen
            };
            btnAdd.Click += BtnAdd_Click;

            btnEdit = new Button
            {
                Text = "Редактировать",
                Location = new Point(140, 480),
                Size = new Size(120, 40),
                BackColor = Color.LightBlue,
                Enabled = false
            };
            btnEdit.Click += BtnEdit_Click;

            btnDelete = new Button
            {
                Text = "Удалить",
                Location = new Point(270, 480),
                Size = new Size(120, 40),
                BackColor = Color.LightCoral,
                Enabled = false
            };
            btnDelete.Click += BtnDelete_Click;

            btnRefresh = new Button
            {
                Text = "Обновить",
                Location = new Point(400, 480),
                Size = new Size(120, 40)
            };
            btnRefresh.Click += BtnRefresh_Click;

            btnPlay = new Button
            {
                Text = "Начать игру",
                Location = new Point(530, 480),
                Size = new Size(120, 40),
                BackColor = Color.LightYellow,
                Enabled = false
            };
            btnPlay.Click += BtnPlay_Click;

            btnStop = new Button
            {
                Text = "Завершить игру",
                Location = new Point(660, 480),
                Size = new Size(120, 40),
                BackColor = Color.LightYellow,
                Enabled = false
            };
            btnStop.Click += BtnStop_Click;

            btnUniqueAction = new Button
            {
                Text = "Уникальное действие",
                Location = new Point(790, 480),
                Size = new Size(150, 40),
                BackColor = Color.LightPink,
                Enabled = false
            };
            btnUniqueAction.Click += BtnUniqueAction_Click;

            // Статус
            lblStatus = new Label
            {
                Text = "Готов к работе",
                Location = new Point(10, 540),
                Size = new Size(960, 80),
                BorderStyle = BorderStyle.FixedSingle,
                TextAlign = ContentAlignment.MiddleLeft
            };

            // Добавление контролов на форму
            this.Controls.AddRange(new Control[] {
                dgvPlayers, lblSearch, txtSearch, lblFilter, cmbFilter,
                btnAdd, btnEdit, btnDelete, btnRefresh,
                btnPlay, btnStop, btnUniqueAction, lblStatus
            });
        }

        private void InitializeDatabase()
        {
            try
            {
                // Настройки подключения к PostgreSQL
                db = new Database("localhost", "5432", "basketball_db", "postgres", "12345");
                db.Connect();
                lblStatus.Text = "Подключение к БД успешно!";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения к БД: {ex.Message}", "Ошибка",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Ошибка подключения к БД";
            }
        }

        private void LoadPlayers()
        {
            try
            {
                players = db.GetAllPlayers();
                UpdateDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки игроков: {ex.Message}", "Ошибка",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateDataGridView()
        {
            dgvPlayers.DataSource = null;
            dgvPlayers.Rows.Clear();
            dgvPlayers.Columns.Clear();

            // Отключаем автоматическое изменение размера
            dgvPlayers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            // Добавляем колонки с конкретной шириной
            dgvPlayers.Columns.Add("Id", "ID");
            dgvPlayers.Columns["Id"].Width = 50;

            dgvPlayers.Columns.Add("Name", "Имя");
            dgvPlayers.Columns["Name"].Width = 150;

            dgvPlayers.Columns.Add("Number", "Номер");
            dgvPlayers.Columns["Number"].Width = 70;

            dgvPlayers.Columns.Add("Position", "Позиция");
            dgvPlayers.Columns["Position"].Width = 120;

            dgvPlayers.Columns.Add("Height", "Рост (м)");
            dgvPlayers.Columns["Height"].Width = 80;

            dgvPlayers.Columns.Add("Experience", "Опыт (лет)");
            dgvPlayers.Columns["Experience"].Width = 90;

            dgvPlayers.Columns.Add("Stats", "Статистика");
            dgvPlayers.Columns["Stats"].Width = 200;

            dgvPlayers.Columns.Add("Status", "Статус");
            dgvPlayers.Columns["Status"].Width = 100;

            List<BasketballPlayer> filteredPlayers = FilterPlayers();

            foreach (var player in filteredPlayers)
            {
                string position = player is PointGuard ? "Разыгрывающий" : "Центровой";
                string stats = player is PointGuard pg ?
                    $"Передачи: {pg.AssistsPerGame}, 3-очк: {pg.ThreePointPercent}%" :
                    player is Center c ?
                    $"Подборы: {c.ReboundsPerGame}, Блоки: {c.BlocksPerGame}" : "";
                string status = player.IsActive ? "В ИГРЕ" : "На скамейке";

                dgvPlayers.Rows.Add(
                    player.Id,
                    player.PlayerName,
                    player.JerseyNumber,
                    position,
                    player.Height,
                    player.Experience,
                    stats,
                    status
                );
            }

            dgvPlayers.ClearSelection();
            btnEdit.Enabled = false;
            btnDelete.Enabled = false;
            btnPlay.Enabled = false;
            btnStop.Enabled = false;
            btnUniqueAction.Enabled = false;
        }

        private List<BasketballPlayer> FilterPlayers()
        {
            string searchText = txtSearch.Text.ToLower();
            int filterIndex = cmbFilter.SelectedIndex;

            List<BasketballPlayer> filtered = new List<BasketballPlayer>();

            foreach (var player in players)
            {
                // Фильтр по поиску
                bool matchesSearch = string.IsNullOrEmpty(searchText) ||
                                     player.PlayerName.ToLower().Contains(searchText) ||
                                     player.JerseyNumber.ToString().Contains(searchText);

                // Фильтр по позиции
                bool matchesFilter = filterIndex == 0 ||
                                    (filterIndex == 1 && player is PointGuard) ||
                                    (filterIndex == 2 && player is Center);

                if (matchesSearch && matchesFilter)
                {
                    filtered.Add(player);
                }
            }

            return filtered;
        }

        private void DgvPlayers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                btnEdit.Enabled = true;
                btnDelete.Enabled = true;
                btnPlay.Enabled = true;
                btnStop.Enabled = true;
                btnUniqueAction.Enabled = true;
            }
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            UpdateDataGridView();
        }

        private void CmbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateDataGridView();
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            AddPlayerForm addForm = new AddPlayerForm(db);
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                LoadPlayers();
                lblStatus.Text = "Игрок успешно добавлен!";
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgvPlayers.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dgvPlayers.SelectedRows[0].Cells["Id"].Value);
                BasketballPlayer player = players.Find(p => p.Id == id);

                if (player != null)
                {
                    PlayerDetailsForm editForm = new PlayerDetailsForm(db, player, false);
                    if (editForm.ShowDialog() == DialogResult.OK)
                    {
                        LoadPlayers();
                        lblStatus.Text = "Игрок успешно обновлен!";
                    }
                }
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvPlayers.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dgvPlayers.SelectedRows[0].Cells["Id"].Value);
                string name = dgvPlayers.SelectedRows[0].Cells["Name"].Value.ToString();

                DialogResult result = MessageBox.Show(
                    $"Вы уверены, что хотите удалить игрока {name}?",
                    "Подтверждение удаления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        db.DeletePlayer(id);
                        LoadPlayers();
                        lblStatus.Text = $"Игрок {name} удален";
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка",
                                       MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadPlayers();
            lblStatus.Text = "Данные обновлены";
        }

        private void BtnPlay_Click(object sender, EventArgs e)
        {
            if (dgvPlayers.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dgvPlayers.SelectedRows[0].Cells["Id"].Value);
                BasketballPlayer player = players.Find(p => p.Id == id);

                if (player != null)
                {
                    player.PlayGame();
                    UpdateDataGridView();
                    lblStatus.Text = $"{player.PlayerName} вышел на площадку";
                }
            }
        }

        private void BtnStop_Click(object sender, EventArgs e)
        {
            if (dgvPlayers.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dgvPlayers.SelectedRows[0].Cells["Id"].Value);
                BasketballPlayer player = players.Find(p => p.Id == id);

                if (player != null)
                {
                    player.StopGame();
                    UpdateDataGridView();
                    lblStatus.Text = $"{player.PlayerName} завершил игру";
                }
            }
        }

        private void BtnUniqueAction_Click(object sender, EventArgs e)
        {
            if (dgvPlayers.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dgvPlayers.SelectedRows[0].Cells["Id"].Value);
                BasketballPlayer player = players.Find(p => p.Id == id);

                if (player != null)
                {
                    string result = "";

                    if (player is PointGuard pg)
                    {
                        if (!pg.IsActive)
                        {
                            result = "Сначала начните игру!";
                        }
                        else
                        {
                            ActionForm form = new ActionForm("Выберите действие", new[]
                                {
                                    "Быстрый прорыв",
                                    "Комбинация",
                                    "Трёхочковый"
                                });

                            if (form.ShowDialog() == DialogResult.OK)
                            {
                                result = "";

                                switch (form.SelectedAction)
                                {
                                    case "Быстрый прорыв":
                                        result = pg.OrganizeFastBreak();
                                        break;

                                    case "Комбинация":
                                        result = pg.CallPlay();
                                        break;

                                    case "Трёхочковый":
                                        result = pg.ShootThreePointer();
                                        break;
                                }

                                db.UpdatePointGuard(pg);
                                lblStatus.Text = result;
                                UpdateDataGridView();
                            }
                        }
                    }
                    else if (player is Center c)
                    {
                        if (!c.IsActive)
                        {
                            result = "Сначала начните игру!";
                        }
                        else
                        {
                            ActionForm form = new ActionForm("Выберите действие", new[]
                                {
                                    "Доминировать",
                                    "Заслон",
                                    "Блок-шот"
                                });

                            if (form.ShowDialog() == DialogResult.OK)
                            {
                                result = "";

                                switch (form.SelectedAction)
                                {
                                    case "Доминировать":
                                        result = c.DominatePaint();
                                        break;

                                    case "Заслон":
                                        result = c.SetScreen();
                                        break;

                                    case "Блок-шот":
                                        result = c.BlockShot();
                                        break;
                                }

                                db.UpdateCenter(c);
                                lblStatus.Text = result;
                                UpdateDataGridView();
                            }
                        }
                    }

                    lblStatus.Text = result;
                }
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            db?.Disconnect();
        }
    }
}