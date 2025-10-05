using System.Text.Json;
using QRCoder;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace EVChargingSystem.Infrastructure.Security
{
    public class QRCodeGenerator
    {
        public static string GenerateQRCodeData(string reservationId, string ownerNIC, string stationId, string slotId, DateTime reservationDate)
        {
            var qrData = new
            {
                ReservationId = reservationId,
                OwnerNIC = ownerNIC,
                StationId = stationId,
                SlotId = slotId,
                ReservationDate = reservationDate,
                GeneratedAt = DateTime.UtcNow
            };

            return JsonSerializer.Serialize(qrData);
        }

        public static string GenerateQRCodeForReservation(string reservationId, string ownerNIC, string stationId, string slotId, DateTime reservationDate)
        {
            var qrData = GenerateQRCodeData(reservationId, ownerNIC, stationId, slotId, reservationDate);
            
            // Generate QR code using QRCoder
            var qrGenerator = new QRCoder.QRCodeGenerator();
            var qrCodeData = qrGenerator.CreateQrCode(qrData, QRCoder.QRCodeGenerator.ECCLevel.Q);
            var qrCode = new QRCoder.PngByteQRCode(qrCodeData);
            var qrCodeBytes = qrCode.GetGraphic(20);
            
            return Convert.ToBase64String(qrCodeBytes);
        }

        public static string GenerateQRCodeBase64(string data)
        {
            // Simple base64 encoding for QR code data
            return Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(data));
        }
    }
}
