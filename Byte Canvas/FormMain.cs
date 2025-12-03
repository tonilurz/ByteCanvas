using System;
using System.Drawing.Text;
using System.IO;
using System.Windows.Forms;

namespace ByteCanvas
{
    public partial class FormByteCanvas : Form
    {
        private string currentFilePath = string.Empty;
        private bool isDirty = false;
        private bool SaveToFile(string filePath)
        {
            try
            {
                richTextBox1.SaveFile(filePath, RichTextBoxStreamType.PlainText);
                isDirty = false;
                currentFilePath = filePath;
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving file: {ex.Message}", "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                const bool V = false;
                return V;
            }
        }
        public FormByteCanvas()
        {
            InitializeComponent();
        }   
             private void SavetoFile(string filePath)

        {
            richTextBox1.SaveFile(filePath, RichTextBoxStreamType.PlainText);
            currentFilePath = filePath;
            isDirty = false;
       
        }

        private void fileToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //The user just raised the exit event because they clicked on our exit
            //sub menu item
            //So now as developers we have to handle that event with out code behind.
            //Let's create a message box before we allow them to exit
            var results = MessageBox.Show("Are you sure you want to exit", "For quiters",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            //Now let's evaluate their choice
            if (results == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void Title_Click(object sender, EventArgs e)
        {

        }

        private void toolsToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)

        {
            // Open File Dialog to load a text file
            using (OpenFileDialog openFileDialog1 = new OpenFileDialog())
            {
                openFileDialog1.Filter = "Text Files (*.txt)|*txt|All Files (*.*)|*.*";
                openFileDialog1.Title = "Open Text File";

                // Checking for New File from File
                // 
                if (openFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    // Load the file into the rich text box
                    richTextBox1.LoadFile(openFileDialog1.FileName, RichTextBoxStreamType.PlainText);
                }
            }
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // New file and ask to save changes if needed
            if (!string.IsNullOrEmpty(richTextBox1.Text))
            {
                var results = MessageBox.Show("Do you want to save changes to your current document?", "Unsaved Changes",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Warning);
                if (results == DialogResult.Yes)
                {
                    // Code to save the document would go here
                    richTextBox1.Clear();
                }
                else if (results == DialogResult.No)
                {
                    richTextBox1.Clear();
                }
                // If Cancel, do nothing
            }
            else
            {
                richTextBox1.ResetText();
            }
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void undoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (richTextBox1.CanUndo)
            {
                richTextBox1.Undo();
            }
        }

        private void redoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (richTextBox1.CanRedo)
            {
                richTextBox1.Redo();

            }
        }

        private void cutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(richTextBox1.SelectedText))
            {
                richTextBox1.Cut();
            }
        }

        private void copyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(richTextBox1.SelectedText))
            {
                richTextBox1.Copy();
            }
        }

        private void pasteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Clipboard.ContainsText())
            {
                richTextBox1.Paste();
            }
        }

        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
           saveFileDialog1.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
           saveFileDialog1.Title = "Save As";
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                SaveToFile(saveFileDialog1.FileName);
            }

        }
       

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // IF we never saved the file before this will send to Save As before Saving
            if (string.IsNullOrEmpty(currentFilePath))
            {
                saveAsToolStripMenuItem_Click(sender, e);
                return;
            }
            //Save to excisting file path
            _ = SaveToFile(currentFilePath);
        }
    }
}




