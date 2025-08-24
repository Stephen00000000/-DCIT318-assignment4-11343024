namespace MedicalAppointmentSystem
{
    partial class AppointmentForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ComboBox comboBoxDoctor;
        private System.Windows.Forms.ComboBox comboBoxPatient;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.TextBox textBoxNotes;
        private System.Windows.Forms.Button btnBook;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private void InitializeComponent()
        {
            this.comboBoxDoctor = new System.Windows.Forms.ComboBox();
            this.comboBoxPatient = new System.Windows.Forms.ComboBox();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.textBoxNotes = new System.Windows.Forms.TextBox();
            this.btnBook = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(20, 20);
            this.label1.Size = new System.Drawing.Size(100, 23);
            this.label1.Text = "Doctor:";
            // 
            // comboBoxDoctor
            // 
            this.comboBoxDoctor.Location = new System.Drawing.Point(130, 20);
            this.comboBoxDoctor.Size = new System.Drawing.Size(200, 24);
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(20, 60);
            this.label2.Size = new System.Drawing.Size(100, 23);
            this.label2.Text = "Patient:";
            // 
            // comboBoxPatient
            // 
            this.comboBoxPatient.Location = new System.Drawing.Point(130, 60);
            this.comboBoxPatient.Size = new System.Drawing.Size(200, 24);
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(20, 100);
            this.label3.Size = new System.Drawing.Size(100, 23);
            this.label3.Text = "Date:";
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(130, 100);
            this.dateTimePicker1.Size = new System.Drawing.Size(200, 24);
            // 
            // label4
            // 
            this.label4.Location = new System.Drawing.Point(20, 140);
            this.label4.Size = new System.Drawing.Size(100, 23);
            this.label4.Text = "Notes:";
            // 
            // textBoxNotes
            // 
            this.textBoxNotes.Location = new System.Drawing.Point(130, 140);
            this.textBoxNotes.Size = new System.Drawing.Size(200, 24);
            // 
            // btnBook
            // 
            this.btnBook.Location = new System.Drawing.Point(130, 180);
            this.btnBook.Size = new System.Drawing.Size(120, 35);
            this.btnBook.Text = "Book";
            this.btnBook.Click += new System.EventHandler(this.btnBook_Click);
            // 
            // AppointmentForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(370, 240);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.comboBoxDoctor);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.comboBoxPatient);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.textBoxNotes);
            this.Controls.Add(this.btnBook);
            this.Name = "AppointmentForm";
            this.Text = "Book Appointment";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
