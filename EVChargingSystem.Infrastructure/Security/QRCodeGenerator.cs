// ============================================================================
// File: QRCodeGenerator.cs
// Description: Utility class for generating QR codes for bookings
// Author: EV Charging System Team
// Created: 2025
// ============================================================================

using System.Text.Json;
using QRCoder;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace EVChargingSystem.Infrastructure.Security
{
    /// <summary>
    /// Utility class for generating QR codes for booking reservations
    /// </summary>
    public class QRCodeGenerator
    {
        /// <summary>
        /// Generates JSON data for QR code containing reservation information
        /// </summary>
        /// <param name="reservationId">Booking reservation ID</param>
        /// <param name="ownerNIC">EV owner's National Identity Card number</param>
        /// <param name="stationId">Charging station ID</param>
        /// <param name="slotId">Slot ID</param>
        /// <param name="reservationDate">Reservation date and time</param>
        /// <returns>JSON serialized string containing reservation data</returns>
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

        /// <summary>
        /// Generates a base64-encoded PNG QR code image for a reservation
        /// </summary>
        /// <param name="reservationId">Booking reservation ID</param>
        /// <param name="ownerNIC">EV owner's National Identity Card number</param>
        /// <param name="stationId">Charging station ID</param>
        /// <param name="slotId">Slot ID</param>
        /// <param name="reservationDate">Reservation date and time</param>
        /// <returns>Base64 encoded PNG QR code image</returns>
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

        /// <summary>
        /// Generates a base64-encoded string from data
        /// </summary>
        /// <param name="data">Data to encode</param>
        /// <returns>Base64 encoded string</returns>
        public static string GenerateQRCodeBase64(string data)
        {
            // Simple base64 encoding for QR code data
            return Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(data));
        }
    }
}
