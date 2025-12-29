using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InkIikoIntegration.Core.IikoBack.Dto
{
    public class ReportRow
    {
        public string ShiftNumber { get; set; }
        public string OrganizationName { get; set; }
        public string UnitName { get; set; }
        public string CustomerName { get; set; }
        public string CustomerCard { get; set; }
        public string CustomerPhone { get; set; }
        public string FiscalChequeNumber { get; set; }
        public string OrderNumber { get; set; }
        public decimal Sum { get; set; }
        public string CashRegisterName { get; set; }
        public string CashRegisterNumber { get; set; }
        public DateTime CloseTime { get; set; }
        public string DishCategory { get; set; }

        public string PayTypes { get; set; }
        public string DiscountType { get; set; }
    }
}
