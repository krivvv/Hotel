using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Windows.Media;
using System.IO;
using System.Diagnostics;
using BLL.DTO;
using BLL.Services;
using OxyPlot;
using OxyPlot.Series;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Microsoft.Win32;
using System.Windows;
using OxyPlot.Wpf;
using _1.ViewModels;
using Element = iTextSharp.text.Element;
using PageSize = iTextSharp.text.PageSize;

namespace _1.Admin.ViewModels
{
    public class ReportViewModel : INotifyPropertyChanged
    {
        private readonly ReportService _reportService;
        private ReportDataDTO _currentReport;

        // Свойства с уведомлениями
        private DateTime? _startDate;
        private DateTime? _endDate;
        private string _totalRevenueText;
        private string _totalBookingsText;
        private PlotModel _bookingsChart;
        private PlotModel _revenueRoomsChart;
        private PlotModel _revenueServicesChart;

        public event PropertyChangedEventHandler PropertyChanged;

        public DateTime? StartDate
        {
            get => _startDate;
            set => SetProperty(ref _startDate, value);
        }

        public DateTime? EndDate
        {
            get => _endDate;
            set => SetProperty(ref _endDate, value);
        }

        public string TotalRevenueText
        {
            get => _totalRevenueText;
            set => SetProperty(ref _totalRevenueText, value);
        }

        public string TotalBookingsText
        {
            get => _totalBookingsText;
            set => SetProperty(ref _totalBookingsText, value);
        }

        public PlotModel BookingsChart
        {
            get => _bookingsChart;
            set => SetProperty(ref _bookingsChart, value);
        }

        public PlotModel RevenueRoomsChart
        {
            get => _revenueRoomsChart;
            set => SetProperty(ref _revenueRoomsChart, value);
        }

        public PlotModel RevenueServicesChart
        {
            get => _revenueServicesChart;
            set => SetProperty(ref _revenueServicesChart, value);
        }

        // Коллекции
        public ObservableCollection<LegendItem> BookingsLegend { get; } = new ObservableCollection<LegendItem>();
        public ObservableCollection<LegendItem> RevenueRoomsLegend { get; } = new ObservableCollection<LegendItem>();
        public ObservableCollection<LegendItem> RevenueServicesLegend { get; } = new ObservableCollection<LegendItem>();

        // Команды
        public ICommand GenerateReportCommand { get; }
        public ICommand ExportToPdfCommand { get; }

        // Цвета для диаграмм
        private readonly OxyColor[] _chartColors = {
            OxyColor.FromRgb(52, 152, 219),
            OxyColor.FromRgb(46, 204, 113),
            OxyColor.FromRgb(155, 89, 182),
            OxyColor.FromRgb(241, 196, 15),
            OxyColor.FromRgb(230, 126, 34),
            OxyColor.FromRgb(231, 76, 60),
            OxyColor.FromRgb(149, 165, 166),
            OxyColor.FromRgb(22, 160, 133),
            OxyColor.FromRgb(142, 68, 173),
            OxyColor.FromRgb(243, 156, 18)
        };

        public ReportViewModel()
        {
            _reportService = new ReportService();

            // Инициализация свойств
            StartDate = DateTime.Now.AddDays(-30);
            EndDate = DateTime.Now;
            TotalRevenueText = "0 руб.";
            TotalBookingsText = "0";

            // Инициализация диаграмм
            BookingsChart = CreateEmptyPlotModel("Распределение бронирований");
            RevenueRoomsChart = CreateEmptyPlotModel("Выручка по типам номеров");
            RevenueServicesChart = CreateEmptyPlotModel("Выручка по услугам");

            // Инициализация команд
            GenerateReportCommand = new RelayCommand(GenerateReport);
            ExportToPdfCommand = new RelayCommand(ExportToPdf);
        }

        private PlotModel CreateEmptyPlotModel(string title)
        {
            return new PlotModel
            {
                Title = title,
                TitleFontSize = 16,
                TitleColor = OxyColors.DarkSlateGray,
                PlotAreaBorderColor = OxyColors.LightGray,
                PlotAreaBorderThickness = new OxyThickness(1)
            };
        }

        private void GenerateReport(object parameter)
        {
            try
            {
                if (StartDate == null || EndDate == null)
                {
                    MessageBox.Show("Выберите даты начала и конца периода", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (StartDate > EndDate)
                {
                    MessageBox.Show("Дата начала не может быть позже даты окончания", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Показать индикатор загрузки
                Application.Current.Dispatcher.Invoke(() =>
                {
                    Mouse.OverrideCursor = Cursors.Wait;
                });

                // Генерация отчета
                _currentReport = _reportService.GenerateReport(StartDate.Value, EndDate.Value);

                // Отладка данных
                DebugReportData(_currentReport);

                // Обновление UI в UI потоке
                Application.Current.Dispatcher.Invoke(() =>
                {
                    UpdateGeneralInfo();
                    UpdateBookingsChart();
                    UpdateRevenueRoomsChart();
                    UpdateRevenueServicesChart();

                    MessageBox.Show("Отчет успешно сгенерирован", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при генерации отчета: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                // Восстановить курсор
                Application.Current.Dispatcher.Invoke(() =>
                {
                    Mouse.OverrideCursor = null;
                });
            }
        }

        private void ExportToPdf(object parameter)
        {
            if (_currentReport == null)
            {
                MessageBox.Show("Сначала сгенерируйте отчет", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            try
            {
                var saveFileDialog = new SaveFileDialog
                {
                    Filter = "PDF files (*.pdf)|*.pdf|All files (*.*)|*.*",
                    FileName = $"Отчет_гостиница_{DateTime.Now:yyyyMMdd_HHmmss}.pdf",
                    Title = "Сохранить отчет PDF"
                };

                if (saveFileDialog.ShowDialog() == true)
                {
                    // Показать индикатор загрузки
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        Mouse.OverrideCursor = Cursors.Wait;
                    });

                    try
                    {
                        // Создаем изображения диаграмм
                        var bookingsChartImage = ExportChartToImage(BookingsChart);
                        var revenueRoomsChartImage = ExportChartToImage(RevenueRoomsChart);
                        var revenueServicesChartImage = ExportChartToImage(RevenueServicesChart);

                        // Экспорт в PDF
                        CreatePdfDocument(saveFileDialog.FileName,
                            bookingsChartImage,
                            revenueRoomsChartImage,
                            revenueServicesChartImage);

                        MessageBox.Show($"Отчет успешно сохранен в файл:\n{saveFileDialog.FileName}",
                            "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    finally
                    {
                        // Восстановить курсор
                        Application.Current.Dispatcher.Invoke(() =>
                        {
                            Mouse.OverrideCursor = null;
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при экспорте в PDF: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DebugReportData(ReportDataDTO report)
        {
            Debug.WriteLine("=== ОТЛАДКА ДАННЫХ ОТЧЕТА ===");
            Debug.WriteLine($"Общая выручка: {report.TotalRevenue:N0} руб.");
            Debug.WriteLine($"Всего бронирований: {report.TotalBookings}");

            if (report.RoomOccupancy != null)
            {
                Debug.WriteLine($"\nЗаполняемость: {report.RoomOccupancy.Count} записей");
                foreach (var item in report.RoomOccupancy)
                {
                    Debug.WriteLine($"  - {item.Category}: {item.BookingsCount} бронирований ({item.OccupancyRate:F1}%)");
                }
            }

            if (report.RoomRevenue != null)
            {
                Debug.WriteLine($"\nВыручка по номерам: {report.RoomRevenue.Count} записей");
                foreach (var item in report.RoomRevenue)
                {
                    Debug.WriteLine($"  - {item.Category}: {item.Amount:N0} руб. ({item.Percentage:F1}%)");
                }
            }

            if (report.ServiceRevenue != null)
            {
                Debug.WriteLine($"\nВыручка по услугам: {report.ServiceRevenue.Count} записей");
                foreach (var item in report.ServiceRevenue)
                {
                    Debug.WriteLine($"  - {item.Category}: {item.Amount:N0} руб. ({item.Percentage:F1}%)");
                }
            }
        }

        private void UpdateGeneralInfo()
        {
            if (_currentReport == null) return;

            TotalRevenueText = $"{_currentReport.TotalRevenue:N0} руб.";
            TotalBookingsText = _currentReport.TotalBookings.ToString();
        }

        private void UpdateBookingsChart()
        {
            if (_currentReport?.RoomOccupancy == null) return;

            var plotModel = new PlotModel
            {
                Title = $"Распределение завершенных бронирований по типам номеров",
                Subtitle = $"Период: {StartDate:dd.MM.yyyy} - {EndDate:dd.MM.yyyy}",
                TitleFontSize = 16,
                SubtitleFontSize = 12,
                TitleColor = OxyColors.DarkSlateGray,
                SubtitleColor = OxyColors.Gray,
                PlotAreaBorderColor = OxyColors.LightGray,
                PlotAreaBorderThickness = new OxyThickness(1)
            };

            var pieSeries = new PieSeries
            {
                StrokeThickness = 2,
                Stroke = OxyColors.White,
                InsideLabelFormat = "",
                OutsideLabelFormat = "{2:F1}%",
                StartAngle = 0,
                AngleSpan = 360,
                InnerDiameter = 0.4,
                FontSize = 11,
                ExplodedDistance = 0.1,
                TickHorizontalLength = 10,
                TickRadialLength = 5,
                TickDistance = 0.5,
                TextColor = OxyColors.Black
            };

            int totalBookings = _currentReport.RoomOccupancy.Sum(o => o.BookingsCount);

            if (totalBookings > 0)
            {
                var typesWithBookings = _currentReport.RoomOccupancy
                    .Where(o => o.BookingsCount > 0)
                    .OrderByDescending(o => o.BookingsCount)
                    .ToList();

                int colorIndex = 0;
                foreach (var occupancy in typesWithBookings)
                {
                    double percentage = (double)occupancy.BookingsCount / totalBookings * 100;

                    pieSeries.Slices.Add(new PieSlice(
                        $"{occupancy.Category} ({occupancy.BookingsCount})",
                        percentage)
                    {
                        Fill = _chartColors[colorIndex % _chartColors.Length]
                    });
                    colorIndex++;
                }
            }
            else
            {
                pieSeries.Slices.Add(new PieSlice("Нет завершенных бронирований", 100)
                {
                    Fill = OxyColors.LightGray
                });
            }

            plotModel.Series.Add(pieSeries);
            plotModel.Legends.Add(new OxyPlot.Legends.Legend { IsLegendVisible = false });

            BookingsChart = plotModel;
            UpdateBookingsLegend();
        }

        private void UpdateBookingsLegend()
        {
            if (_currentReport?.RoomOccupancy == null) return;

            BookingsLegend.Clear();

            int totalBookings = _currentReport.RoomOccupancy.Sum(o => o.BookingsCount);

            if (totalBookings > 0)
            {
                var typesWithBookings = _currentReport.RoomOccupancy
                    .Where(o => o.BookingsCount > 0)
                    .OrderByDescending(o => o.BookingsCount)
                    .ToList();

                int colorIndex = 0;
                foreach (var occupancy in typesWithBookings)
                {
                    double percentage = (double)occupancy.BookingsCount / totalBookings * 100;
                    var color = _chartColors[colorIndex % _chartColors.Length];
                    var brush = new SolidColorBrush(System.Windows.Media.Color.FromArgb(color.A, color.R, color.G, color.B));

                    BookingsLegend.Add(new LegendItem
                    {
                        Label = occupancy.Category,
                        SubLabel = $"{occupancy.BookingsCount} бронирований ({percentage:F1}%)",
                        Color = brush,
                        OccupancyRate = $"{occupancy.OccupancyRate:F1}%"
                    });
                    colorIndex++;

                    if (colorIndex >= 10) break;
                }
            }
            else
            {
                BookingsLegend.Add(new LegendItem
                {
                    Label = "Нет завершенных бронирований за выбранный период",
                    Color = new SolidColorBrush(System.Windows.Media.Colors.LightGray)
                });
            }
        }

        private void UpdateRevenueRoomsChart()
        {
            if (_currentReport?.RoomRevenue == null) return;

            var plotModel = new PlotModel
            {
                Title = $"Выручка по типам номеров",
                Subtitle = $"Период: {StartDate:dd.MM.yyyy} - {EndDate:dd.MM.yyyy}",
                TitleFontSize = 16,
                SubtitleFontSize = 12,
                TitleColor = OxyColors.DarkSlateGray,
                SubtitleColor = OxyColors.Gray,
                PlotAreaBorderColor = OxyColors.LightGray,
                PlotAreaBorderThickness = new OxyThickness(1),
                TextColor = OxyColors.Black
            };

            var pieSeries = new PieSeries
            {
                StrokeThickness = 2,
                Stroke = OxyColors.White,
                InsideLabelFormat = "",
                OutsideLabelFormat = "{2:F1}%",
                StartAngle = 0,
                AngleSpan = 360,
                InnerDiameter = 0.4,
                FontSize = 11,
                ExplodedDistance = 0.1,
                TickHorizontalLength = 10,
                TickRadialLength = 5,
                TickDistance = 0.5,
                TextColor = OxyColors.Black
            };

            decimal totalRevenue = _currentReport.RoomRevenue.Sum(r => r.Amount);

            if (totalRevenue > 0)
            {
                int colorIndex = 0;
                foreach (var revenue in _currentReport.RoomRevenue.Where(r => r.Amount > 0))
                {
                    double percentage = (double)revenue.Amount / (double)totalRevenue * 100;

                    pieSeries.Slices.Add(new PieSlice(
                        $"{revenue.Category}",
                        percentage)
                    {
                        Fill = _chartColors[colorIndex % _chartColors.Length]
                    });
                    colorIndex++;
                }
            }
            else
            {
                pieSeries.Slices.Add(new PieSlice("Нет данных о выручке", 100)
                {
                    Fill = OxyColors.LightGray
                });
            }

            plotModel.Series.Add(pieSeries);
            plotModel.Legends.Add(new OxyPlot.Legends.Legend { IsLegendVisible = false });

            RevenueRoomsChart = plotModel;
            UpdateRevenueRoomsLegend();
        }

        private void UpdateRevenueRoomsLegend()
        {
            if (_currentReport?.RoomRevenue == null) return;

            RevenueRoomsLegend.Clear();

            decimal totalRevenue = _currentReport.RoomRevenue.Sum(r => r.Amount);

            if (totalRevenue > 0)
            {
                int colorIndex = 0;
                foreach (var revenue in _currentReport.RoomRevenue.Where(r => r.Amount > 0))
                {
                    double percentage = (double)revenue.Amount / (double)totalRevenue * 100;
                    var color = _chartColors[colorIndex % _chartColors.Length];
                    var brush = new SolidColorBrush(System.Windows.Media.Color.FromArgb(color.A, color.R, color.G, color.B));

                    RevenueRoomsLegend.Add(new LegendItem
                    {
                        Label = revenue.Category,
                        SubLabel = $"{revenue.Amount:N0} руб. ({percentage:F1}%)",
                        Color = brush
                    });
                    colorIndex++;

                    if (colorIndex >= 10) break;
                }
            }
            else
            {
                RevenueRoomsLegend.Add(new LegendItem
                {
                    Label = "Нет данных о выручке по типам номеров",
                    Color = new SolidColorBrush(System.Windows.Media.Colors.LightGray)
                });
            }
        }

        private void UpdateRevenueServicesChart()
        {
            if (_currentReport?.ServiceRevenue == null) return;

            var plotModel = new PlotModel
            {
                Title = $"Выручка по дополнительным услугам",
                Subtitle = $"Период: {StartDate:dd.MM.yyyy} - {EndDate:dd.MM.yyyy}",
                TitleFontSize = 16,
                SubtitleFontSize = 12,
                TitleColor = OxyColors.DarkSlateGray,
                SubtitleColor = OxyColors.Gray,
                PlotAreaBorderColor = OxyColors.LightGray,
                PlotAreaBorderThickness = new OxyThickness(1),
                TextColor = OxyColors.Black
            };

            var pieSeries = new PieSeries
            {
                StrokeThickness = 2,
                Stroke = OxyColors.White,
                InsideLabelFormat = "",
                OutsideLabelFormat = "{2:F1}%",
                StartAngle = 0,
                AngleSpan = 360,
                InnerDiameter = 0.4,
                FontSize = 11,
                ExplodedDistance = 0.1,
                TickHorizontalLength = 10,
                TickRadialLength = 5,
                TickDistance = 0.5,
                TextColor = OxyColors.Black
            };

            decimal totalRevenue = _currentReport.ServiceRevenue.Sum(r => r.Amount);

            if (totalRevenue > 0)
            {
                int colorIndex = 0;
                foreach (var revenue in _currentReport.ServiceRevenue.Where(r => r.Amount > 0))
                {
                    double percentage = (double)revenue.Amount / (double)totalRevenue * 100;

                    pieSeries.Slices.Add(new PieSlice(
                        $"{revenue.Category}",
                        percentage)
                    {
                        Fill = _chartColors[colorIndex % _chartColors.Length]
                    });
                    colorIndex++;
                }
            }
            else
            {
                pieSeries.Slices.Add(new PieSlice("Нет данных о выручке от услуг", 100)
                {
                    Fill = OxyColors.LightGray
                });
            }

            plotModel.Series.Add(pieSeries);
            plotModel.Legends.Add(new OxyPlot.Legends.Legend { IsLegendVisible = false });

            RevenueServicesChart = plotModel;
            UpdateRevenueServicesLegend();
        }

        private void UpdateRevenueServicesLegend()
        {
            if (_currentReport?.ServiceRevenue == null) return;

            RevenueServicesLegend.Clear();

            decimal totalRevenue = _currentReport.ServiceRevenue.Sum(r => r.Amount);

            if (totalRevenue > 0)
            {
                int colorIndex = 0;
                foreach (var revenue in _currentReport.ServiceRevenue.Where(r => r.Amount > 0))
                {
                    double percentage = (double)revenue.Amount / (double)totalRevenue * 100;
                    var color = _chartColors[colorIndex % _chartColors.Length];
                    var brush = new SolidColorBrush(System.Windows.Media.Color.FromArgb(color.A, color.R, color.G, color.B));

                    RevenueServicesLegend.Add(new LegendItem
                    {
                        Label = revenue.Category,
                        SubLabel = $"{revenue.Amount:N0} руб. ({percentage:F1}%)",
                        Color = brush
                    });
                    colorIndex++;

                    if (colorIndex >= 10) break;
                }
            }
            else
            {
                RevenueServicesLegend.Add(new LegendItem
                {
                    Label = "Нет данных о выручке от услуг",
                    Color = new SolidColorBrush(System.Windows.Media.Colors.LightGray)
                });
            }
        }

        private byte[] ExportChartToImage(PlotModel plotModel)
        {
            try
            {
                if (plotModel == null) return null;

                plotModel.Background = OxyColors.White;

                var pngExporter = new PngExporter
                {
                    Width = 600,
                    Height = 400
                };

                using (var stream = new MemoryStream())
                {
                    pngExporter.Export(plotModel, stream);
                    return stream.ToArray();
                }
            }
            catch (Exception)
            {
                return null;
            }
        }

        private void CreatePdfDocument(string filePath, byte[] bookingsChartImage, byte[] revenueRoomsChartImage, byte[] revenueServicesChartImage)
        {
            string fontPath = @"C:\Windows\Fonts\times.ttf";
            if (!File.Exists(fontPath))
            {
                fontPath = @"C:\Windows\Fonts\arial.ttf";
            }

            BaseFont baseFont = File.Exists(fontPath)
                ? BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED)
                : BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1250, BaseFont.EMBEDDED);

            using (FileStream fs = new FileStream(filePath, FileMode.Create))
            {
                Document document = new Document(PageSize.A4);
                PdfWriter writer = PdfWriter.GetInstance(document, fs);

                document.Open();

                Font titleFont = new Font(baseFont, 16, Font.BOLD);
                Font headerFont = new Font(baseFont, 14, Font.BOLD);
                Font normalFont = new Font(baseFont, 10);
                Font boldFont = new Font(baseFont, 10, Font.BOLD);
                Font smallFont = new Font(baseFont, 8, Font.ITALIC);

                // Заголовок отчета
                document.Add(new Paragraph("ОТЧЕТ ПО ГОСТИНИЦЕ", titleFont));
                document.Add(new Paragraph($"Период: {StartDate:dd.MM.yyyy} - {EndDate:dd.MM.yyyy}", normalFont));
                document.Add(new Paragraph($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm:ss}", normalFont));
                document.Add(Chunk.NEWLINE);

                // Общая статистика
                document.Add(new Paragraph("ОБЩАЯ СТАТИСТИКА", headerFont));
                document.Add(Chunk.NEWLINE);

                PdfPTable table1 = new PdfPTable(2);
                table1.WidthPercentage = 50;

                table1.AddCell(CreatePdfCell("Выручка:", boldFont));
                table1.AddCell(CreatePdfCell($"{_currentReport.TotalRevenue:N0} руб.", normalFont));

                table1.AddCell(CreatePdfCell("Бронирования:", boldFont));
                table1.AddCell(CreatePdfCell(_currentReport.TotalBookings.ToString(), normalFont));

                document.Add(table1);
                document.Add(Chunk.NEWLINE);

                // Распределение бронирований
                if (_currentReport.RoomOccupancy != null && _currentReport.RoomOccupancy.Any())
                {
                    document.Add(new Paragraph("РАСПРЕДЕЛЕНИЕ БРОНИРОВАНИЙ ПО ТИПАМ НОМЕРОВ", headerFont));
                    document.Add(new Paragraph($"Период: {StartDate:dd.MM.yyyy} - {EndDate:dd.MM.yyyy}", smallFont));
                    document.Add(Chunk.NEWLINE);

                    PdfPTable table2 = new PdfPTable(3);
                    table2.WidthPercentage = 100;
                    table2.SetWidths(new float[] { 3, 1, 1.5f });

                    table2.AddCell(CreatePdfCell("Тип номера", boldFont));
                    table2.AddCell(CreatePdfCell("Кол-во", boldFont));
                    table2.AddCell(CreatePdfCell("Заполняемость", boldFont));

                    foreach (var item in _currentReport.RoomOccupancy.Where(o => o.BookingsCount > 0))
                    {
                        table2.AddCell(CreatePdfCell(item.Category ?? "", normalFont));
                        table2.AddCell(CreatePdfCell(item.BookingsCount.ToString(), normalFont));
                        table2.AddCell(CreatePdfCell($"{item.OccupancyRate:F1}%", normalFont));
                    }

                    int totalBookings = _currentReport.RoomOccupancy.Sum(o => o.BookingsCount);
                    table2.AddCell(CreatePdfCell("ИТОГО:", boldFont));
                    table2.AddCell(CreatePdfCell(totalBookings.ToString(), boldFont));
                    table2.AddCell(CreatePdfCell("100%", boldFont));

                    document.Add(table2);
                    document.Add(Chunk.NEWLINE);

                    // Диаграмма
                    if (bookingsChartImage != null)
                    {
                        try
                        {
                            iTextSharp.text.Image chartImage = iTextSharp.text.Image.GetInstance(bookingsChartImage);
                            if (chartImage.Width > 500) chartImage.ScaleToFit(500, 350);
                            chartImage.Alignment = Element.ALIGN_CENTER;
                            document.Add(chartImage);
                        }
                        catch { }
                    }

                    document.NewPage();
                }

                // Выручка по типам номеров
                if (_currentReport.RoomRevenue != null && _currentReport.RoomRevenue.Any(r => r.Amount > 0))
                {
                    document.Add(new Paragraph("ВЫРУЧКА ПО ТИПАМ НОМЕРОВ", headerFont));
                    document.Add(new Paragraph($"Период: {StartDate:dd.MM.yyyy} - {EndDate:dd.MM.yyyy}", smallFont));
                    document.Add(Chunk.NEWLINE);

                    PdfPTable table3 = new PdfPTable(3);
                    table3.WidthPercentage = 100;
                    table3.SetWidths(new float[] { 3, 2, 1 });

                    table3.AddCell(CreatePdfCell("Тип номера", boldFont));
                    table3.AddCell(CreatePdfCell("Выручка, руб.", boldFont));
                    table3.AddCell(CreatePdfCell("Доля, %", boldFont));

                    decimal totalRoomRevenue = _currentReport.RoomRevenue.Sum(r => r.Amount);

                    foreach (var item in _currentReport.RoomRevenue.Where(r => r.Amount > 0))
                    {
                        table3.AddCell(CreatePdfCell(item.Category ?? "", normalFont));
                        table3.AddCell(CreatePdfCell($"{item.Amount:N0}", normalFont));
                        table3.AddCell(CreatePdfCell($"{item.Percentage:F1}", normalFont));
                    }

                    table3.AddCell(CreatePdfCell("ИТОГО:", boldFont));
                    table3.AddCell(CreatePdfCell($"{totalRoomRevenue:N0}", boldFont));
                    table3.AddCell(CreatePdfCell("100,0%", boldFont));

                    document.Add(table3);
                    document.Add(Chunk.NEWLINE);

                    // Диаграмма
                    if (revenueRoomsChartImage != null)
                    {
                        try
                        {
                            iTextSharp.text.Image chartImage = iTextSharp.text.Image.GetInstance(revenueRoomsChartImage);
                            if (chartImage.Width > 500) chartImage.ScaleToFit(500, 350);
                            chartImage.Alignment = Element.ALIGN_CENTER;
                            document.Add(chartImage);
                        }
                        catch { }
                    }

                    document.NewPage();
                }

                // Выручка по услугам
                if (_currentReport.ServiceRevenue != null && _currentReport.ServiceRevenue.Any(r => r.Amount > 0))
                {
                    document.Add(new Paragraph("ВЫРУЧКА ПО ДОПОЛНИТЕЛЬНЫМ УСЛУГАМ", headerFont));
                    document.Add(new Paragraph($"Период: {StartDate:dd.MM.yyyy} - {EndDate:dd.MM.yyyy}", smallFont));
                    document.Add(Chunk.NEWLINE);

                    PdfPTable table4 = new PdfPTable(3);
                    table4.WidthPercentage = 100;
                    table4.SetWidths(new float[] { 3, 2, 1 });

                    table4.AddCell(CreatePdfCell("Услуга", boldFont));
                    table4.AddCell(CreatePdfCell("Выручка, руб.", boldFont));
                    table4.AddCell(CreatePdfCell("Доля, %", boldFont));

                    decimal totalServiceRevenue = _currentReport.ServiceRevenue.Sum(r => r.Amount);

                    foreach (var item in _currentReport.ServiceRevenue.Where(r => r.Amount > 0))
                    {
                        table4.AddCell(CreatePdfCell(item.Category ?? "", normalFont));
                        table4.AddCell(CreatePdfCell($"{item.Amount:N0}", normalFont));
                        table4.AddCell(CreatePdfCell($"{item.Percentage:F1}", normalFont));
                    }

                    table4.AddCell(CreatePdfCell("ИТОГО:", boldFont));
                    table4.AddCell(CreatePdfCell($"{totalServiceRevenue:N0}", boldFont));
                    table4.AddCell(CreatePdfCell("100,0%", boldFont));

                    document.Add(table4);
                    document.Add(Chunk.NEWLINE);

                    // Диаграмма
                    if (revenueServicesChartImage != null)
                    {
                        try
                        {
                            iTextSharp.text.Image chartImage = iTextSharp.text.Image.GetInstance(revenueServicesChartImage);
                            if (chartImage.Width > 500) chartImage.ScaleToFit(500, 350);
                            chartImage.Alignment = Element.ALIGN_CENTER;
                            document.Add(chartImage);
                        }
                        catch { }
                    }
                }

                // Подвал
                document.Add(Chunk.NEWLINE);
                document.Add(Chunk.NEWLINE);
                document.Add(new Paragraph("Отчет сгенерирован автоматически системой управления гостиницей", smallFont));
                document.Add(new Paragraph($"Дата и время формирования: {DateTime.Now:dd.MM.yyyy HH:mm:ss}", smallFont));

                document.Close();
            }
        }

        private PdfPCell CreatePdfCell(string text, Font font)
        {
            return new PdfPCell(new Phrase(text, font))
            {
                Padding = 5,
                PaddingBottom = 7,
                BorderWidth = 0.5f,
                BorderColor = BaseColor.GRAY
            };
        }

        // Метод для уведомления об изменениях свойств
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
        {
            if (Equals(field, value)) return false;
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }
    }
    public class LegendItem
    {
        public string Label { get; set; }
        public string SubLabel { get; set; }
        public Brush Color { get; set; }
        public string OccupancyRate { get; set; }
    }
}