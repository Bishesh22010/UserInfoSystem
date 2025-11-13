<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="UpdateProfile.aspx.cs" Inherits="UserInfoSystem.UpdateProfile" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Update Profile</title>
    <style>
        body { font-family: sans-serif; margin: 20px; }
        .container { max-width: 600px; margin: auto; padding: 20px; border: 1px solid #ddd; border-radius: 8px; }
        .form-group { margin-bottom: 15px; display: flex; align-items: center; }
        .form-group label {
            display: inline-block;
            width: 140px;
            font-weight: bold;
            flex-shrink: 0;
        }
        .form-group .control { flex-grow: 1; }
        .form-group input[type="text"],
        .form-group input[type="date"],
        .form-group input[type="email"],
        .form-group select,
        .form-group textarea,
        .form-group .radio-list {
            width: 100%;
            max-width: 300px;
            padding: 5px;
            box-sizing: border-box; /* Ensures padding doesn't affect width */
        }
        .buttons { margin-top: 20px; padding-top: 15px; border-top: 1px solid #eee; text-align: right; }
        .buttons a { margin-left: 10px; }
        
        /* NEW Styles for profile picture */
        .profile-pic-display {
            width: 100px;
            height: 100px;
            border-radius: 50%;
            border: 2px solid #ccc;
            object-fit: cover;
            margin-bottom: 10px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <h2>Update Your Profile</h2>
            <hr />

            <asp:Literal runat="server" ID="ltlMessage" EnableViewState="false" />

            <!-- NEW: Image Upload Section -->
            <div class="form-group">
                <label>Profile Picture:</label>
                <div class="control">
                    <asp:Image ID="imgProfilePic" runat="server" CssClass="profile-pic-display" AlternateText="Profile Picture" />
                    <br />
                    <asp:FileUpload ID="fuProfilePic" runat="server" />
                    <asp:HiddenField ID="hfCurrentImagePath" runat="server" />
                </div>
            </div>

            <div class="form-group">
                <label>Username:</label>
                <div class="control">
                    <asp:Literal ID="ltlUsername" runat="server" />
                </div>
            </div>
            <div class="form-group">
                <label for="txtFirstName">First Name:</label>
                <div class="control">
                    <asp:TextBox ID="txtFirstName" runat="server" Required="true" />
                </div>
            </div>
            <div class="form-group">
                <label for="txtLastName">Last Name:</label>
                <div class="control">
                    <asp:TextBox ID="txtLastName" runat="server" Required="true" />
                </div>
            </div>
            <div class="form-group">
                <label for="rblGender">Gender:</label>
                <div class="control">
                    <asp:RadioButtonList ID="rblGender" runat="server" RepeatDirection="Horizontal" CssClass="radio-list">
                        <asp:ListItem>Male</asp:ListItem>
                        <asp:ListItem>Female</asp:ListItem>
                        <asp:ListItem>Other</asp:ListItem>
                    </asp:RadioButtonList>
                </div>
            </div>
            <div class="form-group">
                <label for="txtBirthdate">Birthdate:</label>
                <div class="control">
                    <asp:TextBox ID="txtBirthdate" runat="server" TextMode="Date" />
                </div>
            </div>
            <div class="form-group">
                <label for="txtEmail">Email:</label>
                <div class="control">
                    <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" Required="true" />
                </div>
            </div>
            <div class="form-group">
                <label for="txtPhoneNumber">Phone Number:</label>
                <div class="control">
                    <asp:TextBox ID="txtPhoneNumber" runat="server" />
                </div>
            </div>
            <div class="form-group">
                <label for="txtAddress">Address:</label>
                <div class="control">
                    <asp:TextBox ID="txtAddress" runat="server" TextMode="MultiLine" Rows="3" />
                </div>
            </div>
            <div class="form-group">
                <label for="txtCity">City:</label>
                <div class="control">
                    <asp:TextBox ID="txtCity" runat="server" />
                </div>
            </div>
            <div class="form-group">
                <label for="txtState">State:</label>
                <div class="control">
                    <asp:TextBox ID="txtState" runat="server" />
                </div>
            </div>
            <div class="form-group">
                <label for="txtPincode">Pincode:</label>
                <div class="control">
                    <asp:TextBox ID="txtPincode" runat="server" />
                </div>
            </div>

            <div class="buttons">
                <asp:Button ID="btnSave" runat="server" Text="Save Changes" OnClick="btnSave_Click" />
                <asp:HyperLink ID="btnCancel" NavigateUrl="~/Profile.aspx" runat="server">Cancel</asp:HyperLink>
            </div>
        </div>
    </form>
</body>
</html>