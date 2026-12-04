using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace TravelCompany
{
    internal static class AnalyticsRepository
    {
        private static readonly string ConnectionString =
            ConfigurationManager
                .ConnectionStrings["Travel"]
                .ConnectionString;

        public static AnalyticsSummary GetSummary(DateTime startDate, DateTime endDate)
        {
            const string sql = @"
                SELECT
                    COUNT(*) AS tourists_count,
                    ISNULL(SUM(voucher_price), 0) AS total_revenue,
                    COUNT(DISTINCT group_id) AS groups_count
                FROM dbo.GroupMembers
                WHERE sale_date >= @startDate
                  AND sale_date < @endDate";

            var summary = new AnalyticsSummary();

            using (var connection = new SqlConnection(ConnectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@startDate", SqlDbType.Date).Value = startDate.Date;
                command.Parameters.Add("@endDate", SqlDbType.Date).Value = endDate.Date.AddDays(1);

                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        summary.TouristsCount = reader.GetInt32(0);
                        summary.TotalRevenue = reader.GetDecimal(1);
                        summary.GroupsCount = reader.GetInt32(2);
                    }
                }
            }

            return summary;
        }

        public static List<TopTourInfo> GetTopTours(DateTime startDate, DateTime endDate)
        {
            var tours = new List<TopTourInfo>();

            const string sql = @"
                SELECT TOP 5
                    t.tour_name,
                    t.country,
                    COUNT(gm.group_member_id) AS tourists_count,
                    ISNULL(SUM(gm.voucher_price), 0) AS revenue
                FROM dbo.GroupMembers gm
                INNER JOIN dbo.TourGroups g ON g.group_id = gm.group_id
                INNER JOIN dbo.Tours t ON t.tour_id = g.tour_id
                WHERE gm.sale_date >= @startDate
                  AND gm.sale_date < @endDate
                GROUP BY t.tour_id, t.tour_name, t.country
                ORDER BY COUNT(gm.group_member_id) DESC, SUM(gm.voucher_price) DESC";

            using (var connection = new SqlConnection(ConnectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@startDate", SqlDbType.Date).Value = startDate.Date;
                command.Parameters.Add("@endDate", SqlDbType.Date).Value = endDate.Date.AddDays(1);

                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        tours.Add(new TopTourInfo
                        {
                            TourName = reader.GetString(0),
                            Country = reader.GetString(1),
                            TouristsCount = reader.GetInt32(2),
                            Revenue = reader.GetDecimal(3)
                        });
                    }
                }
            }

            return tours;
        }
    }

    internal class AnalyticsSummary
    {
        public int TouristsCount { get; set; }
        public decimal TotalRevenue { get; set; }
        public int GroupsCount { get; set; }
    }

    internal class TopTourInfo
    {
        public string TourName { get; set; }
        public string Country { get; set; }
        public int TouristsCount { get; set; }
        public decimal Revenue { get; set; }
    }
}
