namespace Employee
{
    namespace PayrollSystemWinForms
    {
        partial class Form1 : System.Windows.Forms.Form // Ensure Form1 inherits from System.Windows.Forms.Form
        {
            /// <summary>
            /// Required designer variable.
            /// </summary>
            private System.ComponentModel.IContainer components = null;

            /// <summary>
            /// Clean up resources.
            /// </summary>
            protected override void Dispose(bool disposing)
            {
                if (disposing && (components != null))
                {
                    components.Dispose();
                }
                base.Dispose(disposing);
            }

            #region Windows Form Designer generated code

            private void InitializeComponent()
            {
                this.lblFirstName = new System.Windows.Forms.Label();
                this.lblLastName = new System.Windows.Forms.Label();
                this.lblSSN = new System.Windows.Forms.Label();
                this.txtFirstName = new System.Windows.Forms.TextBox();
                this.txtLastName = new System.Windows.Forms.TextBox();
                this.txtSSN = new System.Windows.Forms.TextBox();
                this.groupBoxType = new System.Windows.Forms.GroupBox();
                this.rdoCommission = new System.Windows.Forms.RadioButton();
                this.rdoHourly = new System.Windows.Forms.RadioButton();
                this.rdoSalaried = new System.Windows.Forms.RadioButton();
                this.lblField1 = new System.Windows.Forms.Label();
                this.lblField2 = new System.Windows.Forms.Label();
                this.txtField1 = new System.Windows.Forms.TextBox();
                this.txtField2 = new System.Windows.Forms.TextBox();
                this.btnAddEmployee = new System.Windows.Forms.Button();
                this.lstEmployees = new System.Windows.Forms.ListBox();
                this.groupBoxType.SuspendLayout();
                this.SuspendLayout();
                // 
                // lblFirstName
                // 
                this.lblFirstName.AutoSize = true;
                this.lblFirstName.Location = new System.Drawing.Point(20, 20);
                this.lblFirstName.Name = "lblFirstName";
                this.lblFirstName.Size = new System.Drawing.Size(67, 15);
                this.lblFirstName.TabIndex = 0;
                this.lblFirstName.Text = "First Name:";
                // 
                // txtFirstName
                // 
                this.txtFirstName.Location = new System.Drawing.Point(120, 17);
                this.txtFirstName.Name = "txtFirstName";
                this.txtFirstName.Size = new System.Drawing.Size(180, 23);
                this.txtFirstName.TabIndex = 1;
                // 
                // lblLastName
                // 
                this.lblLastName.AutoSize = true;
                this.lblLastName.Location = new System.Drawing.Point(20, 55);
                this.lblLastName.Name = "lblLastName";
                this.lblLastName.Size = new System.Drawing.Size(66, 15);
                this.lblLastName.TabIndex = 2;
                this.lblLastName.Text = "Last Name:";
                // 
                // txtLastName
                // 
                this.txtLastName.Location = new System.Drawing.Point(120, 52);
                this.txtLastName.Name = "txtLastName";
                this.txtLastName.Size = new System.Drawing.Size(180, 23);
                this.txtLastName.TabIndex = 3;
                // 
                // lblSSN
                // 
                this.lblSSN.AutoSize = true;
                this.lblSSN.Location = new System.Drawing.Point(20, 90);
                this.lblSSN.Name = "lblSSN";
                this.lblSSN.Size = new System.Drawing.Size(32, 15);
                this.lblSSN.TabIndex = 4;
                this.lblSSN.Text = "SSN:";
                // 
                // txtSSN
                // 
                this.txtSSN.Location = new System.Drawing.Point(120, 87);
                this.txtSSN.Name = "txtSSN";
                this.txtSSN.Size = new System.Drawing.Size(180, 23);
                this.txtSSN.TabIndex = 5;
                // 
                // groupBoxType
                // 
                this.groupBoxType.Controls.Add(this.rdoCommission);
                this.groupBoxType.Controls.Add(this.rdoHourly);
                this.groupBoxType.Controls.Add(this.rdoSalaried);
                this.groupBoxType.Location = new System.Drawing.Point(20, 125);
                this.groupBoxType.Name = "groupBoxType";
                this.groupBoxType.Size = new System.Drawing.Size(280, 90);
                this.groupBoxType.TabIndex = 6;
                this.groupBoxType.TabStop = false;
                this.groupBoxType.Text = "Employee Type";
                // 
                // rdoSalaried
                // 
                this.rdoSalaried.AutoSize = true;
                this.rdoSalaried.Location = new System.Drawing.Point(10, 25);
                this.rdoSalaried.Name = "rdoSalaried";
                this.rdoSalaried.Size = new System.Drawing.Size(69, 19);
                this.rdoSalaried.TabIndex = 0;
                this.rdoSalaried.TabStop = true;
                this.rdoSalaried.Text = "Salaried";
                this.rdoSalaried.UseVisualStyleBackColor = true;
                this.rdoSalaried.CheckedChanged += new System.EventHandler(this.rdoSalaried_CheckedChanged);
                // 
                // rdoHourly
                // 
                this.rdoHourly.AutoSize = true;
                this.rdoHourly.Location = new System.Drawing.Point(100, 25);
                this.rdoHourly.Name = "rdoHourly";
                this.rdoHourly.Size = new System.Drawing.Size(62, 19);
                this.rdoHourly.TabIndex = 1;
                this.rdoHourly.TabStop = true;
                this.rdoHourly.Text = "Hourly";
                this.rdoHourly.UseVisualStyleBackColor = true;
                this.rdoHourly.CheckedChanged += new System.EventHandler(this.rdoHourly_CheckedChanged);
                // 
                // rdoCommission
                // 
                this.rdoCommission.AutoSize = true;
                this.rdoCommission.Location = new System.Drawing.Point(180, 25);
                this.rdoCommission.Name = "rdoCommission";
                this.rdoCommission.Size = new System.Drawing.Size(92, 19);
                this.rdoCommission.TabIndex = 2;
                this.rdoCommission.TabStop = true;
                this.rdoCommission.Text = "Commission";
                this.rdoCommission.UseVisualStyleBackColor = true;
                this.rdoCommission.CheckedChanged += new System.EventHandler(this.rdoCommission_CheckedChanged);
                // 
                // lblField1
                // 
                this.lblField1.AutoSize = true;
                this.lblField1.Location = new System.Drawing.Point(20, 230);
                this.lblField1.Name = "lblField1";
                this.lblField1.Size = new System.Drawing.Size(70, 15);
                this.lblField1.TabIndex = 7;
                this.lblField1.Text = "Field 1 Label";
                // 
                // txtField1
                // 
                this.txtField1.Location = new System.Drawing.Point(120, 227);
                this.txtField1.Name = "txtField1";
                this.txtField1.Size = new System.Drawing.Size(180, 23);
                this.txtField1.TabIndex = 8;
                // 
                // lblField2
                // 
                this.lblField2.AutoSize = true;
                this.lblField2.Location = new System.Drawing.Point(20, 265);
                this.lblField2.Name = "lblField2";
                this.lblField2.Size = new System.Drawing.Size(70, 15);
                this.lblField2.TabIndex = 9;
                this.lblField2.Text = "Field 2 Label";
                this.lblField2.Visible = false;
                // 
                // txtField2
                // 
                this.txtField2.Location = new System.Drawing.Point(120, 262);
                this.txtField2.Name = "txtField2";
                this.txtField2.Size = new System.Drawing.Size(180, 23);
                this.txtField2.TabIndex = 10;
                this.txtField2.Visible = false;
                // 
                // btnAddEmployee
                // 
                this.btnAddEmployee.Location = new System.Drawing.Point(20, 305);
                this.btnAddEmployee.Name = "btnAddEmployee";
                this.btnAddEmployee.Size = new System.Drawing.Size(280, 30);
                this.btnAddEmployee.TabIndex = 11;
                this.btnAddEmployee.Text = "Add Employee";
                this.btnAddEmployee.UseVisualStyleBackColor = true;
                this.btnAddEmployee.Click += new System.EventHandler(this.btnAddEmployee_Click);
                // 
                // lstEmployees
                // 
                this.lstEmployees.FormattingEnabled = true;
                this.lstEmployees.HorizontalScrollbar = true;
                this.lstEmployees.ItemHeight = 15;
                this.lstEmployees.Location = new System.Drawing.Point(320, 20);
                this.lstEmployees.Name = "lstEmployees";
                this.lstEmployees.Size = new System.Drawing.Size(400, 319);
                this.lstEmployees.TabIndex = 12;
                // 
                // Form1
                // 
                this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
                this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
                this.ClientSize = new System.Drawing.Size(750, 360);
                this.Controls.Add(this.lstEmployees);
                this.Controls.Add(this.btnAddEmployee);
                this.Controls.Add(this.txtField2);
                this.Controls.Add(this.lblField2);
                this.Controls.Add(this.txtField1);
                this.Controls.Add(this.lblField1);
                this.Controls.Add(this.groupBoxType);
                this.Controls.Add(this.txtSSN);
                this.Controls.Add(this.lblSSN);
                this.Controls.Add(this.txtLastName);
                this.Controls.Add(this.lblLastName);
                this.Controls.Add(this.txtFirstName);
                this.Controls.Add(this.lblFirstName);
                this.Name = "Form1";
                this.Text = "Employee Payroll System";
                this.groupBoxType.ResumeLayout(false);
                this.groupBoxType.PerformLayout();
                this.ResumeLayout(false);
                this.PerformLayout();
            }

            // Add the missing event handler method for rdoSalaried_CheckedChanged.  
            private void rdoSalaried_CheckedChanged(object sender, EventArgs e)
            {
                if (rdoSalaried.Checked)
                {
                    lblField1.Text = "Annual Salary:";
                    lblField1.Visible = true;
                    txtField1.Visible = true;

                    lblField2.Visible = false;
                    txtField2.Visible = false;
                }
            }

            // Add the missing event handler method for rdoHourly_CheckedChanged.  
            private void rdoHourly_CheckedChanged(object sender, EventArgs e)
            {
                if (rdoHourly.Checked)
                {
                    lblField1.Text = "Hourly Rate:";
                    lblField1.Visible = true;
                    txtField1.Visible = true;

                    lblField2.Text = "Hours Worked:";
                    lblField2.Visible = true;
                    txtField2.Visible = true;
                }
            }

            // Add the missing event handler method for rdoCommission_CheckedChanged.  
            private void rdoCommission_CheckedChanged(object sender, EventArgs e)
            {
                if (rdoCommission.Checked)
                {
                    lblField1.Text = "Commission Rate:";
                    lblField1.Visible = true;
                    txtField1.Visible = true;

                    lblField2.Text = "Gross Sales:";
                    lblField2.Visible = true;
                    txtField2.Visible = true;
                }
            }
            private void btnAddEmployee_Click(object sender, EventArgs e)
            {
                // Validate input fields
                if (string.IsNullOrWhiteSpace(txtFirstName.Text) || string.IsNullOrWhiteSpace(txtLastName.Text) || string.IsNullOrWhiteSpace(txtSSN.Text))
                {
                    MessageBox.Show("Please fill in all required fields (First Name, Last Name, SSN).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Determine employee type and gather additional information
                string employeeType = "";
                string field1 = txtField1.Text;
                string field2 = txtField2.Text;

                if (rdoSalaried.Checked)
                {
                    employeeType = "Salaried";
                }
                else if (rdoHourly.Checked)
                {
                    employeeType = "Hourly";
                }
                else if (rdoCommission.Checked)
                {
                    employeeType = "Commission";
                }
                else
                {
                    MessageBox.Show("Please select an employee type.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Create employee summary
                string employeeSummary = $"{txtFirstName.Text} {txtLastName.Text} (SSN: {txtSSN.Text}) - {employeeType}";

                if (!string.IsNullOrWhiteSpace(field1))
                {
                    employeeSummary += $", {lblField1.Text} {field1}";
                }

                if (!string.IsNullOrWhiteSpace(field2) && lblField2.Visible)
                {
                    employeeSummary += $", {lblField2.Text} {field2}";
                }

                // Add employee to the list
                lstEmployees.Items.Add(employeeSummary);

                // Clear input fields
                txtFirstName.Clear();
                txtLastName.Clear();
                txtSSN.Clear();
                txtField1.Clear();
                txtField2.Clear();
                rdoSalaried.Checked = false;
                rdoHourly.Checked = false;
                rdoCommission.Checked = false;
            }

            #endregion

            private System.Windows.Forms.Label lblFirstName;
            private System.Windows.Forms.Label lblLastName;
            private System.Windows.Forms.Label lblSSN;
            private System.Windows.Forms.TextBox txtFirstName;
            private System.Windows.Forms.TextBox txtLastName;
            private System.Windows.Forms.TextBox txtSSN;
            private System.Windows.Forms.GroupBox groupBoxType;
            private System.Windows.Forms.RadioButton rdoCommission;
            private System.Windows.Forms.RadioButton rdoHourly;
            private System.Windows.Forms.RadioButton rdoSalaried;
            private System.Windows.Forms.Label lblField1;
            private System.Windows.Forms.Label lblField2;
            private System.Windows.Forms.TextBox txtField1;
            private System.Windows.Forms.TextBox txtField2;
            private System.Windows.Forms.Button btnAddEmployee;
            private System.Windows.Forms.ListBox lstEmployees;
        }
    }

}
