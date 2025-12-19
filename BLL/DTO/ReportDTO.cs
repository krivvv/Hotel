// ReportDataDTO.cs
using System.Collections.Generic;
using System;

namespace BLL.DTO
{
    public class ReportDataDTO
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime GeneratedDate { get; set; }

        // Заполняемость по типам номеров
        public List<OccupancyData> RoomOccupancy { get; set; }

        // Выручка по типам номеров
        public List<RevenueData> RoomRevenue { get; set; }

        // Выручка по услугам
        public List<RevenueData> ServiceRevenue { get; set; }

        // Статистика популярности номеров
        public List<PopularityData> RoomPopularity { get; set; }

        // Статистика популярности услуг
        public List<PopularityData> ServicePopularity { get; set; }

        // Общая статистика
        public decimal TotalRevenue { get; set; }
        public int TotalBookings { get; set; }
        public decimal AverageOccupancyRate { get; set; }

        public ReportDataDTO()
        {
            RoomOccupancy = new List<OccupancyData>();
            RoomRevenue = new List<RevenueData>();
            ServiceRevenue = new List<RevenueData>();
            RoomPopularity = new List<PopularityData>();
            ServicePopularity = new List<PopularityData>();
        }
    }

    public class OccupancyData
    {
        public string Category { get; set; }
        public decimal OccupancyRate { get; set; } // в процентах
        public int BookingsCount { get; set; }
    }

    public class RevenueData
    {
        public string Category { get; set; }
        public decimal Amount { get; set; }
        public decimal Percentage { get; set; }
    }

    public class PopularityData
    {
        public string Name { get; set; }
        public int UsageCount { get; set; }
        public decimal Revenue { get; set; }
    }
}