


using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace WebForm_CRUD_GV
{
    public partial class Default : System.Web.UI.Page
    {
        string cs = ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadGridView();
            }
        }

        private void LoadGridView()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Employees", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvEmployees.DataSource = dt;
                gvEmployees.DataBind();
            }
        }

        // INSERT
        protected void btnInsert_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"INSERT INTO Employees 
                                (Name, Age, Role, JoiningDate, PhoneNumber) 
                                VALUES (@Name, @Age, @Role, @JoiningDate, @PhoneNumber)";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim());
                cmd.Parameters.AddWithValue("@Age", Convert.ToInt32(txtAge.Text));
                cmd.Parameters.AddWithValue("@Role", txtRole.Text.Trim());
                cmd.Parameters.AddWithValue("@JoiningDate", Convert.ToDateTime(txtDate.Text));
                cmd.Parameters.AddWithValue("@PhoneNumber", txtPhone.Text.Trim());

                con.Open();
                cmd.ExecuteNonQuery();
            }

            ClearFields();
            LoadGridView();
        }

        // SELECT ROW (VERY IMPORTANT FOR UPDATE)
        protected void gvEmployees_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridViewRow row = gvEmployees.SelectedRow;

            hfId.Value = gvEmployees.DataKeys[row.RowIndex].Value.ToString();
            txtName.Text = row.Cells[1].Text;
            txtAge.Text = row.Cells[2].Text;
            txtRole.Text = row.Cells[3].Text;
            txtDate.Text = Convert.ToDateTime(row.Cells[4].Text).ToString("yyyy-MM-dd");
            txtPhone.Text = row.Cells[5].Text;
        }

        // UPDATE
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(hfId.Value))
            {
                return; 
            }

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"UPDATE Employees SET 
                                Name=@Name,
                                Age=@Age,
                                Role=@Role,
                                JoiningDate=@JoiningDate,
                                PhoneNumber=@PhoneNumber
                                WHERE Id=@Id";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Id", Convert.ToInt32(hfId.Value));
                cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim());
                cmd.Parameters.AddWithValue("@Age", Convert.ToInt32(txtAge.Text));
                cmd.Parameters.AddWithValue("@Role", txtRole.Text.Trim());
                cmd.Parameters.AddWithValue("@JoiningDate", Convert.ToDateTime(txtDate.Text));
                cmd.Parameters.AddWithValue("@PhoneNumber", txtPhone.Text.Trim());

                con.Open();
                cmd.ExecuteNonQuery();
            }

            ClearFields();
            LoadGridView();
        }

        // DELETE
        protected void gvEmployees_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int id = Convert.ToInt32(gvEmployees.DataKeys[e.RowIndex].Value);

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = "DELETE FROM Employees WHERE Id=@Id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Id", id);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            LoadGridView();
        }

        // SEARCH
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = "SELECT * FROM Employees WHERE Id=@Id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Id", Convert.ToInt32(txtSearchId.Text));

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvEmployees.DataSource = dt;
                gvEmployees.DataBind();
            }
        }

        protected void btnShowAll_Click(object sender, EventArgs e)
        {
            LoadGridView();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            hfId.Value = "";
            txtName.Text = "";
            txtAge.Text = "";
            txtRole.Text = "";
            txtDate.Text = "";
            txtPhone.Text = "";
            txtSearchId.Text = "";
        }
    }
}


