// formMain.cs
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Code_Bundler
{
    public partial class formMain : Form
    {
        private readonly FileManagerService _fileManager = new FileManagerService();
        private bool isHandlingCheckChange = false;

        public formMain()
        {
            InitializeComponent();
            SetFormDeign();
        }

        private void buttonSelectFolder_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog dialog = new FolderBrowserDialog())
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    txtSelectedFolderPath.Text = dialog.SelectedPath;
                    //UpdateExtensionsUI(true);
                    //SetComboBoxExtensions();
                }
            }
        }

        private void buttonSelectOutput_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog dialog = new FolderBrowserDialog())
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    txtOutput.Text = dialog.SelectedPath;
                }
            }
        }

        private void buttonAddExtension_Click(object sender, EventArgs e)
        {
            if (comboBoxExtansions.SelectedItem == null)
            {
                MessageBox.Show("Please select an extension from the list.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return; 
            }

            string selectedItem = comboBoxExtansions.SelectedItem.ToString();

            if (txtExtensions.Lines.Contains(selectedItem, StringComparer.OrdinalIgnoreCase))
            {
                MessageBox.Show($"Extension '{selectedItem}' is already in the list.", "Duplicate", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtExtensions.Text))
            {
                txtExtensions.Text = selectedItem;
            }
            else
            {
                txtExtensions.Text += Environment.NewLine + selectedItem;
            }
        }

        private void checkBox_CheckedChanged(object sender, EventArgs e)
        {
            var checkbox = (CheckBox)sender;

            if (!checkbox.Checked)
                return;

            if (string.IsNullOrWhiteSpace(txtSelectedFolderPath.Text))
            {
                isHandlingCheckChange = true;
                MessageBox.Show("Please select the file path first", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                checkbox.Checked = false;
                isHandlingCheckChange = false;
                return;
            }

            if (isHandlingCheckChange) return;
            isHandlingCheckChange = true;

            if (checkbox.Name == "checkBoxAddAllSubFolder")
                checkBoxOnlySelectedFolder.Checked = false;
            else if (checkbox.Name == "checkBoxOnlySelectedFolder")
                checkBoxAddAllSubFolder.Checked = false;

            UpdateExtensionsUI(checkBoxAddAllSubFolder.Checked);
            isHandlingCheckChange = false;
        }

        private void UpdateExtensionsUI(bool includeSubfolders)
        {
            string selectedPath = txtSelectedFolderPath.Text;
            if (!Directory.Exists(selectedPath))
            {
                txtExtensions.Clear();
                if (!string.IsNullOrWhiteSpace(selectedPath))
                {
                    MessageBox.Show("Select input folder.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                return;
            }

            List<string> extensions = _fileManager.GetUserFileExtensions(selectedPath, includeSubfolders);
            txtExtensions.Text = string.Join(Environment.NewLine, extensions);
        }

        private void buttonMerge_Click(object sender, EventArgs e)
        {
            string selectedFolder = txtSelectedFolderPath.Text;
            string outputFolder = txtOutput.Text;
            string fileName = txtSavedFileName.Text.Trim();

            if (!Directory.Exists(selectedFolder) || !Directory.Exists(outputFolder) || string.IsNullOrWhiteSpace(fileName))
            {
                MessageBox.Show("Please check input/output folders and file name.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string savePath = Path.Combine(outputFolder, fileName + ".txt");
            if (File.Exists(savePath))
            {
                var result = MessageBox.Show($"File '{fileName}.txt' already exists. Overwrite?", "File Exists", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.No) return;
            }

            List<string> allowedExtensions = txtExtensions.Lines
                .Where(ext => !string.IsNullOrWhiteSpace(ext))
                .Select(ext => ext.Trim().ToLower())
                .ToList();

            try
            {
                List<string> files = _fileManager.GetFilteredFiles(selectedFolder, allowedExtensions, checkBoxAddAllSubFolder.Checked);
                if (files.Count == 0)
                {
                    MessageBox.Show("No user-created files found with selected extensions.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                _fileManager.MergeFiles(selectedFolder, savePath, files);

                MessageBox.Show($"Files merged successfully!\nProcessed {files.Count} user files.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred during merge: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetComboBoxExtensions()
        {
            string selectedPath = txtSelectedFolderPath.Text;
            comboBoxExtansions.Items.Clear();
            if (Directory.Exists(selectedPath))
            {
                List<string> extensions = _fileManager.GetUserFileExtensions(selectedPath, true); 
                foreach (var extension in extensions)
                {
                    comboBoxExtansions.Items.Add(extension);
                }
            }
        }

        private void SetFormDeign()
        {
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.ControlBox = true;
        }
    }
}