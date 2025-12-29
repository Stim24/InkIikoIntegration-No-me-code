using System;
using System.Configuration;


namespace InkIikoIntegration.Core.Configuration
{
    public class LoadPointConfigurationElementBase : ConfigurationElement
    {
        public const string TimerProperty = "time";
        public const string CompleteProperty = "complete";
        public const string CompleteDateTimeProperty = "complete-date-time";
        public const string BusyProperty = "busy";

        [ConfigurationProperty(TimerProperty, IsRequired = true)]
        public TimeSpan Time
        {
            get { return (TimeSpan)this[TimerProperty]; }
            set { this[TimerProperty] = value; }
        }

        [ConfigurationProperty(CompleteProperty, IsRequired = false)]
        public bool Complete
        {
            get { return (bool)this[CompleteProperty]; }
            set { this[CompleteProperty] = value; }
        }

        [ConfigurationProperty(CompleteDateTimeProperty, IsRequired = false)]
        public DateTime? CompleteDateTime
        {
            get { return (DateTime?)this[CompleteDateTimeProperty]; }
            set { this[CompleteDateTimeProperty] = value; }
        }

        [ConfigurationProperty(BusyProperty, IsRequired = false)]
        public bool Busy
        {
            get { return (bool)this[BusyProperty]; }
            set { this[BusyProperty] = value; }
        }
    }
}
