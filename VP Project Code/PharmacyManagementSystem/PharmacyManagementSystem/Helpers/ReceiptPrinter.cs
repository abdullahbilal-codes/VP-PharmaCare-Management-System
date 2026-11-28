using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using PharmacyManagementSystem.Models;

namespace PharmacyManagementSystem.Helpers
{
    public static class ReceiptPrinter
    {
        public static void ShowPrintPreview(Sale sale)
        {
            if (sale == null) return;

            PrintDocument doc = new PrintDocument();
            doc.DocumentName = "Receipt_" + sale.ReceiptNumber;
            doc.PrintPage += (sender, e) => RenderSaleReceipt(e.Graphics, e.MarginBounds, sale);

            using (PrintPreviewDialog preview = new PrintPreviewDialog())
            {
                preview.Document = doc;
                preview.Width = 760;
                preview.Height = 640;
                preview.StartPosition = FormStartPosition.CenterParent;
                preview.ShowDialog();
            }
        }

        public static void ShowSalesReportPreview(string title, DateTime fromDate, DateTime toDate, DataGridView sourceGrid, string summaryLine)
        {
            PrintDocument doc = new PrintDocument();
            doc.DocumentName = "SalesReport";
            doc.DefaultPageSettings.Landscape = true;
            doc.PrintPage += (sender, e) => RenderReportPage(e.Graphics, e.MarginBounds, title, fromDate, toDate, sourceGrid, summaryLine);

            using (PrintPreviewDialog preview = new PrintPreviewDialog())
            {
                preview.Document = doc;
                preview.Width = 960;
                preview.Height = 680;
                preview.StartPosition = FormStartPosition.CenterParent;
                preview.ShowDialog();
            }
        }

        private static void RenderSaleReceipt(Graphics g, Rectangle bounds, Sale sale)
        {
            Font titleFont = new Font("Segoe UI", 15, FontStyle.Bold);
            Font subFont = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            Font boldFont = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            Font itemFont = new Font("Consolas", 9.5F, FontStyle.Regular);

            float y = bounds.Top;
            float left = bounds.Left;
            float right = bounds.Right;

            StringFormat centerFormat = new StringFormat { Alignment = StringAlignment.Center };
            float centerX = left + bounds.Width / 2f;

            g.DrawString("PHARMACY & MEDICAL STORE", titleFont, Brushes.Black, centerX, y, centerFormat);
            y += 28;
            g.DrawString("Kamra Cantt - Customer Sales Receipt", subFont, Brushes.DimGray, centerX, y, centerFormat);
            y += 22;

            g.DrawLine(Pens.Black, left, y, right, y);
            y += 10;

            g.DrawString("Receipt #: " + sale.ReceiptNumber, boldFont, Brushes.Black, left, y);
            g.DrawString("Date: " + sale.SaleDate.ToString("dd-MMM-yyyy hh:mm tt"), subFont, Brushes.Black, right - 220, y);
            y += 20;

            g.DrawString("Customer: " + (string.IsNullOrWhiteSpace(sale.CustomerName) ? "Walk-in Customer" : sale.CustomerName), subFont, Brushes.Black, left, y);
            g.DrawString("Payment: " + sale.PaymentMethod, subFont, Brushes.Black, right - 220, y);
            y += 20;

            if (!string.IsNullOrWhiteSpace(sale.CustomerPhone))
            {
                g.DrawString("Phone: " + sale.CustomerPhone, subFont, Brushes.Black, left, y);
                y += 18;
            }

            if (!string.IsNullOrWhiteSpace(sale.SoldByName))
            {
                g.DrawString("Cashier: " + sale.SoldByName, subFont, Brushes.Black, left, y);
                y += 18;
            }

            y += 6;
            g.DrawLine(Pens.Black, left, y, right, y);
            y += 8;

            g.DrawString("Medicine", boldFont, Brushes.Black, left, y);
            g.DrawString("Batch", boldFont, Brushes.Black, left + 230, y);
            g.DrawString("Qty", boldFont, Brushes.Black, left + 350, y);
            g.DrawString("Rate", boldFont, Brushes.Black, left + 410, y);
            g.DrawString("Total", boldFont, Brushes.Black, left + 500, y);
            y += 20;
            g.DrawLine(Pens.Gray, left, y, right, y);
            y += 8;

            foreach (SaleItem item in sale.Items)
            {
                string medName = item.MedicineName ?? "";
                if (medName.Length > 28) medName = medName.Substring(0, 25) + "...";

                g.DrawString(medName, itemFont, Brushes.Black, left, y);
                g.DrawString(item.BatchNumber ?? "", itemFont, Brushes.Black, left + 230, y);
                g.DrawString(item.Quantity.ToString(), itemFont, Brushes.Black, left + 355, y);
                g.DrawString(item.UnitPrice.ToString("N2"), itemFont, Brushes.Black, left + 410, y);
                g.DrawString(item.LineTotal.ToString("N2"), itemFont, Brushes.Black, left + 500, y);
                y += 20;
            }

            y += 8;
            g.DrawLine(Pens.Black, left, y, right, y);
            y += 10;

            g.DrawString("Subtotal:", subFont, Brushes.Black, left + 380, y);
            g.DrawString("Rs. " + sale.Subtotal.ToString("N2"), boldFont, Brushes.Black, left + 485, y);
            y += 20;

            g.DrawString($"Discount ({sale.DiscountPercent:0.##}%):", subFont, Brushes.Black, left + 380, y);
            g.DrawString("Rs. " + sale.DiscountAmount.ToString("N2"), subFont, Brushes.Black, left + 485, y);
            y += 22;

            g.DrawString("Net Total:", new Font("Segoe UI", 11, FontStyle.Bold), Brushes.Black, left + 380, y);
            g.DrawString("Rs. " + sale.NetTotal.ToString("N2"), new Font("Segoe UI", 11, FontStyle.Bold), Brushes.Black, left + 485, y);
            y += 35;

            g.DrawLine(Pens.DarkGray, left, y, right, y);
            y += 12;
            g.DrawString("Thank you for visiting! Get well soon.", subFont, Brushes.DimGray, centerX, y, centerFormat);
        }

        private static void RenderReportPage(Graphics g, Rectangle bounds, string title, DateTime fromDate, DateTime toDate, DataGridView grid, string summaryLine)
        {
            Font titleFont = new Font("Segoe UI", 14, FontStyle.Bold);
            Font subFont = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            Font boldFont = new Font("Segoe UI", 9F, FontStyle.Bold);
            Font cellFont = new Font("Segoe UI", 8.5F, FontStyle.Regular);

            float y = bounds.Top;
            float left = bounds.Left;

            g.DrawString("PHARMACY & MEDICAL STORE MANAGEMENT SYSTEM", titleFont, Brushes.Black, left, y);
            y += 26;
            g.DrawString($"{title}  ({fromDate:dd-MMM-yyyy} to {toDate:dd-MMM-yyyy})", boldFont, Brushes.DimGray, left, y);
            y += 20;
            g.DrawString(summaryLine, subFont, Brushes.Black, left, y);
            y += 22;
            g.DrawLine(Pens.Black, left, y, bounds.Right, y);
            y += 8;

            int visibleCols = 0;
            foreach (DataGridViewColumn col in grid.Columns)
            {
                if (col.Visible) visibleCols++;
            }
            if (visibleCols == 0) return;

            float colWidth = bounds.Width / (float)visibleCols;
            float x = left;
            foreach (DataGridViewColumn col in grid.Columns)
            {
                if (!col.Visible) continue;
                g.DrawString(col.HeaderText, boldFont, Brushes.Black, new RectangleF(x, y, colWidth - 4, 20));
                x += colWidth;
            }
            y += 22;
            g.DrawLine(Pens.Gray, left, y, bounds.Right, y);
            y += 6;

            int maxRows = Math.Min(grid.Rows.Count, 28);
            for (int i = 0; i < maxRows; i++)
            {
                DataGridViewRow row = grid.Rows[i];
                if (row.IsNewRow) continue;
                x = left;
                foreach (DataGridViewColumn col in grid.Columns)
                {
                    if (!col.Visible) continue;
                    string val = Convert.ToString(row.Cells[col.Index].Value);
                    g.DrawString(val, cellFont, Brushes.Black, new RectangleF(x, y, colWidth - 4, 18));
                    x += colWidth;
                }
                y += 20;
            }
        }
    }
}
