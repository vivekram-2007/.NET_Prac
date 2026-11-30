using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace InventoryWeb
{
    public partial class Inventory : System.Web.UI.Page
    {
        // Connection string is read from Web.config
        private readonly string connStr =
            ConfigurationManager.ConnectionStrings["InventoryDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadData();
            }
        }

        // ---------- READ ----------
        private void LoadData()
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Products", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                GridView1.DataSource = dt;
                GridView1.DataBind();
            }
        }

        // ---------- CREATE ----------
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                string sql = "INSERT INTO Products (ProductName, Category, Quantity, Price) " +
                             "VALUES (@name, @cat, @qty, @price)";
                SqlCommand cmd = new SqlCommand(sql, con);
                FillParameters(cmd);

                con.Open();
                cmd.ExecuteNonQuery();
            }
            lblMsg.Text = "Product added.";
            LoadData();
            ClearFields();
        }

        // ---------- UPDATE ----------
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtId.Text == "")
            {
                lblMsg.Text = "Select a product from the grid first.";
                return;
            }

            using (SqlConnection con = new SqlConnection(connStr))
            {
                string sql = "UPDATE Products SET ProductName=@name, Category=@cat, " +
                             "Quantity=@qty, Price=@price WHERE ProductId=@id";
                SqlCommand cmd = new SqlCommand(sql, con);
                FillParameters(cmd);
                cmd.Parameters.AddWithValue("@id", int.Parse(txtId.Text));

                con.Open();
                cmd.ExecuteNonQuery();
            }
            lblMsg.Text = "Product updated.";
            LoadData();
            ClearFields();
        }

        // ---------- DELETE ----------
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtId.Text == "")
            {
                lblMsg.Text = "Select a product from the grid first.";
                return;
            }

            using (SqlConnection con = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM Products WHERE ProductId=@id", con);
                cmd.Parameters.AddWithValue("@id", int.Parse(txtId.Text));

                con.Open();
                cmd.ExecuteNonQuery();
            }
            lblMsg.Text = "Product deleted.";
            LoadData();
            ClearFields();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
            lblMsg.Text = "";
        }

        // ---------- Select a row -> fill the textboxes ----------
        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtId.Text = GridView1.SelectedDataKey.Value.ToString();
            txtName.Text = GridView1.SelectedRow.Cells[2].Text;
            txtCategory.Text = GridView1.SelectedRow.Cells[3].Text;
            txtQty.Text = GridView1.SelectedRow.Cells[4].Text;
            txtPrice.Text = GridView1.SelectedRow.Cells[5].Text;
        }

        // ---------- Helpers ----------
        private void FillParameters(SqlCommand cmd)
        {
            cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
            cmd.Parameters.AddWithValue("@cat", txtCategory.Text.Trim());
            cmd.Parameters.AddWithValue("@qty", int.Parse(txtQty.Text));
            cmd.Parameters.AddWithValue("@price", decimal.Parse(txtPrice.Text));
        }

        private void ClearFields()
        {
            txtId.Text = "";
            txtName.Text = "";
            txtCategory.Text = "";
            txtQty.Text = "";
            txtPrice.Text = "";
        }
    }
}