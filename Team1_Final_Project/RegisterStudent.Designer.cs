namespace Team1_Final_Project
{
    partial class RegisterStudent
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            cancelBtn = new Button();
            saveStudentBtn = new Button();
            label2 = new Label();
            label1 = new Label();
            panel1 = new Panel();
            panel2 = new Panel();
            textBoxPostalCode = new TextBox();
            comboBoxStatus = new ComboBox();
            comboBoxYearLevel = new ComboBox();
            label25 = new Label();
            label26 = new Label();
            comboBoxProgram = new ComboBox();
            comboBoxColleges = new ComboBox();
            label23 = new Label();
            label20 = new Label();
            label21 = new Label();
            label16 = new Label();
            textBoxProvince = new TextBox();
            label17 = new Label();
            textBoxCity = new TextBox();
            label18 = new Label();
            textBoxBarangay = new TextBox();
            label19 = new Label();
            textBoxAddressLine = new TextBox();
            label14 = new Label();
            label15 = new Label();
            textBoxContactNumber = new TextBox();
            comboBoxBirthYear = new ComboBox();
            label12 = new Label();
            label13 = new Label();
            comboBoxBirthMonth = new ComboBox();
            comboBoxBirthDay = new ComboBox();
            label10 = new Label();
            label11 = new Label();
            comboBoxSex = new ComboBox();
            label8 = new Label();
            textBoxMiddleName = new TextBox();
            label9 = new Label();
            textBoxLastName = new TextBox();
            label6 = new Label();
            textBoxFirstName = new TextBox();
            label7 = new Label();
            textBoxUniEmail = new TextBox();
            label5 = new Label();
            textBoxStudentId = new TextBox();
            label4 = new Label();
            label3 = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // cancelBtn
            // 
            cancelBtn.BackColor = Color.White;
            cancelBtn.FlatStyle = FlatStyle.Flat;
            cancelBtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cancelBtn.ForeColor = Color.FromArgb(93, 36, 46);
            cancelBtn.Location = new Point(495, 508);
            cancelBtn.Name = "cancelBtn";
            cancelBtn.Size = new Size(94, 29);
            cancelBtn.TabIndex = 1;
            cancelBtn.Text = "Cancel";
            cancelBtn.UseVisualStyleBackColor = false;
            cancelBtn.Click += cancelBtn_Click;
            // 
            // saveStudentBtn
            // 
            saveStudentBtn.BackColor = Color.FromArgb(93, 36, 46);
            saveStudentBtn.FlatStyle = FlatStyle.Popup;
            saveStudentBtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            saveStudentBtn.ForeColor = Color.White;
            saveStudentBtn.Location = new Point(349, 508);
            saveStudentBtn.Name = "saveStudentBtn";
            saveStudentBtn.Size = new Size(140, 29);
            saveStudentBtn.TabIndex = 0;
            saveStudentBtn.Text = "Save Student";
            saveStudentBtn.UseVisualStyleBackColor = false;
            saveStudentBtn.Click += saveStudentBtn_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(64, 64, 64);
            label2.Location = new Point(15, 52);
            label2.Name = "label2";
            label2.Size = new Size(488, 23);
            label2.TabIndex = 1;
            label2.Text = "Student ID and email are generated automatically upon saving";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(93, 36, 46);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(301, 38);
            label1.TabIndex = 0;
            label1.Text = "Register New Student";
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel1.AutoScroll = true;
            panel1.BackColor = Color.White;
            panel1.Controls.Add(panel2);
            panel1.Location = new Point(14, 86);
            panel1.Name = "panel1";
            panel1.Size = new Size(950, 400);
            panel1.TabIndex = 2;
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.Window;
            panel2.Controls.Add(textBoxPostalCode);
            panel2.Controls.Add(comboBoxStatus);
            panel2.Controls.Add(comboBoxYearLevel);
            panel2.Controls.Add(label25);
            panel2.Controls.Add(label26);
            panel2.Controls.Add(comboBoxProgram);
            panel2.Controls.Add(comboBoxColleges);
            panel2.Controls.Add(label23);
            panel2.Controls.Add(label20);
            panel2.Controls.Add(label21);
            panel2.Controls.Add(label16);
            panel2.Controls.Add(textBoxProvince);
            panel2.Controls.Add(label17);
            panel2.Controls.Add(textBoxCity);
            panel2.Controls.Add(label18);
            panel2.Controls.Add(textBoxBarangay);
            panel2.Controls.Add(label19);
            panel2.Controls.Add(textBoxAddressLine);
            panel2.Controls.Add(label14);
            panel2.Controls.Add(label15);
            panel2.Controls.Add(textBoxContactNumber);
            panel2.Controls.Add(comboBoxBirthYear);
            panel2.Controls.Add(label12);
            panel2.Controls.Add(label13);
            panel2.Controls.Add(comboBoxBirthMonth);
            panel2.Controls.Add(comboBoxBirthDay);
            panel2.Controls.Add(label10);
            panel2.Controls.Add(label11);
            panel2.Controls.Add(comboBoxSex);
            panel2.Controls.Add(label8);
            panel2.Controls.Add(textBoxMiddleName);
            panel2.Controls.Add(label9);
            panel2.Controls.Add(textBoxLastName);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(textBoxFirstName);
            panel2.Controls.Add(label7);
            panel2.Controls.Add(textBoxUniEmail);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(textBoxStudentId);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(label3);
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(926, 696);
            panel2.TabIndex = 0;
            panel2.TabStop = true;
            // 
            // textBoxPostalCode
            // 
            textBoxPostalCode.BackColor = SystemColors.Window;
            textBoxPostalCode.Font = new Font("Segoe UI", 7.8F);
            textBoxPostalCode.ForeColor = SystemColors.ControlDarkDark;
            textBoxPostalCode.Location = new Point(469, 495);
            textBoxPostalCode.MaxLength = 4;
            textBoxPostalCode.Name = "textBoxPostalCode";
            textBoxPostalCode.Size = new Size(450, 25);
            textBoxPostalCode.TabIndex = 51;
            textBoxPostalCode.KeyPress += NumbersOnly_KeyPress;
            // 
            // comboBoxStatus
            // 
            comboBoxStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxStatus.FormattingEnabled = true;
            comboBoxStatus.Items.AddRange(new object[] { "Active", "Inactive", "Graduated", "Transferred" });
            comboBoxStatus.Location = new Point(469, 641);
            comboBoxStatus.Name = "comboBoxStatus";
            comboBoxStatus.Size = new Size(450, 28);
            comboBoxStatus.TabIndex = 50;
            // 
            // comboBoxYearLevel
            // 
            comboBoxYearLevel.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxYearLevel.FormattingEnabled = true;
            comboBoxYearLevel.Items.AddRange(new object[] { "1", "2", "3", "4", "5" });
            comboBoxYearLevel.Location = new Point(6, 641);
            comboBoxYearLevel.Name = "comboBoxYearLevel";
            comboBoxYearLevel.Size = new Size(451, 28);
            comboBoxYearLevel.TabIndex = 48;
            // 
            // label25
            // 
            label25.AutoSize = true;
            label25.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            label25.ForeColor = SystemColors.ControlDarkDark;
            label25.Location = new Point(470, 620);
            label25.Name = "label25";
            label25.Size = new Size(59, 19);
            label25.TabIndex = 46;
            label25.Text = "STATUS";
            // 
            // label26
            // 
            label26.AutoSize = true;
            label26.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            label26.ForeColor = SystemColors.ControlDarkDark;
            label26.Location = new Point(6, 619);
            label26.Name = "label26";
            label26.Size = new Size(85, 19);
            label26.TabIndex = 45;
            label26.Text = "YEAR LEVEL";
            // 
            // comboBoxProgram
            // 
            comboBoxProgram.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxProgram.FormattingEnabled = true;
            comboBoxProgram.IntegralHeight = false;
            comboBoxProgram.Location = new Point(469, 575);
            comboBoxProgram.Name = "comboBoxProgram";
            comboBoxProgram.Size = new Size(450, 28);
            comboBoxProgram.TabIndex = 43;
            // 
            // comboBoxColleges
            // 
            comboBoxColleges.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxColleges.FormattingEnabled = true;
            comboBoxColleges.IntegralHeight = false;
            comboBoxColleges.Location = new Point(6, 575);
            comboBoxColleges.Name = "comboBoxColleges";
            comboBoxColleges.Size = new Size(451, 28);
            comboBoxColleges.TabIndex = 42;
            comboBoxColleges.SelectedIndexChanged += comboBoxColleges_SelectedIndexChanged;
            // 
            // label23
            // 
            label23.AutoSize = true;
            label23.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            label23.ForeColor = SystemColors.ControlDarkDark;
            label23.Location = new Point(470, 557);
            label23.Name = "label23";
            label23.Size = new Size(80, 19);
            label23.TabIndex = 40;
            label23.Text = "PROGRAM";
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            label20.ForeColor = SystemColors.ControlDarkDark;
            label20.Location = new Point(6, 556);
            label20.Name = "label20";
            label20.Size = new Size(67, 19);
            label20.TabIndex = 36;
            label20.Text = "COLLEGE";
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label21.ForeColor = Color.FromArgb(93, 36, 46);
            label21.Location = new Point(6, 528);
            label21.Name = "label21";
            label21.Size = new Size(145, 17);
            label21.TabIndex = 35;
            label21.Text = "Academic Information";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            label16.ForeColor = SystemColors.ControlDarkDark;
            label16.Location = new Point(469, 473);
            label16.Name = "label16";
            label16.Size = new Size(102, 19);
            label16.TabIndex = 33;
            label16.Text = "POSTAL CODE";
            // 
            // textBoxProvince
            // 
            textBoxProvince.BackColor = SystemColors.Window;
            textBoxProvince.Font = new Font("Segoe UI", 7.8F);
            textBoxProvince.ForeColor = SystemColors.ControlDarkDark;
            textBoxProvince.Location = new Point(6, 495);
            textBoxProvince.MaxLength = 50;
            textBoxProvince.Name = "textBoxProvince";
            textBoxProvince.Size = new Size(450, 25);
            textBoxProvince.TabIndex = 32;
            textBoxProvince.KeyPress += LettersOnly_KeyPress;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            label17.ForeColor = SystemColors.ControlDarkDark;
            label17.Location = new Point(6, 473);
            label17.Name = "label17";
            label17.Size = new Size(78, 19);
            label17.TabIndex = 31;
            label17.Text = "PROVINCE";
            // 
            // textBoxCity
            // 
            textBoxCity.BackColor = SystemColors.Window;
            textBoxCity.Font = new Font("Segoe UI", 7.8F);
            textBoxCity.ForeColor = SystemColors.ControlDarkDark;
            textBoxCity.Location = new Point(469, 436);
            textBoxCity.MaxLength = 50;
            textBoxCity.Name = "textBoxCity";
            textBoxCity.Size = new Size(450, 25);
            textBoxCity.TabIndex = 30;
            textBoxCity.KeyPress += LettersOnly_KeyPress;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            label18.ForeColor = SystemColors.ControlDarkDark;
            label18.Location = new Point(469, 414);
            label18.Name = "label18";
            label18.Size = new Size(39, 19);
            label18.TabIndex = 29;
            label18.Text = "CITY";
            // 
            // textBoxBarangay
            // 
            textBoxBarangay.BackColor = SystemColors.Window;
            textBoxBarangay.Font = new Font("Segoe UI", 7.8F);
            textBoxBarangay.ForeColor = SystemColors.ControlDarkDark;
            textBoxBarangay.Location = new Point(6, 436);
            textBoxBarangay.MaxLength = 50;
            textBoxBarangay.Name = "textBoxBarangay";
            textBoxBarangay.Size = new Size(450, 25);
            textBoxBarangay.TabIndex = 28;
            textBoxBarangay.KeyPress += LettersOnly_KeyPress;
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            label19.ForeColor = SystemColors.ControlDarkDark;
            label19.Location = new Point(6, 414);
            label19.Name = "label19";
            label19.Size = new Size(86, 19);
            label19.TabIndex = 27;
            label19.Text = "BARANGAY";
            // 
            // textBoxAddressLine
            // 
            textBoxAddressLine.BackColor = SystemColors.Window;
            textBoxAddressLine.Font = new Font("Segoe UI", 7.8F);
            textBoxAddressLine.ForeColor = SystemColors.ControlDarkDark;
            textBoxAddressLine.Location = new Point(6, 377);
            textBoxAddressLine.MaxLength = 150;
            textBoxAddressLine.Name = "textBoxAddressLine";
            textBoxAddressLine.Size = new Size(913, 25);
            textBoxAddressLine.TabIndex = 26;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            label14.ForeColor = SystemColors.ControlDarkDark;
            label14.Location = new Point(6, 355);
            label14.Name = "label14";
            label14.Size = new Size(104, 19);
            label14.TabIndex = 25;
            label14.Text = "ADDRESS LINE";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label15.ForeColor = Color.FromArgb(93, 36, 46);
            label15.Location = new Point(6, 326);
            label15.Name = "label15";
            label15.Size = new Size(57, 17);
            label15.TabIndex = 24;
            label15.Text = "Address";
            // 
            // textBoxContactNumber
            // 
            textBoxContactNumber.BackColor = SystemColors.Window;
            textBoxContactNumber.Font = new Font("Segoe UI", 7.8F);
            textBoxContactNumber.ForeColor = SystemColors.ControlDarkDark;
            textBoxContactNumber.Location = new Point(469, 295);
            textBoxContactNumber.MaxLength = 11;
            textBoxContactNumber.Name = "textBoxContactNumber";
            textBoxContactNumber.Size = new Size(450, 25);
            textBoxContactNumber.TabIndex = 23;
            textBoxContactNumber.KeyPress += NumbersOnly_KeyPress;
            // 
            // comboBoxBirthYear
            // 
            comboBoxBirthYear.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxBirthYear.Font = new Font("Segoe UI", 7.8F);
            comboBoxBirthYear.ForeColor = SystemColors.ControlDarkDark;
            comboBoxBirthYear.FormattingEnabled = true;
            comboBoxBirthYear.IntegralHeight = false;
            comboBoxBirthYear.Location = new Point(6, 293);
            comboBoxBirthYear.Name = "comboBoxBirthYear";
            comboBoxBirthYear.Size = new Size(450, 25);
            comboBoxBirthYear.TabIndex = 22;
            comboBoxBirthYear.SelectedIndexChanged += comboBoxBirthYear_SelectedIndexChanged;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            label12.ForeColor = SystemColors.ControlDarkDark;
            label12.Location = new Point(469, 273);
            label12.Name = "label12";
            label12.Size = new Size(137, 19);
            label12.TabIndex = 20;
            label12.Text = "CONTACT NUMBER";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            label13.ForeColor = SystemColors.ControlDarkDark;
            label13.Location = new Point(6, 273);
            label13.Name = "label13";
            label13.Size = new Size(89, 19);
            label13.TabIndex = 19;
            label13.Text = "BIRTH YEAR";
            // 
            // comboBoxBirthMonth
            // 
            comboBoxBirthMonth.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxBirthMonth.Font = new Font("Segoe UI", 7.8F);
            comboBoxBirthMonth.ForeColor = SystemColors.ControlDarkDark;
            comboBoxBirthMonth.FormattingEnabled = true;
            comboBoxBirthMonth.IntegralHeight = false;
            comboBoxBirthMonth.Location = new Point(6, 233);
            comboBoxBirthMonth.Name = "comboBoxBirthMonth";
            comboBoxBirthMonth.Size = new Size(450, 25);
            comboBoxBirthMonth.TabIndex = 18;
            comboBoxBirthMonth.SelectedIndexChanged += comboBoxBirthMonth_SelectedIndexChanged;
            // 
            // comboBoxBirthDay
            // 
            comboBoxBirthDay.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxBirthDay.Font = new Font("Segoe UI", 7.8F);
            comboBoxBirthDay.ForeColor = SystemColors.ControlDarkDark;
            comboBoxBirthDay.FormattingEnabled = true;
            comboBoxBirthDay.IntegralHeight = false;
            comboBoxBirthDay.Location = new Point(469, 233);
            comboBoxBirthDay.Name = "comboBoxBirthDay";
            comboBoxBirthDay.Size = new Size(450, 25);
            comboBoxBirthDay.TabIndex = 17;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            label10.ForeColor = SystemColors.ControlDarkDark;
            label10.Location = new Point(469, 213);
            label10.Name = "label10";
            label10.Size = new Size(82, 19);
            label10.TabIndex = 16;
            label10.Text = "BIRTH DAY";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            label11.ForeColor = SystemColors.ControlDarkDark;
            label11.Location = new Point(6, 213);
            label11.Name = "label11";
            label11.Size = new Size(108, 19);
            label11.TabIndex = 14;
            label11.Text = "BIRTH MONTH";
            // 
            // comboBoxSex
            // 
            comboBoxSex.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxSex.FormattingEnabled = true;
            comboBoxSex.Items.AddRange(new object[] { "Male", "Female", "Prefer not to say" });
            comboBoxSex.Location = new Point(469, 173);
            comboBoxSex.Name = "comboBoxSex";
            comboBoxSex.Size = new Size(450, 28);
            comboBoxSex.TabIndex = 13;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            label8.ForeColor = SystemColors.ControlDarkDark;
            label8.Location = new Point(469, 153);
            label8.Name = "label8";
            label8.Size = new Size(33, 19);
            label8.TabIndex = 12;
            label8.Text = "SEX";
            // 
            // textBoxMiddleName
            // 
            textBoxMiddleName.BackColor = SystemColors.Window;
            textBoxMiddleName.Font = new Font("Segoe UI", 7.8F);
            textBoxMiddleName.ForeColor = SystemColors.ControlDarkDark;
            textBoxMiddleName.Location = new Point(6, 175);
            textBoxMiddleName.MaxLength = 50;
            textBoxMiddleName.Name = "textBoxMiddleName";
            textBoxMiddleName.Size = new Size(450, 25);
            textBoxMiddleName.TabIndex = 11;
            textBoxMiddleName.KeyPress += LettersOnly_KeyPress;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            label9.ForeColor = SystemColors.ControlDarkDark;
            label9.Location = new Point(6, 153);
            label9.Name = "label9";
            label9.Size = new Size(105, 19);
            label9.TabIndex = 10;
            label9.Text = "MIDDLE NAME";
            // 
            // textBoxLastName
            // 
            textBoxLastName.BackColor = SystemColors.Window;
            textBoxLastName.Font = new Font("Segoe UI", 7.8F);
            textBoxLastName.ForeColor = SystemColors.ControlDarkDark;
            textBoxLastName.Location = new Point(469, 116);
            textBoxLastName.MaxLength = 50;
            textBoxLastName.Name = "textBoxLastName";
            textBoxLastName.Size = new Size(450, 25);
            textBoxLastName.TabIndex = 9;
            textBoxLastName.KeyPress += LettersOnly_KeyPress;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            label6.ForeColor = SystemColors.ControlDarkDark;
            label6.Location = new Point(469, 94);
            label6.Name = "label6";
            label6.Size = new Size(87, 19);
            label6.TabIndex = 8;
            label6.Text = "LAST NAME";
            // 
            // textBoxFirstName
            // 
            textBoxFirstName.BackColor = SystemColors.Window;
            textBoxFirstName.Font = new Font("Segoe UI", 7.8F);
            textBoxFirstName.ForeColor = SystemColors.ControlDarkDark;
            textBoxFirstName.Location = new Point(6, 116);
            textBoxFirstName.MaxLength = 100;
            textBoxFirstName.Name = "textBoxFirstName";
            textBoxFirstName.Size = new Size(450, 25);
            textBoxFirstName.TabIndex = 7;
            textBoxFirstName.KeyPress += LettersOnly_KeyPress;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            label7.ForeColor = SystemColors.ControlDarkDark;
            label7.Location = new Point(6, 94);
            label7.Name = "label7";
            label7.Size = new Size(90, 19);
            label7.TabIndex = 6;
            label7.Text = "FIRST NAME";
            // 
            // textBoxUniEmail
            // 
            textBoxUniEmail.BackColor = SystemColors.Menu;
            textBoxUniEmail.Font = new Font("Segoe UI", 7.8F);
            textBoxUniEmail.ForeColor = SystemColors.ControlDarkDark;
            textBoxUniEmail.Location = new Point(469, 57);
            textBoxUniEmail.Name = "textBoxUniEmail";
            textBoxUniEmail.ReadOnly = true;
            textBoxUniEmail.Size = new Size(450, 25);
            textBoxUniEmail.TabIndex = 5;
            textBoxUniEmail.Text = " Auto-generated";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            label5.ForeColor = SystemColors.ControlDarkDark;
            label5.Location = new Point(469, 35);
            label5.Name = "label5";
            label5.Size = new Size(133, 19);
            label5.TabIndex = 4;
            label5.Text = "UNIVERSITY EMAIL";
            // 
            // textBoxStudentId
            // 
            textBoxStudentId.BackColor = SystemColors.Menu;
            textBoxStudentId.Font = new Font("Segoe UI", 7.8F);
            textBoxStudentId.ForeColor = SystemColors.ControlDarkDark;
            textBoxStudentId.Location = new Point(6, 57);
            textBoxStudentId.Name = "textBoxStudentId";
            textBoxStudentId.ReadOnly = true;
            textBoxStudentId.Size = new Size(450, 25);
            textBoxStudentId.TabIndex = 2;
            textBoxStudentId.Text = " Auto-generated";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            label4.ForeColor = SystemColors.ControlDarkDark;
            label4.Location = new Point(6, 35);
            label4.Name = "label4";
            label4.Size = new Size(89, 19);
            label4.TabIndex = 1;
            label4.Text = "STUDENT ID";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(93, 36, 46);
            label3.Location = new Point(6, 6);
            label3.Name = "label3";
            label3.Size = new Size(139, 17);
            label3.TabIndex = 0;
            label3.Text = "Personal Information";
            // 
            // RegisterStudent
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.FromArgb(247, 233, 235);
            ClientSize = new Size(982, 553);
            Controls.Add(panel1);
            Controls.Add(cancelBtn);
            Controls.Add(label1);
            Controls.Add(saveStudentBtn);
            Controls.Add(label2);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "RegisterStudent";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Register Student";
            FormClosing += RegisterStudent_FormClosing;
            Load += RegisterStudent_Load;
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label2;
        private Label label1;
        private Button cancelBtn;
        private Button saveStudentBtn;
        private Panel panel1;
        private Panel panel2;
        private TextBox textBoxPostalCode;
        private ComboBox comboBoxStatus;
        private ComboBox comboBoxYearLevel;
        private Label label25;
        private Label label26;
        private ComboBox comboBoxProgram;
        private ComboBox comboBoxColleges;
        private Label label23;
        private Label label20;
        private Label label21;
        private Label label16;
        private TextBox textBoxProvince;
        private Label label17;
        private TextBox textBoxCity;
        private Label label18;
        private TextBox textBoxBarangay;
        private Label label19;
        private TextBox textBoxAddressLine;
        private Label label14;
        private Label label15;
        private TextBox textBoxContactNumber;
        private ComboBox comboBoxBirthYear;
        private Label label12;
        private Label label13;
        private ComboBox comboBoxBirthMonth;
        private ComboBox comboBoxBirthDay;
        private Label label10;
        private Label label11;
        private ComboBox comboBoxSex;
        private Label label8;
        private TextBox textBoxMiddleName;
        private Label label9;
        private TextBox textBoxLastName;
        private Label label6;
        private TextBox textBoxFirstName;
        private Label label7;
        private TextBox textBoxUniEmail;
        private Label label5;
        private TextBox textBoxStudentId;
        private Label label4;
        private Label label3;
    }
}
