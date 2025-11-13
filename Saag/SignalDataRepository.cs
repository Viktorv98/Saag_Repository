using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using OxyPlot;

namespace Saag
{
    public class SignalDataRepository: IRepositorySignal
    {
        private readonly string connectionString;
        public SignalDataRepository(string _connectionString)
        {
            connectionString = _connectionString ?? throw new ArgumentNullException(nameof(connectionString));
        }

        public int Create(DataSignals signal)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText =
                @"
                    INSERT INTO DateSignals (TimeGeneration, TypeSignal, Amplitude, Periodicity, NumberOfPoints, MasPointsJson)
                    VALUES (@Time, @Type, @Amp, @Period, @Points, @Json);
                ";

                command.Parameters.AddWithValue("@Time", signal.TimeGeneration.ToString());
                command.Parameters.AddWithValue("@Type", signal.TypeSignal);
                command.Parameters.AddWithValue("@Amp", signal.Amplitude);
                command.Parameters.AddWithValue("@Period", signal.Periodicity);
                command.Parameters.AddWithValue("@Points", signal.NumberOfPoints);
                command.Parameters.AddWithValue("@Json", signal.MasPointsJson);

                var newId = Convert.ToInt32(command.ExecuteNonQuery());
                
                return newId;
            }
        }
    }
}
