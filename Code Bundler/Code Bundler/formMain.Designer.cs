namespace Code_Bundler
{
    partial class formMain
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
            buttonSelectFolder = new Button();
            txtSelectedFolderPath = new TextBox();
            label1 = new Label();
            groupBox1 = new GroupBox();
            checkBoxOnlySelectedFolder = new CheckBox();
            checkBoxAddAllSubFolder = new CheckBox();
            txtExtensions = new TextBox();
            label2 = new Label();
            comboBoxExtansions = new ComboBox();
            buttonAddExtension = new Button();
            groupBox2 = new GroupBox();
            checkBoxMergeAllSubFolder = new CheckBox();
            txtSavedFileName = new TextBox();
            label4 = new Label();
            buttonSelectOutput = new Button();
            txtOutput = new TextBox();
            label3 = new Label();
            buttonMerge = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // buttonSelectFolder
            // 
            buttonSelectFolder.Location = new Point(379, 32);
            buttonSelectFolder.Name = "buttonSelectFolder";
            buttonSelectFolder.Size = new Size(30, 23);
            buttonSelectFolder.TabIndex = 0;
            buttonSelectFolder.Text = "...";
            buttonSelectFolder.UseVisualStyleBackColor = true;
            buttonSelectFolder.Click += buttonSelectFolder_Click;
            // 
            // txtSelectedFolderPath
            // 
            txtSelectedFolderPath.Location = new Point(12, 33);
            txtSelectedFolderPath.Name = "txtSelectedFolderPath";
            txtSelectedFolderPath.ReadOnly = true;
            txtSelectedFolderPath.Size = new Size(361, 23);
            txtSelectedFolderPath.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.Location = new Point(18, 9);
            label1.Name = "label1";
            label1.Size = new Size(166, 21);
            label1.TabIndex = 2;
            label1.Text = "Select Project Folder";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(checkBoxOnlySelectedFolder);
            groupBox1.Controls.Add(checkBoxAddAllSubFolder);
            groupBox1.Location = new Point(12, 62);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(161, 80);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "Extension Options";
            // 
            // checkBoxOnlySelectedFolder
            // 
            checkBoxOnlySelectedFolder.AutoSize = true;
            checkBoxOnlySelectedFolder.Location = new Point(6, 47);
            checkBoxOnlySelectedFolder.Name = "checkBoxOnlySelectedFolder";
            checkBoxOnlySelectedFolder.Size = new Size(134, 19);
            checkBoxOnlySelectedFolder.TabIndex = 1;
            checkBoxOnlySelectedFolder.Text = "Only Selected Folder";
            checkBoxOnlySelectedFolder.UseVisualStyleBackColor = true;
            checkBoxOnlySelectedFolder.CheckedChanged += checkBox_CheckedChanged;
            // 
            // checkBoxAddAllSubFolder
            // 
            checkBoxAddAllSubFolder.AutoSize = true;
            checkBoxAddAllSubFolder.Location = new Point(6, 22);
            checkBoxAddAllSubFolder.Name = "checkBoxAddAllSubFolder";
            checkBoxAddAllSubFolder.Size = new Size(124, 19);
            checkBoxAddAllSubFolder.TabIndex = 0;
            checkBoxAddAllSubFolder.Text = "Add All Subfolders";
            checkBoxAddAllSubFolder.UseVisualStyleBackColor = true;
            checkBoxAddAllSubFolder.CheckedChanged += checkBox_CheckedChanged;
            // 
            // txtExtensions
            // 
            txtExtensions.Location = new Point(179, 84);
            txtExtensions.Multiline = true;
            txtExtensions.Name = "txtExtensions";
            txtExtensions.ScrollBars = ScrollBars.Vertical;
            txtExtensions.Size = new Size(230, 114);
            txtExtensions.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(179, 66);
            label2.Name = "label2";
            label2.Size = new Size(130, 15);
            label2.TabIndex = 5;
            label2.Text = "Extensions to be Added";
            // 
            // comboBoxExtansions
            // 
            comboBoxExtansions.FormattingEnabled = true;
            comboBoxExtansions.Location = new Point(18, 148);
            comboBoxExtansions.Name = "comboBoxExtansions";
            comboBoxExtansions.Size = new Size(155, 23);
            comboBoxExtansions.TabIndex = 6;
            // 
            // buttonAddExtension
            // 
            buttonAddExtension.Location = new Point(18, 175);
            buttonAddExtension.Name = "buttonAddExtension";
            buttonAddExtension.Size = new Size(155, 23);
            buttonAddExtension.TabIndex = 7;
            buttonAddExtension.Text = "Add Extension ->";
            buttonAddExtension.UseVisualStyleBackColor = true;
            buttonAddExtension.Click += buttonAddExtension_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(checkBoxMergeAllSubFolder);
            groupBox2.Controls.Add(txtSavedFileName);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(buttonSelectOutput);
            groupBox2.Controls.Add(txtOutput);
            groupBox2.Controls.Add(label3);
            groupBox2.Location = new Point(12, 214);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(397, 137);
            groupBox2.TabIndex = 8;
            groupBox2.TabStop = false;
            groupBox2.Text = "Output Settings";
            // 
            // checkBoxMergeAllSubFolder
            // 
            checkBoxMergeAllSubFolder.AutoSize = true;
            checkBoxMergeAllSubFolder.Checked = true;
            checkBoxMergeAllSubFolder.CheckState = CheckState.Checked;
            checkBoxMergeAllSubFolder.Location = new Point(10, 112);
            checkBoxMergeAllSubFolder.Name = "checkBoxMergeAllSubFolder";
            checkBoxMergeAllSubFolder.Size = new Size(129, 19);
            checkBoxMergeAllSubFolder.TabIndex = 7;
            checkBoxMergeAllSubFolder.Text = "Include Sub-folders";
            checkBoxMergeAllSubFolder.UseVisualStyleBackColor = true;
            // 
            // txtSavedFileName
            // 
            txtSavedFileName.Location = new Point(10, 83);
            txtSavedFileName.Name = "txtSavedFileName";
            txtSavedFileName.Size = new Size(381, 23);
            txtSavedFileName.TabIndex = 6;
            txtSavedFileName.Text = "output";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(10, 65);
            label4.Name = "label4";
            label4.Size = new Size(94, 15);
            label4.TabIndex = 5;
            label4.Text = "Saved File Name";
            // 
            // buttonSelectOutput
            // 
            buttonSelectOutput.Location = new Point(361, 39);
            buttonSelectOutput.Name = "buttonSelectOutput";
            buttonSelectOutput.Size = new Size(30, 23);
            buttonSelectOutput.TabIndex = 2;
            buttonSelectOutput.Text = "...";
            buttonSelectOutput.UseVisualStyleBackColor = true;
            buttonSelectOutput.Click += buttonSelectOutput_Click;
            // 
            // txtOutput
            // 
            txtOutput.Location = new Point(10, 40);
            txtOutput.Name = "txtOutput";
            txtOutput.ReadOnly = true;
            txtOutput.Size = new Size(345, 23);
            txtOutput.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label3.Location = new Point(10, 22);
            label3.Name = "label3";
            label3.Size = new Size(152, 20);
            label3.TabIndex = 4;
            label3.Text = "Select Output Folder";
            // 
            // buttonMerge
            // 
            buttonMerge.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            buttonMerge.Location = new Point(12, 357);
            buttonMerge.Name = "buttonMerge";
            buttonMerge.Size = new Size(397, 43);
            buttonMerge.TabIndex = 9;
            buttonMerge.Text = "MERGE FILES";
            buttonMerge.UseVisualStyleBackColor = true;
            buttonMerge.Click += buttonMerge_Click;
            // 
            // formMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(421, 412);
            Controls.Add(buttonMerge);
            Controls.Add(groupBox2);
            Controls.Add(buttonAddExtension);
            Controls.Add(comboBoxExtansions);
            Controls.Add(label2);
            Controls.Add(txtExtensions);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Controls.Add(txtSelectedFolderPath);
            Controls.Add(buttonSelectFolder);
            Name = "formMain";
            Text = "Code Bundler";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Button buttonSelectFolder;
        private System.Windows.Forms.TextBox txtSelectedFolderPath;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckBox checkBoxOnlySelectedFolder;
        private System.Windows.Forms.CheckBox checkBoxAddAllSubFolder;
        private System.Windows.Forms.TextBox txtExtensions;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox comboBoxExtansions;
        private System.Windows.Forms.Button buttonAddExtension;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox txtSavedFileName;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button buttonSelectOutput;
        private System.Windows.Forms.TextBox txtOutput;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button buttonMerge;
        private System.Windows.Forms.CheckBox checkBoxMergeAllSubFolder;
    }
}