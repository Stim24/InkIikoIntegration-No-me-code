using System;
using System.Collections.Generic;

using System.Xml.Serialization;

namespace InkIikoIntegration.Core.Xml
{
    [Serializable()]
    [XmlType(AnonymousType = true, Namespace = "http://irkutsk.irkoil.ru/xml/TS")]
    [XmlRoot(ElementName = "Файл", Namespace = "http://irkutsk.irkoil.ru/xml/TS",
        IsNullable = false)]
    public class XmlCustomerFile
    {
        [XmlAttribute("ИдФайл")]
        public string Code { get; set; }

        [XmlArray("Сотрудники")]
        [XmlArrayItem("Сотрудник")]
        public List<Employee> Employees { get; set; }
        
        [XmlIgnore]
        public string FilePath { get; set; }
        [XmlIgnore]
        public string TmpFilePath { get; set; }
        

        public class Employee
        {
            [XmlElement("Код")] 
            public string Code { get; set; }

            [XmlElement("Фамилия")] 
            public string LastName { get; set; }

            [XmlElement("Имя")] 
            public string Name { get; set; }

            [XmlElement("Отчество")] 
            public string MiddleName { get; set; }

            [XmlElement("НомерПропуска")] 
            public string PassNumber { get; set; }

            [XmlElement("УИДСотрудника")] 
            public string EmployeeUid { get; set; }

            [XmlElement("ДатаУвольнения")] 
            public DateTime DismissDate { get; set; }

            [XmlElement("ОГРН")] 
            public string Ogrn { get; set; }

            [XmlElement("УИДФизЛица")] 
            public string CustomerUid { get; set; }


            public override string ToString()
            {
                return $"Информация о госте =>{System.Environment.NewLine}" +
                       $"Код:{Code.Trim()}{System.Environment.NewLine}" +
                       $"Фамилия:{LastName}{System.Environment.NewLine}" +
                       $"Имя:{Name}{System.Environment.NewLine}" +
                       $"Отчество:{MiddleName}{System.Environment.NewLine}" +
                       $"НомерПропуска:{PassNumber}{System.Environment.NewLine}" +
                       $"УИДСотрудника:{EmployeeUid}{System.Environment.NewLine}" +
                       $"ДатаУвольнения:{DismissDate}{System.Environment.NewLine}" +
                       $"ОГРН:{Ogrn}{System.Environment.NewLine}" +
                       $"УИДФизЛица:{CustomerUid}{System.Environment.NewLine}";

            }
        }
    }


}
