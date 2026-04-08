using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ivanovkontr2
{
    public partial class TitleUserControl : UserControl
    {
        private string Title { get; set; }
        private string ButtonName { get; set; }
        public TitleUserControl(string title, string buttonName = "")
        {
            InitializeComponent();
            Title = title;
            ButtonName = buttonName;
        }

        private void buttonLeave_Click(object sender, EventArgs e)
        {
            Form formParent = this.Parent as Form;

            if (formParent != null)
            {
                formParent.Close();
            }
        }

        private void TitleUserControl_Load(object sender, EventArgs e)
        {
            this.BackColor = Color.FromArgb(250, 191, 255);

            labelTitle.Text = Title;
            SetTitleToCenter();

            if (!String.IsNullOrEmpty(ButtonName))
            {
                buttonLeave.Text = ButtonName;
            }
            else
            {
                buttonLeave.Visible = false;
            }
        }
        private void SetTitleToCenter()
        {
            labelTitle.Location = new Point(this.Width / 2 - labelTitle.Width / 2, 20);
        }
        public void ChangeSize(int width)
        {
            this.Width = width;
            SetTitleToCenter();
            pictureBox1.Location = new Point(this.Width - pictureBox1.Width - 15, pictureBox1.Location.Y);
        }
    }
}
