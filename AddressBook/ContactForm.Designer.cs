namespace AddressBook
{
    partial class ContactForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblOrganization;
        private System.Windows.Forms.Label lblLastName;
        private System.Windows.Forms.Label lblFirstName;
        private System.Windows.Forms.Label lblMiddleName;
        private System.Windows.Forms.Label lblPosition;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblMobilePhone;

        private System.Windows.Forms.TextBox txtOrganization;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.TextBox txtMiddleName;
        private System.Windows.Forms.TextBox txtPosition;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtMobilePhone;

        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblOrganization = new System.Windows.Forms.Label();
            this.lblLastName = new System.Windows.Forms.Label();
            this.lblFirstName = new System.Windows.Forms.Label();
            this.lblMiddleName = new System.Windows.Forms.Label();
            this.lblPosition = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblMobilePhone = new System.Windows.Forms.Label();

            this.txtOrganization = new System.Windows.Forms.TextBox();
            this.txtLastName = new System.Windows.Forms.TextBox();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.txtMiddleName = new System.Windows.Forms.TextBox();
            this.txtPosition = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtMobilePhone = new System.Windows.Forms.TextBox();

            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();

            this.SuspendLayout();

            // Labels
            this.lblOrganization.Text = "Организация:";
            this.lblOrganization.Location = new System.Drawing.Point(12, 15);
            this.lblOrganization.Size = new System.Drawing.Size(80, 20);

            this.lblLastName.Text = "Фамилия:";
            this.lblLastName.Location = new System.Drawing.Point(12, 50);
            this.lblLastName.Size = new System.Drawing.Size(80, 20);

            this.lblFirstName.Text = "Имя:";
            this.lblFirstName.Location = new System.Drawing.Point(12, 85);
            this.lblFirstName.Size = new System.Drawing.Size(80, 20);

            this.lblMiddleName.Text = "Отчество:";
            this.lblMiddleName.Location = new System.Drawing.Point(12, 120);
            this.lblMiddleName.Size = new System.Drawing.Size(80, 20);

            this.lblPosition.Text = "Должность:";
            this.lblPosition.Location = new System.Drawing.Point(12, 155);
            this.lblPosition.Size = new System.Drawing.Size(80, 20);

            this.lblEmail.Text = "Email:";
            this.lblEmail.Location = new System.Drawing.Point(12, 190);
            this.lblEmail.Size = new System.Drawing.Size(80, 20);

            this.lblMobilePhone.Text = "Телефон:";
            this.lblMobilePhone.Location = new System.Drawing.Point(12, 225);
            this.lblMobilePhone.Size = new System.Drawing.Size(80, 20);

            // TextBoxes
            this.txtOrganization.Location = new System.Drawing.Point(100, 12);
            this.txtOrganization.Size = new System.Drawing.Size(200, 20);

            this.txtLastName.Location = new System.Drawing.Point(100, 47);
            this.txtLastName.Size = new System.Drawing.Size(200, 20);

            this.txtFirstName.Location = new System.Drawing.Point(100, 82);
            this.txtFirstName.Size = new System.Drawing.Size(200, 20);

            this.txtMiddleName.Location = new System.Drawing.Point(100, 117);
            this.txtMiddleName.Size = new System.Drawing.Size(200, 20);

            this.txtPosition.Location = new System.Drawing.Point(100, 152);
            this.txtPosition.Size = new System.Drawing.Size(200, 20);

            this.txtEmail.Location = new System.Drawing.Point(100, 187);
            this.txtEmail.Size = new System.Drawing.Size(200, 20);

            this.txtMobilePhone.Location = new System.Drawing.Point(100, 222);
            this.txtMobilePhone.Size = new System.Drawing.Size(200, 20);

            // Buttons
            this.btnSave.Text = "Сохранить";
            this.btnSave.Location = new System.Drawing.Point(100, 260);
            this.btnSave.Size = new System.Drawing.Size(75, 23);
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            this.btnCancel.Text = "Отмена";
            this.btnCancel.Location = new System.Drawing.Point(225, 260);
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            // Form
            this.ClientSize = new System.Drawing.Size(330, 300);
            this.Controls.Add(this.lblOrganization);
            this.Controls.Add(this.lblLastName);
            this.Controls.Add(this.lblFirstName);
            this.Controls.Add(this.lblMiddleName);
            this.Controls.Add(this.lblPosition);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.lblMobilePhone);

            this.Controls.Add(this.txtOrganization);
            this.Controls.Add(this.txtLastName);
            this.Controls.Add(this.txtFirstName);
            this.Controls.Add(this.txtMiddleName);
            this.Controls.Add(this.txtPosition);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.txtMobilePhone);

            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);

            this.Name = "ContactForm";
            this.Text = "Контакт";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
