using System.Data.SqlClient;
using System.Security;

namespace EchoRetailMaui;

public partial class SignUpPage : ContentPage
{
    public SignUpPage()
    {
        InitializeComponent();
    }
    private async void OnCreateAccountClicked(object sender, EventArgs e)
    {
        // Collect the user's input from the Entry controls
        string username = usernameEntry.Text;
        string email = emailEntry.Text;
        string password = passwordEntry.Text;
        string confirmPassword = confirmPasswordEntry.Text;

        // Validate the user's input
        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(confirmPassword))
        {
            await DisplayAlert("Error", "Please fill in all fields", "OK");
            return;
        }
        else if (password != confirmPassword)
        {
            await DisplayAlert("Error", "Passwords do not match", "OK");
            return;
        }

        // Create a connection to the SQL Server database
        string connectionString = "Data Source=RAYNE\\SOCSQLSERVER;Initial Catalog=EchoVineRetail;Integrated Security=True";
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            // Open the connection
            await connection.OpenAsync();

            // Create a SQL INSERT statement to add a new record to the database
            string sql = "INSERT INTO UserAccounts (Username, Email, Password) VALUES (@Username, @Email, @Password)";
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                // Set the parameter values for the SQL INSERT statement
                command.Parameters.AddWithValue("@Username", username);
                command.Parameters.AddWithValue("@Email", email);
                command.Parameters.AddWithValue("@Password", password);

                // Execute the SQL INSERT statement
                int rowsAffected = await command.ExecuteNonQueryAsync();

                // Check if the record was added to the database
                if (rowsAffected > 0)
                {
                    // Navigate to the home page
                    await Navigation.PushAsync(new MainPage());
                }
                else
                {
                    // Display an error message
                    await DisplayAlert("Error", "Failed to create account", "OK");
                }
            }
        }
    }
}