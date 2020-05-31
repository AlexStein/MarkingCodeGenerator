using NBarCodes;
using QRCoder;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace MarkingCodeGenerator
{
    public partial class FormMain : Form
    {
        private static Random random = new Random();
        private const string letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789<>?!,.()+-*/_=;:`%$";
        private const string egais_letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

        public FormMain()
        {
            InitializeComponent();
        }

        private void ButtonGenerate_Click(object sender, EventArgs e)
        {
            string BarCode = textBoxBarcode.Text;

            textBoxMarkingCode.Text = GenerateMarkingCode(BarCode);

            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(textBoxMarkingCode.Text, QRCodeGenerator.ECCLevel.Q);
            QRCode qrCode = new QRCode(qrCodeData);
            Bitmap qrCodeImage = qrCode.GetGraphic(4);

            pictureBoxQR.Image = qrCodeImage;

            BarCodeSettings settings = new BarCodeSettings
            {
                Data = BarCode
            };

            if (BarCode.Length == 8)
            {
                settings.Type = BarCodeType.Ean8;
            }
            else if (BarCode.Length == 12 || BarCode.Length == 13)
            {
                settings.Type = BarCodeType.Ean13;
            }
            else
            {
                textBoxMarkingCode.Text = string.Empty;
                return;
            }

            BarCodeGenerator generator = new BarCodeGenerator(settings);

            if (generator.TestRender(out string ErrorString))
            {
                Image barcodeImage = generator.GenerateImage();
                pictureBoxBC.Image = barcodeImage;
            }
            else
            {
                textBoxMarkingCode.Text = ErrorString;
                return;
            }
        }

        private string GenerateMarkingCode(string BarCode)
        {
            string MarkingCode = string.Empty;

            switch (comboBoxType.SelectedIndex)
            {
                case 0:
                    MarkingCode += BarCode.PadLeft(14, '0');
                    MarkingCode += GetSerial(15);
                    break;
                case 1:
                    MarkingCode += "01";
                    MarkingCode += BarCode.PadLeft(14, '0');
                    MarkingCode += "21";
                    MarkingCode += GetSerial(7);
                    MarkingCode += "9099";
                    MarkingCode += GetSerial(8);
                    break;
                case 2:
                    MarkingCode += "01";
                    MarkingCode += BarCode.PadLeft(14, '0');
                    MarkingCode += "21";
                    MarkingCode += GetSerial(13);
                    MarkingCode += "240";
                    MarkingCode += "6403";
                    MarkingCode += "91ffd0";
                    MarkingCode += "92";
                    MarkingCode += GetSignature();
                    break;
                case 3:
                    MarkingCode += GetAlcoMarkType();
                    MarkingCode += GetNumber(3);
                    MarkingCode += GetNumber(7);
                    MarkingCode += "80118001";
                    MarkingCode += GetEgaisSignature();
                    break;
                default:
                    break;
            }
            return MarkingCode;
        }

        private string GetEgaisSignature()
        {
            return RandomString(129, egais_letters);
        }

        private string GetNumber(int Len)
        {
            return RandomString(Len, "0123456789");
        }

        private string GetAlcoMarkType()
        {
            List<int> types = new List<int>();

            types.AddRange(GetIntRange(1, 11));
            types.AddRange(GetIntRange(20, 30));
            types.Add(31);
            types.AddRange(GetIntRange(101, 186));
            types.AddRange(GetIntRange(202, 247));

            return types[random.Next(types.Count - 1)].ToString().PadLeft(3, '0');
        }

        private List<int> GetIntRange(int start, int end)
        {
            List<int> range = new List<int>();
            for (int i = start; i < end; i++)
            {
                range.Add(i);
            }
            return range;
        }

        private string GetSerial(int Len)
        {
            return RandomString(Len, letters);
        }

        private string GetSignature()
        {
            string signature = RandomString(64, letters);
            byte[] plainTextBytes = System.Text.Encoding.UTF8.GetBytes(signature);
            return Convert.ToBase64String(plainTextBytes);
        }

        private void ComboBox1_SelectionChangeCommitted(object sender, EventArgs e)
        {
            buttonGenerate.PerformClick();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string[] types = {
                "Tobacco pack",
                "Tobacco block",
                "Footwear & GS1",
                "Alcohol EGAIS 3.0"
            };

            comboBoxType.Items.AddRange(types);
            comboBoxType.SelectedItem = "Footwear & GS1";

            buttonGenerate.PerformClick();
        }

        public static string RandomString(int length, string chars)
        {
            return new string(Enumerable.Repeat(chars, length)
              .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        private void ButtonCopy_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(textBoxMarkingCode.Text);
        }
    }
}
