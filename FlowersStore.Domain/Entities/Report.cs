using FlowersStore.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowersStore.Domain.Entities
{
    public class Report : BaseEntity
    {
        public string ReportName { get; set; }
        public string ReportNumber { get; set; }
        public ReportType ReportType { get; set; }
        public DateTime DateFrom { get; set; }
        public DateTime DateTo { get; set; }
        public int CreatedByUserId { get; set; }
        public virtual User CreatedByUser { get; set; }
        public DateTime GeneratedAt { get; set; }
        public string FilePath { get; set; }
        public byte[] FileData { get; set; }
        public string FileFormat { get; set; }
        public string Parameters { get; set; }
        public string Summary { get; set; }
        public Report()
        {
            GeneratedAt = DateTime.Now;
        }
    }
}
