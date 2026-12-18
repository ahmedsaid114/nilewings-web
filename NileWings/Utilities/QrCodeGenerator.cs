using QRCoder;

namespace NileWings.Utilities
{
    /// <summary>Renders a scannable QR code for a boarding pass.</summary>
    public static class QrCodeGenerator
    {
        public static byte[] Png(string content, int pixelsPerModule = 6)
        {
            using var generator = new QRCodeGenerator();
            using var data = generator.CreateQrCode(content, QRCodeGenerator.ECCLevel.Q);
            var png = new PngByteQRCode(data);
            return png.GetGraphic(pixelsPerModule);
        }
    }
}
