namespace CaseStudyA
{
    partial class Form1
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
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.contextMenuStrip2 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.DpdProject = new System.Windows.Forms.DomainUpDown();
            this.DpdContractStatus = new System.Windows.Forms.DomainUpDown();
            this.inputDevName = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lblDevName = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblSelectProject = new System.Windows.Forms.Label();
            this.lblContractStat = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lblBugCount = new System.Windows.Forms.Label();
            this.lblFeaturesDone = new System.Windows.Forms.Label();
            this.inputFeaturesDone = new System.Windows.Forms.TextBox();
            this.inputBugCount = new System.Windows.Forms.TextBox();
            this.btnInsert = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.dgvTeamList = new System.Windows.Forms.DataGridView();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btnView = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTeamList)).BeginInit();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lblContractStat);
            this.groupBox1.Controls.Add(this.lblSelectProject);
            this.groupBox1.Controls.Add(this.lblDevName);
            this.groupBox1.Controls.Add(this.inputDevName);
            this.groupBox1.Controls.Add(this.DpdContractStatus);
            this.groupBox1.Controls.Add(this.DpdProject);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(37, 150);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(722, 156);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "DEVELOPER DATA";
            this.groupBox1.Enter += new System.EventHandler(this.GroupBox1_Enter);
            // 
            // contextMenuStrip2
            // 
            this.contextMenuStrip2.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip2.Name = "contextMenuStrip2";
            this.contextMenuStrip2.Size = new System.Drawing.Size(61, 4);
            // 
            // DpdProject
            // 
            this.DpdProject.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DpdProject.Location = new System.Drawing.Point(195, 73);
            this.DpdProject.Name = "DpdProject";
            this.DpdProject.Size = new System.Drawing.Size(365, 22);
            this.DpdProject.TabIndex = 6;
            this.DpdProject.Text = "Select Project";
            this.DpdProject.SelectedItemChanged += new System.EventHandler(this.DrpdwnProject_SelectedItemChanged);
            this.DpdProject.Text = "Project Web Company Profile";
            this.DpdProject.Text = "IoT Agriculture";
            this.DpdProject.Text = "Parking System";
            // 
            // DpdContractStatus
            // 
            this.DpdContractStatus.AccessibleRole = System.Windows.Forms.AccessibleRole.ListItem;
            this.DpdContractStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DpdContractStatus.Location = new System.Drawing.Point(195, 116);
            this.DpdContractStatus.Name = "DpdContractStatus";
            this.DpdContractStatus.Size = new System.Drawing.Size(365, 22);
            this.DpdContractStatus.TabIndex = 7;
            this.DpdContractStatus.Text = "Select Project";
            this.DpdContractStatus.SelectedItemChanged += new System.EventHandler(this.DpdContractStatus_SelectedItemChanged);
            // 
            // inputDevName
            // 
            this.inputDevName.Location = new System.Drawing.Point(195, 34);
            this.inputDevName.Name = "inputDevName";
            this.inputDevName.Size = new System.Drawing.Size(365, 22);
            this.inputDevName.TabIndex = 8;
            this.inputDevName.TextChanged += new System.EventHandler(this.InputDevName_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(143, 40);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(517, 42);
            this.label1.TabIndex = 5;
            this.label1.Text = "PERFORMANCE TRACKER";
            this.label1.Click += new System.EventHandler(this.Label1_Click);
            // 
            // lblDevName
            // 
            this.lblDevName.AutoSize = true;
            this.lblDevName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDevName.Location = new System.Drawing.Point(22, 34);
            this.lblDevName.Name = "lblDevName";
            this.lblDevName.Size = new System.Drawing.Size(149, 20);
            this.lblDevName.TabIndex = 7;
            this.lblDevName.Text = "Developer Name : ";
            this.lblDevName.Click += new System.EventHandler(this.Label3_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(170, 82);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(427, 29);
            this.label2.TabIndex = 6;
            this.label2.Text = "Developer Team Performance Tracker";
            // 
            // lblSelectProject
            // 
            this.lblSelectProject.AutoSize = true;
            this.lblSelectProject.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSelectProject.Location = new System.Drawing.Point(22, 74);
            this.lblSelectProject.Name = "lblSelectProject";
            this.lblSelectProject.Size = new System.Drawing.Size(129, 20);
            this.lblSelectProject.TabIndex = 9;
            this.lblSelectProject.Text = "Select Project : ";
            // 
            // lblContractStat
            // 
            this.lblContractStat.AutoSize = true;
            this.lblContractStat.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblContractStat.Location = new System.Drawing.Point(22, 115);
            this.lblContractStat.Name = "lblContractStat";
            this.lblContractStat.Size = new System.Drawing.Size(141, 20);
            this.lblContractStat.TabIndex = 10;
            this.lblContractStat.Text = "Contract Status : ";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(371, 449);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(0, 20);
            this.label6.TabIndex = 11;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.inputBugCount);
            this.groupBox2.Controls.Add(this.lblBugCount);
            this.groupBox2.Controls.Add(this.lblFeaturesDone);
            this.groupBox2.Controls.Add(this.inputFeaturesDone);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(33, 330);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(722, 112);
            this.groupBox2.TabIndex = 12;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "PERFORMANCE DATA";
            // 
            // lblBugCount
            // 
            this.lblBugCount.AutoSize = true;
            this.lblBugCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBugCount.Location = new System.Drawing.Point(22, 74);
            this.lblBugCount.Name = "lblBugCount";
            this.lblBugCount.Size = new System.Drawing.Size(93, 20);
            this.lblBugCount.TabIndex = 9;
            this.lblBugCount.Text = "Bug Count:";
            // 
            // lblFeaturesDone
            // 
            this.lblFeaturesDone.AutoSize = true;
            this.lblFeaturesDone.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFeaturesDone.Location = new System.Drawing.Point(22, 34);
            this.lblFeaturesDone.Name = "lblFeaturesDone";
            this.lblFeaturesDone.Size = new System.Drawing.Size(135, 20);
            this.lblFeaturesDone.TabIndex = 7;
            this.lblFeaturesDone.Text = "Features Done : ";
            this.lblFeaturesDone.Click += new System.EventHandler(this.Label9_Click);
            // 
            // inputFeaturesDone
            // 
            this.inputFeaturesDone.Location = new System.Drawing.Point(195, 34);
            this.inputFeaturesDone.Name = "inputFeaturesDone";
            this.inputFeaturesDone.Size = new System.Drawing.Size(365, 22);
            this.inputFeaturesDone.TabIndex = 8;
            // 
            // inputBugCount
            // 
            this.inputBugCount.Location = new System.Drawing.Point(195, 74);
            this.inputBugCount.Name = "inputBugCount";
            this.inputBugCount.Size = new System.Drawing.Size(365, 22);
            this.inputBugCount.TabIndex = 10;
            // 
            // btnInsert
            // 
            this.btnInsert.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInsert.Location = new System.Drawing.Point(41, 459);
            this.btnInsert.Name = "btnInsert";
            this.btnInsert.Size = new System.Drawing.Size(158, 39);
            this.btnInsert.TabIndex = 13;
            this.btnInsert.Text = "INSERT";
            this.btnInsert.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            this.btnDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.Location = new System.Drawing.Point(424, 459);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(158, 39);
            this.btnDelete.TabIndex = 14;
            this.btnDelete.Text = "DELETE";
            this.btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            this.btnUpdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.Location = new System.Drawing.Point(232, 459);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(158, 39);
            this.btnUpdate.TabIndex = 15;
            this.btnUpdate.Text = "UPDATE";
            this.btnUpdate.UseVisualStyleBackColor = true;
            // 
            // dgvTeamList
            // 
            this.dgvTeamList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTeamList.Location = new System.Drawing.Point(8, 21);
            this.dgvTeamList.Name = "dgvTeamList";
            this.dgvTeamList.RowHeadersWidth = 51;
            this.dgvTeamList.RowTemplate.Height = 24;
            this.dgvTeamList.Size = new System.Drawing.Size(717, 119);
            this.dgvTeamList.TabIndex = 16;
            this.dgvTeamList.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvTeamList_CellContentClick);
            
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.dgvTeamList);
            this.groupBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox3.Location = new System.Drawing.Point(33, 515);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(734, 157);
            this.groupBox3.TabIndex = 17;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "TEAM PERFORMANCE LIST";
            // 
            // btnView
            // 
            this.btnView.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnView.Location = new System.Drawing.Point(609, 459);
            this.btnView.Name = "btnView";
            this.btnView.Size = new System.Drawing.Size(158, 39);
            this.btnView.TabIndex = 18;
            this.btnView.Text = "VIEW";
            this.btnView.UseVisualStyleBackColor = true;
            this.btnView.Click += new System.EventHandler(this.Button4_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(788, 684);
            this.Controls.Add(this.btnView);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnInsert);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.groupBox1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTeamList)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DomainUpDown DpdProject;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip2;
        private System.Windows.Forms.DomainUpDown DpdContractStatus;
        private System.Windows.Forms.TextBox inputDevName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblDevName;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblContractStat;
        private System.Windows.Forms.Label lblSelectProject;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label lblBugCount;
        private System.Windows.Forms.Label lblFeaturesDone;
        private System.Windows.Forms.TextBox inputFeaturesDone;
        private System.Windows.Forms.TextBox inputBugCount;
        private System.Windows.Forms.Button btnInsert;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.DataGridView dgvTeamList;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btnView;
        private object connection;
    }
}

