using System;
using System.Collections.Generic;
using Npgsql;

namespace BasketballTeam.Models
{
    public class Database
    {
        private string connectionString;
        private NpgsqlConnection connection;

        // Конструктор
        public Database(string host, string port, string database, string username, string password)
        {
            connectionString = $"Host={host};Port={port};Database={database};Username={username};Password={password}";
        }

        // Подключение к БД
        public void Connect()
        {
            try
            {
                connection = new NpgsqlConnection(connectionString);
                connection.Open();
                Console.WriteLine("Подключение к БД успешно!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка подключения: {ex.Message}");
                throw;
            }
        }

        // Закрытие подключения
        public void Disconnect()
        {
            if (connection != null && connection.State == System.Data.ConnectionState.Open)
            {
                connection.Close();
                Console.WriteLine("Подключение закрыто.");
            }
        }

        // Создание таблиц
        

        // CRUD: Добавление разыгрывающего
        public int AddPointGuard(PointGuard pg)
        {
            try
            {
                // Добавление в таблицу players
                string insertPlayer = @"
                    INSERT INTO players (player_name, jersey_number, height, experience, player_type)
                    VALUES (@name, @number, @height, @exp, 'point_guard')
                    RETURNING id;";

                int playerId;
                using (var cmd = new NpgsqlCommand(insertPlayer, connection))
                {
                    cmd.Parameters.AddWithValue("@name", pg.PlayerName);
                    cmd.Parameters.AddWithValue("@number", pg.JerseyNumber);
                    cmd.Parameters.AddWithValue("@height", pg.Height);
                    cmd.Parameters.AddWithValue("@exp", pg.Experience);
                    playerId = Convert.ToInt32(cmd.ExecuteScalar());
                }

                // Добавление в таблицу point_guards
                string insertPG = @"
                    INSERT INTO point_guards (player_id, assists_per_game, steals_per_game, 
                                              three_point_percent, basketball_iq)
                    VALUES (@id, @assists, @steals, @threePct, @iq);";

                using (var cmd = new NpgsqlCommand(insertPG, connection))
                {
                    cmd.Parameters.AddWithValue("@id", playerId);
                    cmd.Parameters.AddWithValue("@assists", pg.AssistsPerGame);
                    cmd.Parameters.AddWithValue("@steals", pg.StealsPerGame);
                    cmd.Parameters.AddWithValue("@threePct", pg.ThreePointPercent);
                    cmd.Parameters.AddWithValue("@iq", pg.BasketballIQ);
                    cmd.ExecuteNonQuery();
                }

                pg.Id = playerId;
                Console.WriteLine($"Разыгрывающий {pg.PlayerName} добавлен с ID {playerId}");
                return playerId;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка добавления разыгрывающего: {ex.Message}");
                throw;
            }
        }

        // CRUD: Добавление центрового
        public int AddCenter(Center c)
        {
            try
            {
                // Добавление в таблицу players
                string insertPlayer = @"
                    INSERT INTO players (player_name, jersey_number, height, experience, player_type)
                    VALUES (@name, @number, @height, @exp, 'center')
                    RETURNING id;";

                int playerId;
                using (var cmd = new NpgsqlCommand(insertPlayer, connection))
                {
                    cmd.Parameters.AddWithValue("@name", c.PlayerName);
                    cmd.Parameters.AddWithValue("@number", c.JerseyNumber);
                    cmd.Parameters.AddWithValue("@height", c.Height);
                    cmd.Parameters.AddWithValue("@exp", c.Experience);
                    playerId = Convert.ToInt32(cmd.ExecuteScalar());
                }

                // Добавление в таблицу centers
                string insertCenter = @"
                    INSERT INTO centers (player_id, rebounds_per_game, blocks_per_game, 
                                        dunk_power, post_skill)
                    VALUES (@id, @rebounds, @blocks, @dunk, @post);";

                using (var cmd = new NpgsqlCommand(insertCenter, connection))
                {
                    cmd.Parameters.AddWithValue("@id", playerId);
                    cmd.Parameters.AddWithValue("@rebounds", c.ReboundsPerGame);
                    cmd.Parameters.AddWithValue("@blocks", c.BlocksPerGame);
                    cmd.Parameters.AddWithValue("@dunk", c.DunkPower);
                    cmd.Parameters.AddWithValue("@post", c.PostSkill);
                    cmd.ExecuteNonQuery();
                }

                c.Id = playerId;
                Console.WriteLine($"Центровой {c.PlayerName} добавлен с ID {playerId}");
                return playerId;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка добавления центрового: {ex.Message}");
                throw;
            }
        }

        // CRUD: Получение всех игроков
        public List<BasketballPlayer> GetAllPlayers()
        {
            List<BasketballPlayer> players = new List<BasketballPlayer>();

            try
            {
                string selectAll = @"
                    SELECT p.*, 
                           pg.assists_per_game, pg.steals_per_game, pg.three_point_percent, pg.basketball_iq,
                           c.rebounds_per_game, c.blocks_per_game, c.dunk_power, c.post_skill
                    FROM players p
                    LEFT JOIN point_guards pg ON p.id = pg.player_id
                    LEFT JOIN centers c ON p.id = c.player_id
                    ORDER BY p.id;";

                using (var cmd = new NpgsqlCommand(selectAll, connection))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string playerType = reader["player_type"].ToString();

                            if (playerType == "point_guard")
                            {
                                PointGuard pg = new PointGuard
                                {
                                    Id = Convert.ToInt32(reader["id"]),
                                    PlayerName = reader["player_name"].ToString(),
                                    JerseyNumber = Convert.ToInt32(reader["jersey_number"]),
                                    Height = Convert.ToDouble(reader["height"]),
                                    Experience = Convert.ToInt32(reader["experience"]),
                                    AssistsPerGame = Convert.ToDouble(reader["assists_per_game"]),
                                    StealsPerGame = Convert.ToDouble(reader["steals_per_game"]),
                                    ThreePointPercent = Convert.ToDouble(reader["three_point_percent"]),
                                    BasketballIQ = Convert.ToInt32(reader["basketball_iq"])
                                };
                                players.Add(pg);
                            }
                            else if (playerType == "center")
                            {
                                Center c = new Center
                                {
                                    Id = Convert.ToInt32(reader["id"]),
                                    PlayerName = reader["player_name"].ToString(),
                                    JerseyNumber = Convert.ToInt32(reader["jersey_number"]),
                                    Height = Convert.ToDouble(reader["height"]),
                                    Experience = Convert.ToInt32(reader["experience"]),
                                    ReboundsPerGame = Convert.ToDouble(reader["rebounds_per_game"]),
                                    BlocksPerGame = Convert.ToDouble(reader["blocks_per_game"]),
                                    DunkPower = Convert.ToDouble(reader["dunk_power"]),
                                    PostSkill = Convert.ToDouble(reader["post_skill"])
                                };
                                players.Add(c);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка получения игроков: {ex.Message}");
                throw;
            }

            return players;
        }

        // CRUD: Получение игрока по ID
        public BasketballPlayer GetPlayerById(int id)
        {
            try
            {
                string selectPlayer = @"
                    SELECT p.*, 
                           pg.assists_per_game, pg.steals_per_game, pg.three_point_percent, pg.basketball_iq,
                           c.rebounds_per_game, c.blocks_per_game, c.dunk_power, c.post_skill
                    FROM players p
                    LEFT JOIN point_guards pg ON p.id = pg.player_id
                    LEFT JOIN centers c ON p.id = c.player_id
                    WHERE p.id = @id;";

                using (var cmd = new NpgsqlCommand(selectPlayer, connection))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string playerType = reader["player_type"].ToString();

                            if (playerType == "point_guard")
                            {
                                return new PointGuard
                                {
                                    Id = Convert.ToInt32(reader["id"]),
                                    PlayerName = reader["player_name"].ToString(),
                                    JerseyNumber = Convert.ToInt32(reader["jersey_number"]),
                                    Height = Convert.ToDouble(reader["height"]),
                                    Experience = Convert.ToInt32(reader["experience"]),
                                    AssistsPerGame = Convert.ToDouble(reader["assists_per_game"]),
                                    StealsPerGame = Convert.ToDouble(reader["steals_per_game"]),
                                    ThreePointPercent = Convert.ToDouble(reader["three_point_percent"]),
                                    BasketballIQ = Convert.ToInt32(reader["basketball_iq"])
                                };
                            }
                            else if (playerType == "center")
                            {
                                return new Center
                                {
                                    Id = Convert.ToInt32(reader["id"]),
                                    PlayerName = reader["player_name"].ToString(),
                                    JerseyNumber = Convert.ToInt32(reader["jersey_number"]),
                                    Height = Convert.ToDouble(reader["height"]),
                                    Experience = Convert.ToInt32(reader["experience"]),
                                    ReboundsPerGame = Convert.ToDouble(reader["rebounds_per_game"]),
                                    BlocksPerGame = Convert.ToDouble(reader["blocks_per_game"]),
                                    DunkPower = Convert.ToDouble(reader["dunk_power"]),
                                    PostSkill = Convert.ToDouble(reader["post_skill"])
                                };
                            }
                        }
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка получения игрока: {ex.Message}");
                throw;
            }
        }


        public void UpdatePlayer(BasketballPlayer player)
        {
            using (var cmd = new Npgsql.NpgsqlCommand(
                "UPDATE players SET player_name=@name, jersey_number=@number, height=@height, experience=@exp WHERE id=@id",
                connection))
            {
                cmd.Parameters.AddWithValue("@name", player.PlayerName);
                cmd.Parameters.AddWithValue("@number", player.JerseyNumber);
                cmd.Parameters.AddWithValue("@height", player.Height);
                cmd.Parameters.AddWithValue("@exp", player.Experience);
                cmd.Parameters.AddWithValue("@id", player.Id);

                cmd.ExecuteNonQuery();
            }
        }

        // CRUD: Обновление разыгрывающего
        public void UpdatePointGuard(PointGuard pg)
        {
            try
            {
                // Обновление players
                string updatePlayer = @"
                    UPDATE players 
                    SET player_name = @name, jersey_number = @number, 
                        height = @height, experience = @exp
                    WHERE id = @id;";

                using (var cmd = new NpgsqlCommand(updatePlayer, connection))
                {
                    cmd.Parameters.AddWithValue("@id", pg.Id);
                    cmd.Parameters.AddWithValue("@name", pg.PlayerName);
                    cmd.Parameters.AddWithValue("@number", pg.JerseyNumber);
                    cmd.Parameters.AddWithValue("@height", pg.Height);
                    cmd.Parameters.AddWithValue("@exp", pg.Experience);
                    cmd.ExecuteNonQuery();
                }

                // Обновление point_guards
                string updatePG = @"
                    UPDATE point_guards 
                    SET assists_per_game = @assists, steals_per_game = @steals,
                        three_point_percent = @threePct, basketball_iq = @iq
                    WHERE player_id = @id;";

                using (var cmd = new NpgsqlCommand(updatePG, connection))
                {
                    cmd.Parameters.AddWithValue("@id", pg.Id);
                    cmd.Parameters.AddWithValue("@assists", pg.AssistsPerGame);
                    cmd.Parameters.AddWithValue("@steals", pg.StealsPerGame);
                    cmd.Parameters.AddWithValue("@threePct", pg.ThreePointPercent);
                    cmd.Parameters.AddWithValue("@iq", pg.BasketballIQ);
                    cmd.ExecuteNonQuery();
                }

                Console.WriteLine($"Разыгрывающий {pg.PlayerName} обновлен");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка обновления разыгрывающего: {ex.Message}");
                throw;
            }
        }

        // CRUD: Обновление центрового
        public void UpdateCenter(Center c)
        {
            try
            {
                // Обновление players
                string updatePlayer = @"
                    UPDATE players 
                    SET player_name = @name, jersey_number = @number, 
                        height = @height, experience = @exp
                    WHERE id = @id;";

                using (var cmd = new NpgsqlCommand(updatePlayer, connection))
                {
                    cmd.Parameters.AddWithValue("@id", c.Id);
                    cmd.Parameters.AddWithValue("@name", c.PlayerName);
                    cmd.Parameters.AddWithValue("@number", c.JerseyNumber);
                    cmd.Parameters.AddWithValue("@height", c.Height);
                    cmd.Parameters.AddWithValue("@exp", c.Experience);
                    cmd.ExecuteNonQuery();
                }

                // Обновление centers
                string updateCenter = @"
                    UPDATE centers 
                    SET rebounds_per_game = @rebounds, blocks_per_game = @blocks,
                        dunk_power = @dunk, post_skill = @post
                    WHERE player_id = @id;";

                using (var cmd = new NpgsqlCommand(updateCenter, connection))
                {
                    cmd.Parameters.AddWithValue("@id", c.Id);
                    cmd.Parameters.AddWithValue("@rebounds", c.ReboundsPerGame);
                    cmd.Parameters.AddWithValue("@blocks", c.BlocksPerGame);
                    cmd.Parameters.AddWithValue("@dunk", c.DunkPower);
                    cmd.Parameters.AddWithValue("@post", c.PostSkill);
                    cmd.ExecuteNonQuery();
                }

                Console.WriteLine($"Центровой {c.PlayerName} обновлен");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка обновления центрового: {ex.Message}");
                throw;
            }
        }

        // CRUD: Удаление игрока
        public void DeletePlayer(int id)
        {
            try
            {
                // Каскадное удаление настроено в БД, достаточно удалить из players
                string deletePlayer = "DELETE FROM players WHERE id = @id;";

                using (var cmd = new NpgsqlCommand(deletePlayer, connection))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }

                Console.WriteLine($"Игрок с ID {id} удален");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка удаления игрока: {ex.Message}");
                throw;
            }
        }
        public void AddPlayer(BasketballPlayer player)
        {
            if (player is PointGuard pg)
                AddPointGuard(pg);
            else if (player is Center c)
                AddCenter(c);
        }

        internal void CreateTables()
        {
            throw new NotImplementedException();
        }
    }
}