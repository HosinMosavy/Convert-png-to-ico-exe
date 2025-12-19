using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;

namespace convertor
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnSelectPng_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "PNG Files (*.png)|*.png";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                txtPngPath.Text = ofd.FileName;
                txtIcoPath.Text = Path.ChangeExtension(ofd.FileName, ".ico");
            }
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            if (!File.Exists(txtPngPath.Text))
            {
                MessageBox.Show("مسیر PNG درست نیست.");
                return;
            }

            try
            {
                CreateTransparentIcon(txtPngPath.Text, txtIcoPath.Text);
                MessageBox.Show("آیکن با شفافیت کامل ساخته شد!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطا: " + ex.Message);
            }
        }
        private void CreateTransparentIcon(string pngPath, string icoPath)
        {
            using (Bitmap bmp = (Bitmap)Image.FromFile(pngPath))
            {
                using (FileStream fs = new FileStream(icoPath, FileMode.Create))
                using (BinaryWriter bw = new BinaryWriter(fs))
                {
                    bw.Write((short)0);
                    bw.Write((short)1);
                    bw.Write((short)1);

                    using (MemoryStream pngData = new MemoryStream())
                    {
                        bmp.Save(pngData, ImageFormat.Png);

                        bw.Write((byte)bmp.Width);
                        bw.Write((byte)bmp.Height);  
                        bw.Write((byte)0);       
                        bw.Write((byte)0);          
                        bw.Write((short)1);           
                        bw.Write((short)32);          
                        bw.Write((int)pngData.Length); 
                        bw.Write(22);                 

                      
                        bw.Write(pngData.ToArray());
                    }
                }
            }

        }
    }
}

