using Core;
using QRCoder;
using System.Drawing;

namespace NET4_8__Form
{
    public class QrHelper
    {
        public static Bitmap GenerateQRImage(NetworkProfile networkProfile)
        {
            string wifiString = $"WIFI:T:{networkProfile.Encryption};S:{networkProfile.SSID};P:{networkProfile.Password};H:{networkProfile.Hidden.ToString().ToLower()};;";

            var qrGenerator = new QRCodeGenerator();
            var qrData = qrGenerator.CreateQrCode(wifiString, QRCodeGenerator.ECCLevel.M);
            var qrCode = new QRCode(qrData);

            Bitmap qrImage = qrCode.GetGraphic(20);

            return qrImage;
        }
    }
}
