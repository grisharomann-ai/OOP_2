using System;
using System.Collections.Generic;
using Npgsql;

namespace Music
{
    public class DB
    {
        private string connectionString;

        public DB()
        {
            connectionString = "Host=localhost;Database=musical_instruments_db;Username=postgres;Password=postgres";
        }

        public List<Instruments> GetAllInstruments()
        {
            List<Instruments> instruments = new List<Instruments>();

            using (NpgsqlConnection conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();

                string sql = @"
                    SELECT i.instrument_id, i.name, i.brand, i.year,
                           a.type, a.count, a.tuning,
                           d.type, d.has_modulation, d.filter
                    FROM instruments i
                    LEFT JOIN analog_instruments a ON i.instrument_id = a.instrument_id
                    LEFT JOIN digital_instruments d ON i.instrument_id = d.instrument_id";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                using (NpgsqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int id = reader.GetInt32(0);
                        string name = reader.GetString(1);
                        string brand = reader.GetString(2);
                        int year = reader.GetInt32(3);

                        if (!reader.IsDBNull(4))
                        {
                            string type = reader.GetString(4);
                            int count = reader.GetInt32(5);
                            string tuning = reader.GetString(6);

                            Analog analog = new Analog(name, brand, year, type, count, tuning);
                            analog.Id = id;
                            instruments.Add(analog);
                        }
                        else if (!reader.IsDBNull(7))
                        {
                            string type = reader.GetString(7);
                            bool hasModulation = reader.GetBoolean(8);
                            string filter = reader.GetString(9);

                            Digital digital = new Digital(name, brand, year, type, hasModulation, filter);
                            digital.Id = id;
                            instruments.Add(digital);
                        }
                    }
                }
            }

            return instruments;
        }

        public int AddInstrument(Instruments instrument)
        {
            using (NpgsqlConnection conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();

                string sql = "INSERT INTO instruments (name, brand, year) VALUES (@name, @brand, @year) RETURNING instrument_id";
                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@name", instrument.Name);
                    cmd.Parameters.AddWithValue("@brand", instrument.Brand);
                    cmd.Parameters.AddWithValue("@year", instrument.Year);

                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public void AddAnalogInstrument(int instrumentId, Analog analog)
        {
            using (NpgsqlConnection conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();

                string sql = "INSERT INTO analog_instruments (instrument_id, type, count, tuning) VALUES (@id, @type, @count, @tuning)";
                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", instrumentId);
                    cmd.Parameters.AddWithValue("@type", analog.Type);
                    cmd.Parameters.AddWithValue("@count", analog.Count);
                    cmd.Parameters.AddWithValue("@tuning", analog.Tuning);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void AddDigitalInstrument(int instrumentId, Digital digital)
        {
            using (NpgsqlConnection conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();

                string sql = "INSERT INTO digital_instruments (instrument_id, type, has_modulation, filter) VALUES (@id, @type, @has_modulation, @filter)";
                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", instrumentId);
                    cmd.Parameters.AddWithValue("@type", digital.Type);
                    cmd.Parameters.AddWithValue("@has_modulation", digital.HasModulation);
                    cmd.Parameters.AddWithValue("@filter", digital.Filter);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void UpdateInstrument(Instruments instrument)
        {
            using (NpgsqlConnection conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();

                string sql = "UPDATE instruments SET name = @name, brand = @brand, year = @year WHERE instrument_id = @id";
                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@name", instrument.Name);
                    cmd.Parameters.AddWithValue("@brand", instrument.Brand);
                    cmd.Parameters.AddWithValue("@year", instrument.Year);
                    cmd.Parameters.AddWithValue("@id", instrument.Id);
                    cmd.ExecuteNonQuery();
                }

                if (instrument is Analog analog)
                {
                    sql = "UPDATE analog_instruments SET type = @type, count = @count, tuning = @tuning WHERE instrument_id = @id";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@type", analog.Type);
                        cmd.Parameters.AddWithValue("@count", analog.Count);
                        cmd.Parameters.AddWithValue("@tuning", analog.Tuning);
                        cmd.Parameters.AddWithValue("@id", instrument.Id);
                        cmd.ExecuteNonQuery();
                    }
                }
                else if (instrument is Digital digital)
                {
                    sql = "UPDATE digital_instruments SET type = @type, has_modulation = @has_modulation, filter = @filter WHERE instrument_id = @id";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@type", digital.Type);
                        cmd.Parameters.AddWithValue("@has_modulation", digital.HasModulation);
                        cmd.Parameters.AddWithValue("@filter", digital.Filter);
                        cmd.Parameters.AddWithValue("@id", instrument.Id);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }

        public void DeleteInstrument(int id)
        {
            using (NpgsqlConnection conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();

                string sql = "DELETE FROM instruments WHERE instrument_id = @id";
                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}