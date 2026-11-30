using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using SmartCampusPortal.Models;

namespace SmartCampusPortal.DAL
{
    // Data Access Layer: all ADO.NET code for the ServiceRequests table
    public class ServiceRequestDAL
    {
        private readonly string _connStr =
            ConfigurationManager.ConnectionStrings["CampusConnection"].ConnectionString;

        private const string Columns =
            "RequestId, StudentName, Department, ServiceType, Description, Priority, Status, RequestDate";

        // READ - list, with optional search text and status filter
        public List<ServiceRequest> GetAll(string search = null, string status = null)
        {
            var list = new List<ServiceRequest>();

            using (var con = new SqlConnection(_connStr))
            using (var cmd = new SqlCommand())
            {
                cmd.Connection = con;
                string sql = "SELECT " + Columns + " FROM ServiceRequests WHERE 1 = 1";

                if (!string.IsNullOrWhiteSpace(search))
                {
                    sql += " AND (StudentName LIKE @search OR Department LIKE @search OR Description LIKE @search)";
                    cmd.Parameters.AddWithValue("@search", "%" + search.Trim() + "%");
                }
                if (!string.IsNullOrWhiteSpace(status) && status != "All")
                {
                    sql += " AND Status = @status";
                    cmd.Parameters.AddWithValue("@status", status);
                }
                cmd.CommandText = sql + " ORDER BY RequestDate DESC";

                con.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(Map(dr));
                    }
                }
            }
            return list;
        }

        // READ - one request (null when not found)
        public ServiceRequest GetById(int id)
        {
            using (var con = new SqlConnection(_connStr))
            using (var cmd = new SqlCommand(
                "SELECT " + Columns + " FROM ServiceRequests WHERE RequestId = @id", con))
            {
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    return dr.Read() ? Map(dr) : null;
                }
            }
        }

        // CREATE - returns the new RequestId
        public int Insert(ServiceRequest r)
        {
            using (var con = new SqlConnection(_connStr))
            using (var cmd = new SqlCommand(
                "INSERT INTO ServiceRequests (StudentName, Department, ServiceType, Description, Priority, Status) " +
                "OUTPUT INSERTED.RequestId " +
                "VALUES (@name, @dept, @type, @desc, @priority, @status)", con))
            {
                FillParameters(cmd, r);
                con.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        // UPDATE - false when the id does not exist
        public bool Update(ServiceRequest r)
        {
            using (var con = new SqlConnection(_connStr))
            using (var cmd = new SqlCommand(
                "UPDATE ServiceRequests SET StudentName = @name, Department = @dept, ServiceType = @type, " +
                "Description = @desc, Priority = @priority, Status = @status WHERE RequestId = @id", con))
            {
                FillParameters(cmd, r);
                cmd.Parameters.AddWithValue("@id", r.RequestId);
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // DELETE - false when the id does not exist
        public bool Delete(int id)
        {
            using (var con = new SqlConnection(_connStr))
            using (var cmd = new SqlCommand("DELETE FROM ServiceRequests WHERE RequestId = @id", con))
            {
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // Counts for the dashboard
        public DashboardSummary GetSummary()
        {
            var s = new DashboardSummary();

            using (var con = new SqlConnection(_connStr))
            using (var cmd = new SqlCommand(
                "SELECT COUNT(*), " +
                "ISNULL(SUM(CASE WHEN Status = 'Pending' THEN 1 ELSE 0 END), 0), " +
                "ISNULL(SUM(CASE WHEN Status = 'In Progress' THEN 1 ELSE 0 END), 0), " +
                "ISNULL(SUM(CASE WHEN Status = 'Completed' THEN 1 ELSE 0 END), 0), " +
                "ISNULL(SUM(CASE WHEN Priority = 'High' AND Status <> 'Completed' THEN 1 ELSE 0 END), 0) " +
                "FROM ServiceRequests", con))
            {
                con.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        s.Total = dr.GetInt32(0);
                        s.Pending = dr.GetInt32(1);
                        s.InProgress = dr.GetInt32(2);
                        s.Completed = dr.GetInt32(3);
                        s.HighPriority = dr.GetInt32(4);
                    }
                }
            }
            return s;
        }

        // ---------- Helpers ----------
        private static ServiceRequest Map(SqlDataReader dr)
        {
            return new ServiceRequest
            {
                RequestId = dr.GetInt32(0),
                StudentName = dr.GetString(1),
                Department = dr.GetString(2),
                ServiceType = dr.GetString(3),
                Description = dr.GetString(4),
                Priority = dr.GetString(5),
                Status = dr.GetString(6),
                RequestDate = dr.GetDateTime(7)
            };
        }

        private static void FillParameters(SqlCommand cmd, ServiceRequest r)
        {
            cmd.Parameters.AddWithValue("@name", r.StudentName);
            cmd.Parameters.AddWithValue("@dept", r.Department);
            cmd.Parameters.AddWithValue("@type", r.ServiceType);
            cmd.Parameters.AddWithValue("@desc", r.Description);
            cmd.Parameters.AddWithValue("@priority", string.IsNullOrEmpty(r.Priority) ? "Medium" : r.Priority);
            cmd.Parameters.AddWithValue("@status", string.IsNullOrEmpty(r.Status) ? "Pending" : r.Status);
        }
    }
}
