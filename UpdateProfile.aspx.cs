using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI;
using System.IO; // Added for file operations

namespace UserInfoSystem
{
    public partial class UpdateProfile : System.Web.UI.Page
    {
        private readonly string _connectionString = ConfigurationManager.ConnectionStrings["UserInfoDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }
            if (!IsPostBack)
            {
                LoadUserData();
            }
        }
        private void LoadUserData()
        {
            // Assuming the column for the photo path is 'PhotographPath'
            string sqlQuery = "SELECT * FROM Users WHERE UserId = @UserId";

            try
            {
                using (SqlConnection con = new SqlConnection(_connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(sqlQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@UserId", Session["UserId"].ToString());
                        con.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtFirstName.Text = reader["FirstName"].ToString();
                                txtLastName.Text = reader["LastName"].ToString();
                                ltlUsername.Text = reader["Username"].ToString();
                                txtEmail.Text = reader["Email"].ToString();
                                txtPhoneNumber.Text = reader["PhoneNumber"].ToString();
                                txtAddress.Text = reader["Address"].ToString();
                                txtPincode.Text = reader["Pincode"].ToString();
                                txtCity.Text = reader["City"].ToString();
                                txtState.Text = reader["State"].ToString();

                                if (reader["Gender"] != DBNull.Value)
                                {
                                    rblGender.SelectedValue = reader["Gender"].ToString();
                                }
                                if (reader["Birthdate"] != DBNull.Value)
                                {
                                    DateTime bday = (DateTime)reader["Birthdate"];
                                    txtBirthdate.Text = bday.ToString("yyyy-MM-dd");
                                }

                                // --- NEW: Load Profile Picture ---
                                if (reader["PhotoPath"] != DBNull.Value)
                                {
                                    string imagePath = reader["PhotoPath"].ToString();
                                    if (!string.IsNullOrEmpty(imagePath))
                                    {
                                        // Use Page.ResolveUrl to correctly handle '~' paths
                                        imgProfilePic.ImageUrl = Page.ResolveUrl(imagePath);
                                        hfCurrentImagePath.Value = imagePath; // Store for later
                                    }
                                    else
                                    {
                                        // Set a default image
                                        imgProfilePic.ImageUrl = Page.ResolveUrl("~/Images/default-avatar.png");
                                    }
                                }
                                else
                                {
                                    // Set a default image if DB value is NULL
                                    imgProfilePic.ImageUrl = Page.ResolveUrl("~/Images/default-avatar.png");
                                }
                                // --- End of New Code ---
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ltlMessage.Text = "<p style='color:red;'>Error loading profile: " + ex.Message + "</p>";
            }
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            string userId = Session["UserId"].ToString();
            string newImagePath = hfCurrentImagePath.Value; // Default to current image

            try
            {
                // --- NEW: Handle File Upload ---
                if (fuProfilePic.HasFile)
                {
                    // 1. Validate file
                    string extension = Path.GetExtension(fuProfilePic.FileName).ToLower();
                    if (extension != ".jpg" && extension != ".png" && extension != ".jpeg" && extension != ".gif")
                    {
                        ltlMessage.Text = "<p style='color:red;'>Only .jpg, .png, .jpeg, or .gif files are allowed.</p>";
                        return; // Stop processing
                    }

                    // 2. Create unique filename and path
                    string fileName = userId + "_" + Guid.NewGuid().ToString("N") + extension;
                    string physicalSaveDir = Server.MapPath("~/Uploads/Users/");
                    string fullPhysicalPath = Path.Combine(physicalSaveDir, fileName);

                    // 3. Ensure directory exists
                    if (!Directory.Exists(physicalSaveDir))
                    {
                        Directory.CreateDirectory(physicalSaveDir);
                    }

                    // 4. Save new file
                    fuProfilePic.SaveAs(fullPhysicalPath);

                    // 5. Set new path for database
                    newImagePath = "~/Uploads/Users/" + fileName;

                    // 6. Delete old file (optional but recommended)
                    if (!string.IsNullOrEmpty(hfCurrentImagePath.Value))
                    {
                        string oldPhysicalPath = Server.MapPath(hfCurrentImagePath.Value);
                        if (File.Exists(oldPhysicalPath))
                        {
                            try
                            {
                                File.Delete(oldPhysicalPath);
                            }
                            catch (Exception ex)
                            {
                                // Log this error, but don't stop the update
                                System.Diagnostics.Debug.WriteLine("Error deleting old file: " + ex.Message);
                            }
                        }
                    }
                }
                // --- End of New Code ---

                // --- MODIFIED: Update SQL Query ---
                string sqlQuery = @"
                    UPDATE Users 
                    SET FirstName = @FirstName, 
                        LastName = @LastName, 
                        Gender = @Gender, 
                        Birthdate = @Birthdate, 
                        Email = @Email, 
                        PhoneNumber = @PhoneNumber, 
                        Address = @Address, 
                        Pincode = @Pincode, 
                        City = @City, 
                        State = @State,
                        PhotoPath = @PhotoPath 
                    WHERE UserId = @UserId";

                using (SqlConnection con = new SqlConnection(_connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(sqlQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text);
                        cmd.Parameters.AddWithValue("@LastName", txtLastName.Text);
                        cmd.Parameters.AddWithValue("@Gender", rblGender.SelectedValue);
                        cmd.Parameters.AddWithValue("@Birthdate", string.IsNullOrEmpty(txtBirthdate.Text)
                            ? (object)DBNull.Value
                            : Convert.ToDateTime(txtBirthdate.Text));

                        cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                        cmd.Parameters.AddWithValue("@PhoneNumber", txtPhoneNumber.Text);
                        cmd.Parameters.AddWithValue("@Address", txtAddress.Text);
                        cmd.Parameters.AddWithValue("@Pincode", txtPincode.Text);
                        cmd.Parameters.AddWithValue("@City", txtCity.Text);
                        cmd.Parameters.AddWithValue("@State", txtState.Text);
                        cmd.Parameters.AddWithValue("@UserId", userId);

                        // --- NEW: Add PhotographPath parameter ---
                        cmd.Parameters.AddWithValue("@PhotoPath", newImagePath);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                Response.Redirect("Profile.aspx");
            }
            catch (Exception ex)
            {
                ltlMessage.Text = "<p style='color:red;'>Error saving profile: " + ex.Message + "</p>";
            }
        }
    }
}