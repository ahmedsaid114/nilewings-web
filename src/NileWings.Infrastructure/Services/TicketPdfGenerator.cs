using NileWings.Application.Abstractions;
using NileWings.Domain.Entities;
using QRCoder;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace NileWings.Infrastructure.Services;

/// <summary>
/// Boarding pass PDF: one page per booking with every passenger's ticket and a QR code that
/// encodes the PNR, flight and seat so ground staff can scan it.
/// </summary>
public sealed class TicketPdfGenerator : ITicketPdfGenerator
{
    private const string Navy = "#0B2545";
    private const string Accent = "#C8A15A";
    private const string Muted = "#5B6B7C";

    static TicketPdfGenerator()
    {
        QuestPDF.Settings.License = LicenseType.Community;
        QuestPDF.Settings.EnableDebugging = false;
    }

    public byte[] Generate(Booking booking)
    {
        var flight = booking.Flight;
        var route = flight.Route;
        var departureLocal = flight.DepartureUtc.AddHours(2);
        var boardingLocal = departureLocal.AddMinutes(-30);

        return Document.Create(document =>
        {
            document.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(30);
                page.DefaultTextStyle(x => x.FontSize(11).FontColor("#1B2733"));

                page.Header().Element(header =>
                {
                    header.Row(row =>
                    {
                        row.RelativeItem().Column(col =>
                        {
                            col.Item().Text("NileWings").FontSize(24).Bold().FontColor(Navy);
                            col.Item().Text("Domestic flights across Egypt").FontSize(9).FontColor(Muted);
                        });
                        row.ConstantItem(150).AlignRight().Column(col =>
                        {
                            col.Item().Text("BOARDING PASS").FontSize(9).Bold().FontColor(Accent).LetterSpacing(0.15f);
                            col.Item().Text(flight.FlightNumber).FontSize(18).Bold().FontColor(Navy);
                        });
                    });
                });

                page.Content().PaddingVertical(18).Column(col =>
                {
                    col.Spacing(14);

                    col.Item().Background(Navy).Padding(18).Row(row =>
                    {
                        row.RelativeItem().Column(c =>
                        {
                            c.Item().Text(route.Origin.Code).FontSize(34).Bold().FontColor(Colors.White);
                            c.Item().Text(route.Origin.City).FontSize(10).FontColor("#C9D6E3");
                        });
                        row.RelativeItem().AlignCenter().Column(c =>
                        {
                            c.Item().AlignCenter().Text($"{route.DistanceKm:0} km").FontSize(9).FontColor("#C9D6E3");
                            c.Item().AlignCenter().Text("------>").FontSize(14).FontColor(Accent);
                            c.Item().AlignCenter().Text($"{route.EstimatedDurationMin} min").FontSize(9).FontColor("#C9D6E3");
                        });
                        row.RelativeItem().AlignRight().Column(c =>
                        {
                            c.Item().AlignRight().Text(route.Destination.Code).FontSize(34).Bold().FontColor(Colors.White);
                            c.Item().AlignRight().Text(route.Destination.City).FontSize(10).FontColor("#C9D6E3");
                        });
                    });

                    col.Item().Row(row =>
                    {
                        row.RelativeItem().Column(c =>
                        {
                            Field(c, "PASSENGER", string.Join(", ", booking.Passengers.Select(p => $"{p.FirstName} {p.LastName}".ToUpperInvariant())));
                            Field(c, "FLIGHT", flight.FlightNumber);
                            Field(c, "DATE", departureLocal.ToString("dd MMM yyyy").ToUpperInvariant());
                            Field(c, "BOOKING REFERENCE (PNR)", booking.Pnr);
                        });
                        row.ConstantItem(20);
                        row.RelativeItem().Column(c =>
                        {
                            Field(c, "BOARDING", boardingLocal.ToString("HH:mm"));
                            Field(c, "DEPARTURE", departureLocal.ToString("HH:mm"));
                            Field(c, "GATE", flight.Gate ?? "TBA");
                            Field(c, "CABIN", booking.CabinClass.ToString().ToUpperInvariant());
                        });
                    });

                    col.Item().PaddingTop(6).LineHorizontal(1).LineColor("#DCE3EA");

                    col.Item().Text("Tickets").FontSize(12).Bold().FontColor(Navy);
                    col.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(3);
                            columns.RelativeColumn(3);
                            columns.RelativeColumn(1.4f);
                            columns.RelativeColumn(1.4f);
                            columns.RelativeColumn(2);
                        });

                        table.Header(h =>
                        {
                            h.Cell().Element(HeaderCell).Text("PASSENGER");
                            h.Cell().Element(HeaderCell).Text("TICKET");
                            h.Cell().Element(HeaderCell).Text("SEAT");
                            h.Cell().Element(HeaderCell).Text("BAGS");
                            h.Cell().Element(HeaderCell).Text("FARE");
                        });

                        foreach (var ticket in booking.Tickets.OrderBy(t => t.PassengerId))
                        {
                            var passenger = booking.Passengers.First(p => p.Id == ticket.PassengerId);
                            table.Cell().Element(BodyCell).Text($"{passenger.FirstName} {passenger.LastName}");
                            table.Cell().Element(BodyCell).Text(ticket.TicketNumber);
                            table.Cell().Element(BodyCell).Text(ticket.FlightSeat?.Seat?.SeatNumber ?? "-");
                            table.Cell().Element(BodyCell).Text($"{ticket.BaggageAllowanceKg} kg");
                            table.Cell().Element(BodyCell).Text($"{ticket.FareAmount + ticket.TaxAmount:0.00} EGP");
                        }
                    });

                    col.Item().PaddingTop(10).Row(row =>
                    {
                        row.RelativeItem().Column(c =>
                        {
                            c.Item().Text("Price paid").FontSize(9).FontColor(Muted);
                            c.Item().Text($"{booking.TotalAmount:0.00} {booking.Currency}").FontSize(16).Bold().FontColor(Navy);
                            if (booking.PointsDiscount > 0)
                                c.Item().Text($"Points used: {booking.PointsUsed} (-{booking.PointsDiscount:0.00} EGP)").FontSize(8).FontColor(Muted);
                            c.Item().PaddingTop(6).Text("Please arrive at the gate 45 minutes before departure with a valid ID.")
                                .FontSize(8).FontColor(Muted);
                        });

                        row.ConstantItem(110).AlignRight().Column(c =>
                        {
                            var payload = $"NILEWINGS|{booking.Pnr}|{flight.FlightNumber}|{route.Origin.Code}-{route.Destination.Code}|{departureLocal:yyyyMMddHHmm}";
                            using var generator = new QRCodeGenerator();
                            using var data = generator.CreateQrCode(payload, QRCodeGenerator.ECCLevel.M);
                            var png = new PngByteQRCode(data).GetGraphic(8);
                            c.Item().Width(96).Height(96).Image(png);
                            c.Item().AlignCenter().Text(booking.Pnr).FontSize(9).Bold().FontColor(Navy);
                        });
                    });
                });

                page.Footer().AlignCenter().Text(text =>
                {
                    text.Span("NileWings - Egypt  |  ").FontSize(8).FontColor(Muted);
                    text.Span($"Issued {DateTime.UtcNow:dd MMM yyyy HH:mm} UTC  |  ").FontSize(8).FontColor(Muted);
                    text.Span("nilewings.eg").FontSize(8).FontColor(Muted);
                });
            });
        }).GeneratePdf();
    }

    private static void Field(ColumnDescriptor column, string label, string value)
    {
        column.Item().PaddingBottom(8).Column(c =>
        {
            c.Item().Text(label).FontSize(7).FontColor(Muted).LetterSpacing(0.1f);
            c.Item().Text(value).FontSize(13).Bold().FontColor(Navy);
        });
    }

    private static IContainer HeaderCell(IContainer container) =>
        container.Background("#F1F4F8").BorderBottom(1).BorderColor("#DCE3EA").Padding(6).DefaultTextStyle(x => x.FontSize(9).Bold());

    private static IContainer BodyCell(IContainer container) =>
        container.BorderBottom(1).BorderColor("#E7EDF3").Padding(6).DefaultTextStyle(x => x.FontSize(9));
}
