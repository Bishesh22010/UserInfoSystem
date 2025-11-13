using System;
using System.Configuration;
using System.Data.SqlClient;

namespace UserInfoSystem
{
    public partial class AddAchievement : System.Web.UI.Page
    {
        private readonly string _connectionString = ConfigurationManager.ConnectionStrings["UserInfoDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            
            if (Session["UserId"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            
            string sqlQuery = @"
                INSERT INTO Achievements 
                    (UserId, AchievementType, InstitutionName, Grade, YearOfCompletion) 
                VALUES 
                    (@UserId, @AchievementType, @InstitutionName, @Grade, @YearOfCompletion)";

            try
            {
                using (SqlConnection con = new SqlConnection(_connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(sqlQuery, con))
                    {
                        
                        cmd.Parameters.AddWithValue("@UserId", Session["UserId"].ToString());
                        cmd.Parameters.AddWithValue("@AchievementType", ddlAchievementType.SelectedValue);
                        cmd.Parameters.AddWithValue("@InstitutionName", txtInstitutionName.Text);

                        
                        cmd.Parameters.AddWithValue("@Grade", string.IsNullOrEmpty(txtGrade.Text)
                            ? (object)DBNull.Value
                            : txtGrade.Text);

                        
                        cmd.Parameters.AddWithValue("@YearOfCompletion", string.IsNullOrEmpty(txtYearOfCompletion.Text)
                            ? (object)DBNull.Value
                            : Convert.ToInt32(txtYearOfCompletion.Text));

                        
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                Response.Redirect("AchievementsList.aspx");
            }
            catch (Exception ex)
            {
                ltlMessage.Text = "<p style='color:red;'>Error saving achievement: " + ex.Message + "</p>";
            }
        }
    }
}
