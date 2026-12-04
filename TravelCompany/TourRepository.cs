using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;

namespace TravelCompany
{
    internal static class TourRepository
    {
        private static readonly string ConnectionString =
            ConfigurationManager
                .ConnectionStrings["Travel"]
                .ConnectionString;

        public static List<Tour> GetTours()
        {
            var tours = new List<Tour>();

            const string sql = @"
                SELECT
                    tour_id,
                    tour_name,
                    country,
                    transport_type,
                    meal_type,
                    tour_price,
                    accommodation_type,
                    duration_days,
                    tour_description,
                    photo
                FROM dbo.Tours
                ORDER BY tour_id";

            using (var connection =
                new SqlConnection(ConnectionString))
            using (var command =
                new SqlCommand(sql, connection))
            {
                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        tours.Add(new Tour
                        {
                            TourId = reader.GetInt32(0),
                            TourName = reader.GetString(1),
                            Country = reader.GetString(2),
                            TransportType = reader.GetString(3),
                            MealType = reader.GetString(4),
                            TourPrice = reader.GetDecimal(5),
                            AccommodationType = reader.GetString(6),
                            DurationDays = reader.GetInt32(7),

                            TourDescription = reader.IsDBNull(8)
                                ? ""
                                : reader.GetString(8),

                            Photo = reader.IsDBNull(9)
                                ? ""
                                : reader.GetString(9)
                        });
                    }
                }
            }

            return tours;
        }

        public static List<string> GetCountries()
        {
            var countries = new List<string>();

            const string sql = @"
                SELECT DISTINCT country
                FROM dbo.Tours
                ORDER BY country";

            using (var connection =
                new SqlConnection(ConnectionString))
            using (var command =
                new SqlCommand(sql, connection))
            {
                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        countries.Add(reader.GetString(0));
                    }
                }
            }

            return countries;
        }

        public static void Save(Tour tour)
        {
            using (var connection =
                new SqlConnection(ConnectionString))
            {
                connection.Open();

                if (tour.TourId == 0)
                {
                    const string sql = @"
                        INSERT INTO dbo.Tours
                        (
                            tour_name,
                            country,
                            transport_type,
                            meal_type,
                            tour_price,
                            accommodation_type,
                            duration_days,
                            tour_description,
                            photo
                        )
                        VALUES
                        (
                            @name,
                            @country,
                            @transport,
                            @meal,
                            @price,
                            @accommodation,
                            @duration,
                            @description,
                            @photo
                        )";

                    using (var command =
                        new SqlCommand(sql, connection))
                    {
                        AddParameters(command, tour);
                        command.ExecuteNonQuery();
                    }
                }
                else
                {
                    const string sql = @"
                        UPDATE dbo.Tours
                        SET
                            tour_name = @name,
                            country = @country,
                            transport_type = @transport,
                            meal_type = @meal,
                            tour_price = @price,
                            accommodation_type = @accommodation,
                            duration_days = @duration,
                            tour_description = @description,
                            photo = @photo
                        WHERE tour_id = @id";

                    using (var command =
                        new SqlCommand(sql, connection))
                    {
                        AddParameters(command, tour);

                        command.Parameters.Add(
                            "@id", SqlDbType.Int).Value =
                            tour.TourId;

                        int affected = command.ExecuteNonQuery();

                        if (affected == 0)
                        {
                            throw new InvalidOperationException(
                                "Тур не найден. Обнови список.");
                        }
                    }
                }
            }
        }

        private static void AddParameters(
            SqlCommand command,
            Tour tour)
        {
            command.Parameters.Add(
                "@name", SqlDbType.NVarChar, 100).Value =
                tour.TourName.Trim();

            command.Parameters.Add(
                "@country", SqlDbType.NVarChar, 50).Value =
                tour.Country.Trim();

            command.Parameters.Add(
                "@transport", SqlDbType.NVarChar, 50).Value =
                tour.TransportType.Trim();

            command.Parameters.Add(
                "@meal", SqlDbType.NVarChar, 30).Value =
                tour.MealType.Trim();

            var price = command.Parameters.Add(
                "@price", SqlDbType.Decimal);

            price.Precision = 10;
            price.Scale = 2;
            price.Value = tour.TourPrice;

            command.Parameters.Add(
                "@accommodation", SqlDbType.NVarChar, 50).Value =
                tour.AccommodationType.Trim();

            command.Parameters.Add(
                "@duration", SqlDbType.Int).Value =
                tour.DurationDays;

            command.Parameters.Add(
                "@description", SqlDbType.NVarChar, 255).Value =
                string.IsNullOrWhiteSpace(tour.TourDescription)
                    ? (object)DBNull.Value
                    : tour.TourDescription.Trim();

            command.Parameters.Add(
                "@photo", SqlDbType.NVarChar, 255).Value =
                string.IsNullOrWhiteSpace(tour.Photo)
                    ? (object)DBNull.Value
                    : tour.Photo.Trim();
        }

        public static bool CanDelete(
            int tourId,
            out string reason)
        {
            const string sql = @"
                SELECT
                    (SELECT COUNT(*)
                     FROM dbo.TourGroups
                     WHERE tour_id = @id)
                    +
                    (SELECT COUNT(*)
                     FROM dbo.TourRoute
                     WHERE tour_id = @id)";

            using (var connection =
                new SqlConnection(ConnectionString))
            using (var command =
                new SqlCommand(sql, connection))
            {
                command.Parameters.Add(
                    "@id", SqlDbType.Int).Value = tourId;

                connection.Open();

                int references =
                    Convert.ToInt32(command.ExecuteScalar());

                if (references > 0)
                {
                    reason =
                        "Нельзя удалить тур, потому что с ним связаны " +
                        "туристические группы или маршруты.";

                    return false;
                }
            }

            reason = null;
            return true;
        }

        public static void Delete(int tourId)
        {
            const string sql = @"
                DELETE FROM dbo.Tours
                WHERE tour_id = @id";

            using (var connection =
                new SqlConnection(ConnectionString))
            using (var command =
                new SqlCommand(sql, connection))
            {
                command.Parameters.Add(
                    "@id", SqlDbType.Int).Value = tourId;

                connection.Open();

                int affected = command.ExecuteNonQuery();

                if (affected == 0)
                {
                    throw new InvalidOperationException(
                        "Тур уже удалён или не найден.");
                }
            }
        }
    }
}
