using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace MedicalAppointmentSystem
{
    public partial class AppointmentForm : Form
    {
        public AppointmentForm()
        {
            InitializeComponent();
        }

        private void btnBook_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = DBHelper.GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("INSERT INTO Appointments (DoctorID, PatientID, AppointmentDate, Notes) VALUES (@DoctorID, @PatientID, @AppointmentDate, @Notes)", conn);
                    cmd.Parameters.AddWithValue("@DoctorID", comboBoxDoctor.SelectedValue);
                    cmd.Parameters.AddWithValue("@PatientID", comboBoxPatient.SelectedValue);
                    cmd.Parameters.AddWithValue("@AppointmentDate", dateTimePicker1.Value);
                    cmd.Parameters.AddWithValue("@Notes", textBoxNotes.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Appointment booked successfully!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }
    }
}
