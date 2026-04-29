namespace SkillsInternational
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.skills_InternationalDataSet = new SkillsInternational.Skills_InternationalDataSet();
            this.studentRegistrationBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.studentRegistrationTableAdapter = new SkillsInternational.Skills_InternationalDataSetTableAdapters.StudentRegistrationTableAdapter();
            this.regNoDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.firstNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lastNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nICDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dateOfBirthDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.genderDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.addressDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.emailDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.mobileNoDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.homeNoDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.parentNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.parentNICDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.parentContactNoDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.logoutlinklbl = new System.Windows.Forms.LinkLabel();
            this.extlinklbl = new System.Windows.Forms.LinkLabel();
            this.backbtn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.skills_InternationalDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.studentRegistrationBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.regNoDataGridViewTextBoxColumn,
            this.firstNameDataGridViewTextBoxColumn,
            this.lastNameDataGridViewTextBoxColumn,
            this.nICDataGridViewTextBoxColumn,
            this.dateOfBirthDataGridViewTextBoxColumn,
            this.genderDataGridViewTextBoxColumn,
            this.addressDataGridViewTextBoxColumn,
            this.emailDataGridViewTextBoxColumn,
            this.mobileNoDataGridViewTextBoxColumn,
            this.homeNoDataGridViewTextBoxColumn,
            this.parentNameDataGridViewTextBoxColumn,
            this.parentNICDataGridViewTextBoxColumn,
            this.parentContactNoDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.studentRegistrationBindingSource;
            this.dataGridView1.Location = new System.Drawing.Point(44, 65);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(714, 287);
            this.dataGridView1.TabIndex = 0;
            // 
            // skills_InternationalDataSet
            // 
            this.skills_InternationalDataSet.DataSetName = "Skills_InternationalDataSet";
            this.skills_InternationalDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // studentRegistrationBindingSource
            // 
            this.studentRegistrationBindingSource.DataMember = "StudentRegistration";
            this.studentRegistrationBindingSource.DataSource = this.skills_InternationalDataSet;
            // 
            // studentRegistrationTableAdapter
            // 
            this.studentRegistrationTableAdapter.ClearBeforeFill = true;
            // 
            // regNoDataGridViewTextBoxColumn
            // 
            this.regNoDataGridViewTextBoxColumn.DataPropertyName = "RegNo";
            this.regNoDataGridViewTextBoxColumn.HeaderText = "RegNo";
            this.regNoDataGridViewTextBoxColumn.Name = "regNoDataGridViewTextBoxColumn";
            // 
            // firstNameDataGridViewTextBoxColumn
            // 
            this.firstNameDataGridViewTextBoxColumn.DataPropertyName = "FirstName";
            this.firstNameDataGridViewTextBoxColumn.HeaderText = "FirstName";
            this.firstNameDataGridViewTextBoxColumn.Name = "firstNameDataGridViewTextBoxColumn";
            // 
            // lastNameDataGridViewTextBoxColumn
            // 
            this.lastNameDataGridViewTextBoxColumn.DataPropertyName = "LastName";
            this.lastNameDataGridViewTextBoxColumn.HeaderText = "LastName";
            this.lastNameDataGridViewTextBoxColumn.Name = "lastNameDataGridViewTextBoxColumn";
            // 
            // nICDataGridViewTextBoxColumn
            // 
            this.nICDataGridViewTextBoxColumn.DataPropertyName = "NIC";
            this.nICDataGridViewTextBoxColumn.HeaderText = "NIC";
            this.nICDataGridViewTextBoxColumn.Name = "nICDataGridViewTextBoxColumn";
            // 
            // dateOfBirthDataGridViewTextBoxColumn
            // 
            this.dateOfBirthDataGridViewTextBoxColumn.DataPropertyName = "DateOfBirth";
            this.dateOfBirthDataGridViewTextBoxColumn.HeaderText = "DateOfBirth";
            this.dateOfBirthDataGridViewTextBoxColumn.Name = "dateOfBirthDataGridViewTextBoxColumn";
            // 
            // genderDataGridViewTextBoxColumn
            // 
            this.genderDataGridViewTextBoxColumn.DataPropertyName = "Gender";
            this.genderDataGridViewTextBoxColumn.HeaderText = "Gender";
            this.genderDataGridViewTextBoxColumn.Name = "genderDataGridViewTextBoxColumn";
            // 
            // addressDataGridViewTextBoxColumn
            // 
            this.addressDataGridViewTextBoxColumn.DataPropertyName = "Address";
            this.addressDataGridViewTextBoxColumn.HeaderText = "Address";
            this.addressDataGridViewTextBoxColumn.Name = "addressDataGridViewTextBoxColumn";
            // 
            // emailDataGridViewTextBoxColumn
            // 
            this.emailDataGridViewTextBoxColumn.DataPropertyName = "Email";
            this.emailDataGridViewTextBoxColumn.HeaderText = "Email";
            this.emailDataGridViewTextBoxColumn.Name = "emailDataGridViewTextBoxColumn";
            // 
            // mobileNoDataGridViewTextBoxColumn
            // 
            this.mobileNoDataGridViewTextBoxColumn.DataPropertyName = "MobileNo";
            this.mobileNoDataGridViewTextBoxColumn.HeaderText = "MobileNo";
            this.mobileNoDataGridViewTextBoxColumn.Name = "mobileNoDataGridViewTextBoxColumn";
            // 
            // homeNoDataGridViewTextBoxColumn
            // 
            this.homeNoDataGridViewTextBoxColumn.DataPropertyName = "HomeNo";
            this.homeNoDataGridViewTextBoxColumn.HeaderText = "HomeNo";
            this.homeNoDataGridViewTextBoxColumn.Name = "homeNoDataGridViewTextBoxColumn";
            // 
            // parentNameDataGridViewTextBoxColumn
            // 
            this.parentNameDataGridViewTextBoxColumn.DataPropertyName = "ParentName";
            this.parentNameDataGridViewTextBoxColumn.HeaderText = "ParentName";
            this.parentNameDataGridViewTextBoxColumn.Name = "parentNameDataGridViewTextBoxColumn";
            // 
            // parentNICDataGridViewTextBoxColumn
            // 
            this.parentNICDataGridViewTextBoxColumn.DataPropertyName = "ParentNIC";
            this.parentNICDataGridViewTextBoxColumn.HeaderText = "ParentNIC";
            this.parentNICDataGridViewTextBoxColumn.Name = "parentNICDataGridViewTextBoxColumn";
            // 
            // parentContactNoDataGridViewTextBoxColumn
            // 
            this.parentContactNoDataGridViewTextBoxColumn.DataPropertyName = "ParentContactNo";
            this.parentContactNoDataGridViewTextBoxColumn.HeaderText = "ParentContactNo";
            this.parentContactNoDataGridViewTextBoxColumn.Name = "parentContactNoDataGridViewTextBoxColumn";
            // 
            // logoutlinklbl
            // 
            this.logoutlinklbl.AutoSize = true;
            this.logoutlinklbl.BackColor = System.Drawing.Color.DeepPink;
            this.logoutlinklbl.Cursor = System.Windows.Forms.Cursors.Hand;
            this.logoutlinklbl.Location = new System.Drawing.Point(12, 9);
            this.logoutlinklbl.Name = "logoutlinklbl";
            this.logoutlinklbl.Size = new System.Drawing.Size(40, 13);
            this.logoutlinklbl.TabIndex = 3;
            this.logoutlinklbl.TabStop = true;
            this.logoutlinklbl.Text = "Logout";
            this.logoutlinklbl.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.logoutlinklbl_LinkClicked);
            // 
            // extlinklbl
            // 
            this.extlinklbl.AutoSize = true;
            this.extlinklbl.BackColor = System.Drawing.Color.DeepPink;
            this.extlinklbl.Cursor = System.Windows.Forms.Cursors.Hand;
            this.extlinklbl.Location = new System.Drawing.Point(764, 9);
            this.extlinklbl.Name = "extlinklbl";
            this.extlinklbl.Size = new System.Drawing.Size(24, 13);
            this.extlinklbl.TabIndex = 4;
            this.extlinklbl.TabStop = true;
            this.extlinklbl.Text = "Exit";
            this.extlinklbl.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.extlinklbl_LinkClicked);
            // 
            // backbtn
            // 
            this.backbtn.BackColor = System.Drawing.Color.Blue;
            this.backbtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.backbtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.backbtn.ForeColor = System.Drawing.Color.DarkOrange;
            this.backbtn.Location = new System.Drawing.Point(3, 404);
            this.backbtn.Name = "backbtn";
            this.backbtn.Size = new System.Drawing.Size(133, 43);
            this.backbtn.TabIndex = 6;
            this.backbtn.Text = "BACK";
            this.backbtn.UseVisualStyleBackColor = false;
            this.backbtn.Click += new System.EventHandler(this.backbtn_Click);
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.backbtn);
            this.Controls.Add(this.extlinklbl);
            this.Controls.Add(this.logoutlinklbl);
            this.Controls.Add(this.dataGridView1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "List View";
            this.Load += new System.EventHandler(this.Form2_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.skills_InternationalDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.studentRegistrationBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private Skills_InternationalDataSet skills_InternationalDataSet;
        private System.Windows.Forms.BindingSource studentRegistrationBindingSource;
        private Skills_InternationalDataSetTableAdapters.StudentRegistrationTableAdapter studentRegistrationTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn regNoDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn firstNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn lastNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn nICDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dateOfBirthDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn genderDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn addressDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn emailDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn mobileNoDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn homeNoDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn parentNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn parentNICDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn parentContactNoDataGridViewTextBoxColumn;
        private System.Windows.Forms.LinkLabel logoutlinklbl;
        private System.Windows.Forms.LinkLabel extlinklbl;
        private System.Windows.Forms.Button backbtn;
    }
}