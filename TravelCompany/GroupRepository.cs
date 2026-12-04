using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace TravelCompany
{
    internal static class GroupRepository
    {
        private static readonly string ConnectionString =
            ConfigurationManager
                .ConnectionStrings["Travel"]
                .ConnectionString;

        public static int CreateGroup(
            int tourId,
            string groupName,
            DateTime departureDate,
            DateTime arrivalDate,
            int plannedTouristsCount)
        {
            const string sql = @"
                INSERT INTO dbo.TourGroups
                (
                    tour_id,
                    group_name,
                    departure_date,
                    arrival_date,
                    planned_tourists_count,
                    group_status
                )
                OUTPUT INSERTED.group_id
                VALUES
                (
                    @tourId,
                    @groupName,
                    @departureDate,
                    @arrivalDate,
                    @plannedCount,
                    N'Набор'
                )";

            using (var connection = new SqlConnection(ConnectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@tourId", SqlDbType.Int).Value = tourId;
                command.Parameters.Add("@groupName", SqlDbType.NVarChar, 100).Value = groupName.Trim();
                command.Parameters.Add("@departureDate", SqlDbType.Date).Value = departureDate.Date;
                command.Parameters.Add("@arrivalDate", SqlDbType.Date).Value = arrivalDate.Date;
                command.Parameters.Add("@plannedCount", SqlDbType.Int).Value = plannedTouristsCount;

                connection.Open();
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        public static List<TourGroupInfo> GetGroups()
        {
            var groups = new List<TourGroupInfo>();

            const string sql = @"
                SELECT
                    g.group_id,
                    g.tour_id,
                    g.group_name,
                    g.departure_date,
                    g.arrival_date,
                    g.planned_tourists_count,
                    g.group_status,
                    t.tour_name,
                    t.country,
                    t.tour_price,
                    COUNT(gm.group_member_id) AS tourists_count
                FROM dbo.TourGroups g
                INNER JOIN dbo.Tours t ON t.tour_id = g.tour_id
                LEFT JOIN dbo.GroupMembers gm ON gm.group_id = g.group_id
                GROUP BY
                    g.group_id, g.tour_id, g.group_name,
                    g.departure_date, g.arrival_date,
                    g.planned_tourists_count, g.group_status,
                    t.tour_name, t.country, t.tour_price
                ORDER BY g.departure_date DESC, g.group_id DESC";

            using (var connection = new SqlConnection(ConnectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        groups.Add(new TourGroupInfo
                        {
                            GroupId = reader.GetInt32(0),
                            TourId = reader.GetInt32(1),
                            GroupName = reader.GetString(2),
                            DepartureDate = reader.GetDateTime(3),
                            ArrivalDate = reader.GetDateTime(4),
                            PlannedTouristsCount = reader.GetInt32(5),
                            GroupStatus = reader.GetString(6),
                            TourName = reader.GetString(7),
                            Country = reader.GetString(8),
                            TourPrice = reader.GetDecimal(9),
                            TouristsCount = reader.GetInt32(10)
                        });
                    }
                }
            }

            return groups;
        }

        public static void UpdateGroup(
            int groupId,
            string groupName,
            DateTime departureDate,
            DateTime arrivalDate,
            int plannedTouristsCount,
            string groupStatus)
        {
            const string sql = @"
                UPDATE dbo.TourGroups
                SET group_name = @groupName,
                    departure_date = @departureDate,
                    arrival_date = @arrivalDate,
                    planned_tourists_count = @plannedCount,
                    group_status = @groupStatus
                WHERE group_id = @groupId";

            using (var connection = new SqlConnection(ConnectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@groupId", SqlDbType.Int).Value = groupId;
                command.Parameters.Add("@groupName", SqlDbType.NVarChar, 100).Value = groupName.Trim();
                command.Parameters.Add("@departureDate", SqlDbType.Date).Value = departureDate.Date;
                command.Parameters.Add("@arrivalDate", SqlDbType.Date).Value = arrivalDate.Date;
                command.Parameters.Add("@plannedCount", SqlDbType.Int).Value = plannedTouristsCount;
                command.Parameters.Add("@groupStatus", SqlDbType.NVarChar, 30).Value = groupStatus;

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public static int GetGroupTouristsCount(int groupId)
        {
            const string sql = @"
                SELECT COUNT(*)
                FROM dbo.GroupMembers
                WHERE group_id = @groupId";

            using (var connection = new SqlConnection(ConnectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@groupId", SqlDbType.Int).Value = groupId;
                connection.Open();
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        public static List<GroupTouristInfo> GetGroupTourists(int groupId)
        {
            var tourists = new List<GroupTouristInfo>();

            const string sql = @"
                SELECT
                    gm.group_member_id,
                    t.tourist_id,
                    t.last_name,
                    t.first_name,
                    t.middle_name,
                    t.phone,
                    t.passport_data,
                    gm.voucher_price
                FROM dbo.GroupMembers gm
                INNER JOIN dbo.Tourists t ON t.tourist_id = gm.tourist_id
                WHERE gm.group_id = @groupId
                ORDER BY t.last_name, t.first_name";

            using (var connection = new SqlConnection(ConnectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@groupId", SqlDbType.Int).Value = groupId;
                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string middleName = reader.IsDBNull(4)
                            ? ""
                            : reader.GetString(4);

                        tourists.Add(new GroupTouristInfo
                        {
                            GroupMemberId = reader.GetInt32(0),
                            TouristId = reader.GetInt32(1),
                            FullName = (reader.GetString(2) + " " +
                                        reader.GetString(3) + " " +
                                        middleName).Trim(),
                            Phone = reader.GetString(5),
                            PassportData = reader.GetString(6),
                            VoucherPrice = reader.GetDecimal(7)
                        });
                    }
                }
            }

            return tourists;
        }

        public static void AddTouristToGroup(
            int groupId,
            int plannedTouristsCount,
            decimal voucherPrice,
            TouristRegistrationData tourist)
        {
            using (var connection = new SqlConnection(ConnectionString))
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        const string groupSql = @"
                            SELECT planned_tourists_count, group_status
                            FROM dbo.TourGroups WITH (UPDLOCK, HOLDLOCK)
                            WHERE group_id = @groupId";

                        int actualCapacity;
                        string groupStatus;

                        using (var command = new SqlCommand(groupSql, connection, transaction))
                        {
                            command.Parameters.Add("@groupId", SqlDbType.Int).Value = groupId;

                            using (var reader = command.ExecuteReader())
                            {
                                if (!reader.Read())
                                    throw new InvalidOperationException("Туристическая группа не найдена.");

                                actualCapacity = reader.GetInt32(0);
                                groupStatus = reader.GetString(1);
                            }
                        }

                        if (groupStatus != "Набор")
                            throw new InvalidOperationException("Добавлять туристов можно только в группы со статусом «Набор».");

                        const string countSql = @"
                            SELECT COUNT(*)
                            FROM dbo.GroupMembers WITH (UPDLOCK, HOLDLOCK)
                            WHERE group_id = @groupId";

                        int currentCount;

                        using (var command = new SqlCommand(countSql, connection, transaction))
                        {
                            command.Parameters.Add("@groupId", SqlDbType.Int).Value = groupId;
                            currentCount = Convert.ToInt32(command.ExecuteScalar());
                        }

                        if (currentCount >= actualCapacity)
                            throw new InvalidOperationException("В группе нет свободных мест.");

                        const string duplicateSql = @"
                            SELECT COUNT(*)
                            FROM dbo.Tourists
                            WHERE passport_data = @passport";

                        using (var command = new SqlCommand(duplicateSql, connection, transaction))
                        {
                            command.Parameters.Add("@passport", SqlDbType.NVarChar, 20).Value = tourist.PassportData.Trim();

                            if (Convert.ToInt32(command.ExecuteScalar()) > 0)
                                throw new InvalidOperationException("Турист с такими паспортными данными уже существует в базе данных.");
                        }

                        const string touristSql = @"
                            INSERT INTO dbo.Tourists
                            (
                                last_name, first_name, middle_name,
                                passport_data, gender, birth_date, phone, email
                            )
                            OUTPUT INSERTED.tourist_id
                            VALUES
                            (
                                @lastName, @firstName, @middleName,
                                @passport, @gender, @birthDate, @phone, @email
                            )";

                        int touristId;

                        using (var command = new SqlCommand(touristSql, connection, transaction))
                        {
                            command.Parameters.Add("@lastName", SqlDbType.NVarChar, 50).Value = tourist.LastName.Trim();
                            command.Parameters.Add("@firstName", SqlDbType.NVarChar, 50).Value = tourist.FirstName.Trim();
                            command.Parameters.Add("@middleName", SqlDbType.NVarChar, 50).Value =
                                string.IsNullOrWhiteSpace(tourist.MiddleName) ? (object)DBNull.Value : tourist.MiddleName.Trim();
                            command.Parameters.Add("@passport", SqlDbType.NVarChar, 20).Value = tourist.PassportData.Trim();
                            command.Parameters.Add("@gender", SqlDbType.NChar, 1).Value = tourist.Gender;
                            command.Parameters.Add("@birthDate", SqlDbType.Date).Value = tourist.BirthDate.Date;
                            command.Parameters.Add("@phone", SqlDbType.NVarChar, 20).Value = tourist.Phone.Trim();
                            command.Parameters.Add("@email", SqlDbType.NVarChar, 100).Value =
                                string.IsNullOrWhiteSpace(tourist.Email) ? (object)DBNull.Value : tourist.Email.Trim();

                            touristId = Convert.ToInt32(command.ExecuteScalar());
                        }

                        const string memberSql = @"
                            INSERT INTO dbo.GroupMembers
                            (
                                tourist_id, group_id, sale_date, voucher_price, children_count
                            )
                            VALUES
                            (
                                @touristId, @groupId, @saleDate, @voucherPrice, NULL
                            )";

                        using (var command = new SqlCommand(memberSql, connection, transaction))
                        {
                            command.Parameters.Add("@touristId", SqlDbType.Int).Value = touristId;
                            command.Parameters.Add("@groupId", SqlDbType.Int).Value = groupId;
                            command.Parameters.Add("@saleDate", SqlDbType.Date).Value = DateTime.Today;

                            var price = command.Parameters.Add("@voucherPrice", SqlDbType.Decimal);
                            price.Precision = 10;
                            price.Scale = 2;
                            price.Value = voucherPrice;

                            command.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public static void RemoveTouristFromGroup(int groupId, int groupMemberId)
        {
            using (var connection = new SqlConnection(ConnectionString))
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        const string statusSql = @"
                            SELECT group_status
                            FROM dbo.TourGroups WITH (UPDLOCK, HOLDLOCK)
                            WHERE group_id = @groupId";

                        string status;

                        using (var command = new SqlCommand(statusSql, connection, transaction))
                        {
                            command.Parameters.Add("@groupId", SqlDbType.Int).Value = groupId;
                            status = command.ExecuteScalar() as string;

                            if (status == null)
                                throw new InvalidOperationException("Туристическая группа не найдена.");
                        }

                        if (status != "Набор")
                            throw new InvalidOperationException("Удалять участников можно только из групп со статусом «Набор».");

                        const string deleteSql = @"
                            DELETE FROM dbo.GroupMembers
                            WHERE group_member_id = @memberId
                              AND group_id = @groupId";

                        using (var command = new SqlCommand(deleteSql, connection, transaction))
                        {
                            command.Parameters.Add("@memberId", SqlDbType.Int).Value = groupMemberId;
                            command.Parameters.Add("@groupId", SqlDbType.Int).Value = groupId;

                            if (command.ExecuteNonQuery() == 0)
                                throw new InvalidOperationException("Участник уже отсутствует в этой группе.");
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }
    }

    public class GroupTouristInfo
    {
        public int GroupMemberId { get; set; }
        public int TouristId { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string PassportData { get; set; }
        public decimal VoucherPrice { get; set; }
    }

    public class TourGroupInfo
    {
        public int GroupId { get; set; }
        public int TourId { get; set; }
        public string GroupName { get; set; }
        public DateTime DepartureDate { get; set; }
        public DateTime ArrivalDate { get; set; }
        public int PlannedTouristsCount { get; set; }
        public string GroupStatus { get; set; }
        public string TourName { get; set; }
        public string Country { get; set; }
        public decimal TourPrice { get; set; }
        public int TouristsCount { get; set; }

        public int FreePlaces
        {
            get { return PlannedTouristsCount - TouristsCount; }
        }
    }

    public class TouristRegistrationData
    {
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string PassportData { get; set; }
        public string Gender { get; set; }
        public DateTime BirthDate { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
    }
}
