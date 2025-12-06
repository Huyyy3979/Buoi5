using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Drawing.Text;

namespace b5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void toolStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void cmbFonts_Click(object sender, EventArgs e)
        {

        }

        private void richText_TextChanged(object sender, EventArgs e)
        {
            string text = richText.Text;

            var words = text.Split(new char[] { ' ', '\n', '\r', '\t' },
                                   StringSplitOptions.RemoveEmptyEntries);

            tsslWordCount.Text = "Tổng số từ: " + words.Length;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            InstalledFontCollection fonts = new InstalledFontCollection();
            foreach (FontFamily font in fonts.Families)
            {
                cmbFonts.Items.Add(font.Name);
            }

            // Load size vào combobox size
            int[] sizes = { 8, 9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 26, 28, 36, 48, 72 };
            foreach (int s in sizes)
            {
                cmbSize.Items.Add(s.ToString());
            }

            // Giá trị mặc định
            cmbFonts.Text = "Tahoma";
            cmbSize.Text = "14";
            richText.Font = new Font("Tahoma", 14);
        }

        private void cmbFonts_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFontFromCombos();
        }

        private void cmbSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFontFromCombos();
        }

        private void ApplyFontFromCombos()
        {
            if (cmbFonts.Text == "" || cmbSize.Text == "") return;

            float size;
            if (!float.TryParse(cmbSize.Text, out size)) return;

            string fontName = cmbFonts.Text;

            // Nếu người dùng đã chọn chữ → đổi font cho phần được chọn
            if (richText.SelectionLength > 0 && richText.SelectionFont != null)
            {
                richText.SelectionFont = new Font(fontName, size);
            }
            else
            {
                // Ngược lại đổi font cho con trỏ hoặc toàn văn bản
                richText.Font = new Font(fontName, size);
            }
        }

        private void tsbNew_Click(object sender, EventArgs e)
        {
            richText.Clear();
            cmbFonts.Text = "Tahoma";
            cmbSize.Text = "14";
            richText.Font = new Font("Tahoma", 14);
            currentFile = "";
        }

        string currentFile = "";
        private void tsbOpen_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Rich Text (*.rtf)|*.rtf|Text File (*.txt)|*.txt";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                if (Path.GetExtension(ofd.FileName).ToLower() == ".rtf")
                    richText.LoadFile(ofd.FileName);
                else
                    richText.Text = File.ReadAllText(ofd.FileName);

                currentFile = ofd.FileName;
            }
        }

        private void tsbSave_Click(object sender, EventArgs e)
        {
            if (currentFile == "")
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "Rich Text (*.rtf)|*.rtf";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    richText.SaveFile(sfd.FileName);
                    currentFile = sfd.FileName;
                }
            }
            else
            {
                richText.SaveFile(currentFile);
                MessageBox.Show("Lưu thành công!");
            }
        }

        private void tsbBold_Click(object sender, EventArgs e)
        {
            ToggleStyle(FontStyle.Bold);
        }
        private void tsbItalic_Click(object sender, EventArgs e)
        {
            ToggleStyle(FontStyle.Italic);
        }
        private void tsbUnderline_Click(object sender, EventArgs e)
        {
            ToggleStyle(FontStyle.Underline);
        }
        private void ToggleStyle(FontStyle style)
        {
            // Nếu không có selection (chỉ con trỏ), dùng font tại caret; 
            // nếu selection có nhiều font, SelectionFont sẽ null — ta áp dụng cho toàn selection bằng cách dùng richText.SelectionFont ?? richText.Font
            Font selFont = richText.SelectionFont ?? richText.Font;

            // Nếu vẫn null (rất hiếm), thoát
            if (selFont == null) return;

            // Kiểm tra style hiện tại có đang bật style đó không
            bool hasStyle = (selFont.Style & style) == style;

            FontStyle newStyle;
            if (hasStyle)
                newStyle = selFont.Style & ~style; // tắt bit
            else
                newStyle = selFont.Style | style; // bật bit

            // Tạo font mới dựa vào Family và Size để tránh lỗi khi dùng constructor Font(Font, FontStyle)
            Font newFont = new Font(selFont.FontFamily, selFont.Size, newStyle);

            // Áp dụng cho selection (nếu selection có nhiều font, RichTextBox sẽ áp dụng newFont cho toàn vùng chọn)
            richText.SelectionFont = newFont;
        }

        private void tsbItalic_Click_1(object sender, EventArgs e)
        {
            ToggleStyle(FontStyle.Italic);
        }

        private void tsbUnderline_Click_1(object sender, EventArgs e)
        {
            ToggleStyle(FontStyle.Underline);
        }

        private void richText_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                int pos = richText.SelectionStart; // vị trí hiện tại sau khi nhấn space

                if (pos > 0)
                {
                    // Chọn lại ký tự space vừa gõ
                    richText.SelectionStart = pos - 1;
                    richText.SelectionLength = 1;

                    // Nếu ký tự là khoảng trắng -> bỏ gạch chân
                    if (richText.SelectedText == " ")
                    {
                        Font f = richText.SelectionFont ?? richText.Font;

                        // Xoá underline
                        FontStyle newStyle = f.Style & ~FontStyle.Underline;

                        richText.SelectionFont = new Font(f.FontFamily, f.Size, newStyle);
                    }

                    // Trả con trỏ về đúng vị trí ban đầu
                    richText.SelectionStart = pos;
                    richText.SelectionLength = 0;
                }
            }
        }

        private void địnhDạngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FontDialog fontDlg = new FontDialog();
            fontDlg.ShowColor = true;
            fontDlg.ShowEffects = true;

            if (fontDlg.ShowDialog() != DialogResult.Cancel)
            {
                if (richText.SelectionLength > 0)
                {
                    // Nếu đang chọn chữ → đổi font cho vùng chọn
                    richText.SelectionFont = fontDlg.Font;
                    richText.SelectionColor = fontDlg.Color;
                }
                else
                {
                    // Không chọn gì → đổi font cho toàn văn bản
                    richText.Font = fontDlg.Font;
                    richText.ForeColor = fontDlg.Color;
                }
            }
        }

        private void menuExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
