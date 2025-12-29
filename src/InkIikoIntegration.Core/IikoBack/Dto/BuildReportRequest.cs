using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace InkIikoIntegration.Core.IikoBack.Dto
{
    [Serializable]
    public class BuildReportRequest
    {
        [XmlElement("entities-version")]
        public string EntitiesVersion { get; set; }

        [XmlElement("client-type")]
        public string ClientType { get; set; }

        [XmlElement("enable-warnings")]
        public bool EnableWarnings { get; set; }

        [XmlElement("request-watchdog-check-results")]
        public bool RequestWatchdogCheckResults { get; set; }

        [XmlElement("use-raw-entities")]
        public bool UseRawEntities { get; set; }

        [XmlElement("olapReportType")]
        public string OlapReportType { get; set; }

        [XmlElement(ElementName = "groupByRowFields")]
        public GroupByRowField GroupByRowField { get; set; }

        [XmlElement(ElementName = "groupByColFields")]
        public GroupByRowField GroupByColFields { get; set; }

        [XmlElement(ElementName = "aggregateFields")]
        public GroupByRowField AggregateFields { get; set; }

        [XmlElement("filters")]
        public Filters Filters { get; set; }


        public static BuildReportRequest CreateRequest(DateTime from, DateTime to)
        {
            BuildReportRequest request = new BuildReportRequest();
            request.ClientType = "BACK";
            request.OlapReportType = "SALES";


            request.GroupByRowField = new GroupByRowField();
            request.GroupByRowField.Cls = "java.util.ArrayList";
            request.GroupByRowField.Items.Add("JurName");
            request.GroupByRowField.Items.Add("Department.Code");
            request.GroupByRowField.Items.Add("Order.Uid");
            request.GroupByRowField.Items.Add("Order.Id");
            request.GroupByRowField.Items.Add("Department.Code");
            request.GroupByRowField.Items.Add("CloseTime");
            request.GroupByRowField.Items.Add("RestaurantSection");
            request.GroupByRowField.Items.Add("OrderNum");
            request.GroupByRowField.Items.Add("SessionNum");
            request.GroupByRowField.Items.Add("CardOwner");
            request.GroupByRowField.Items.Add("PayTypes");
            request.GroupByRowField.Items.Add("OrderDiscount.Type");
            request.GroupByRowField.Items.Add("Delivery.CustomerName");
            request.GroupByRowField.Items.Add("Delivery.CustomerCardNumber");
            request.GroupByRowField.Items.Add("CardNumber");
            request.GroupByRowField.Items.Add("Bonus.CardNumber");
            request.GroupByRowField.Items.Add("FiscalChequeNumber");
            request.GroupByRowField.Items.Add("DishCategory");
            request.GroupByRowField.Items.Add("Delivery.CustomerPhone");
            request.GroupByRowField.Items.Add("Delivery.CustomerCardType");


            request.GroupByRowField.Items.Add("CashRegisterName");
            request.GroupByRowField.Items.Add("CashRegisterName.Number");



            request.GroupByRowField.Items.Add("Counteragent.Name");


            request.GroupByColFields = new GroupByRowField();
            request.GroupByColFields.Cls = "java.util.ArrayList";

            request.AggregateFields = new GroupByRowField();
            request.AggregateFields.Cls = "java.util.ArrayList";
            request.AggregateFields.Items.Add("DishSumInt");

            request.Filters = new Filters();

            request.Filters.Items.Add("SessionID.OperDay");
            DateFilter dateFilter = new DateFilter();
            dateFilter.IncludeLow = true;
            dateFilter.IncludeHigh = false;
            dateFilter.PeriodType = "CUSTOM";
            dateFilter.From = new DateElement();
            dateFilter.From.Cls = "java.util.Date";

            string dateFrom = $"{from:yyyy}-{from:MM}-{from:dd}T00:00:00.000+07:00";
            string dateTo = $"{to:yyyy}-{to:MM}-{to:dd}T00:00:00.000+07:00";

            dateFilter.From.Value = dateFrom;
            dateFilter.To = new DateElement();
            dateFilter.To.Cls = "java.util.Date";
            dateFilter.To.Value = dateTo;
            dateFilter.Cls = "FilterDateRangeCriteria";
            request.Filters.Items.Add(dateFilter);


            request.Filters.Items.Add("DeletedWithWriteoff");

            DateFilter includeValue = new DateFilter() { Cls = "FilterIncludeValuesCriteria" };
            includeValue.Values = new List<object>();
            includeValue.Values.Add(new DateElement() { Cls = "DishDeletionStatus", Value = "NOT_DELETED" });
            request.Filters.Items.Add(includeValue);

            request.Filters.Items.Add("OrderDeleted");
            DateFilter includeValue0 = new DateFilter() { Cls = "FilterIncludeValuesCriteria" };
            includeValue0.Values = new List<object>();
            includeValue0.Values.Add(new DateElement() { Cls = "OrderDeletionStatus", Value = "NOT_DELETED" });
            request.Filters.Items.Add(includeValue0);


            request.Filters.Items.Add("PayTypes");

            DateFilter includeValue1 = new DateFilter() { Cls = "FilterIncludeValuesCriteria" };
            includeValue1.Values = new List<object>();
            includeValue1.Values.Add(new DateElement() { Cls = "java.lang.String", Value = "ИНК_Дотация" });
            request.Filters.Items.Add(includeValue1);


            return request;
        }
    }
}
