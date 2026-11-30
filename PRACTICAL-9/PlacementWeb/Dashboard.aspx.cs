using System;
using System.Configuration;
using System.Data.SqlClient;

namespace PlacementWeb
{
    public partial class Dashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadSummary();
            }
        }

        // Summary cards using ADO.NET
        private void LoadSummary()
        {
            string connStr = ConfigurationManager.ConnectionStrings["PlacementDB"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connStr))
            {
                string sql = "SELECT COUNT(*), " +
                             "SUM(CASE WHEN Status='Placed' THEN 1 ELSE 0 END), " +
                             "ISNULL(MAX(Package),0), " +
                             "ISNULL(AVG(Package),0) FROM Placements";
                SqlCommand cmd = new SqlCommand(sql, con);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    lblTotal.Text = dr[0].ToString();
                    lblPlaced.Text = dr[1].ToString();
                    lblMax.Text = Convert.ToDecimal(dr[2]).ToString("0.00");
                    lblAvg.Text = Convert.ToDecimal(dr[3]).ToString("0.00");
                }
            }
        }
    }
}