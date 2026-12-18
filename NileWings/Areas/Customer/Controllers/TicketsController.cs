using Microsoft.AspNetCore.Mvc;

namespace NileWings.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class TicketsController : Controller
    {
        [HttpGet]
        public IActionResult BoardingPass(string? pnr)
        {
            var model = new BoardingPassVM
            {
                Pnr = (pnr ?? string.Empty).Trim().ToUpperInvariant()
            };

            // The booking behind the PNR comes from the model layer, so the pass renders empty.
            return View(model);
        }

        /// <summary>Renders the scannable QR for a booking reference.</summary>
        [HttpGet]
        public IActionResult Qr(string? pnr)
        {
            var content = string.IsNullOrWhiteSpace(pnr) ? "NILEWINGS" : pnr.Trim().ToUpperInvariant();
            var png = QrCodeGenerator.Png($"NILEWINGS|{content}");
            return File(png, "image/png");
        }
    }
}
