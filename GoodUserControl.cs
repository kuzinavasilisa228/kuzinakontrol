using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ivanovkontr2.DB;

namespace ivanovkontr2
{
    public partial class GoodUserControl : UserControl
    {
        public GoodUserControl()
        {
            InitializeComponent();
        }
        public void SetData(Goods good)
        {
            iDTextBox.Text = good.ID.ToString();
            nameTextBox.Text = good.Name;

            if (good.Image != null)
            {
                using (var ms = new MemoryStream(good.Image))
                {
                    ImagePictureBox.Image = Image.FromStream(ms);
                }
            }
            else
            {
                ImagePictureBox.Image = Properties.Resources.Default;
            }
        }
    }
}
  
