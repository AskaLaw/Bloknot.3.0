using System.Drawing.Printing;
using System.Drawing.Printing;

namespace I_207.Bebe
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void сохранитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (saveFileDialog1.ShowDialog() == DialogResult.OK) ;
            {
                string filePath = saveFileDialog1.FileName;

                try
                {
                    string textToSave = richTextBox1.Text;
                    File.WriteAllText(filePath, textToSave);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }

        private void открытьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK) ;
            {
                string filePath = openFileDialog1.FileName;

                try
                {
                    string fileContent = File.ReadAllText(filePath);
                    richTextBox1.Text = fileContent;
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }

        private void печатьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (printDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    printDocument1.Print();
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }

        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            string text = richTextBox1.Text;
            Font font = new Font("Times New Roman", 12);

            e.Graphics.DrawString(text, font, Brushes.Black,
                (float)e.MarginBounds.Left, (float)e.MarginBounds.Top,
                StringFormat.GenericTypographic);
        }
    }
}
