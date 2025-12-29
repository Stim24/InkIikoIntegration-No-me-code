using System;
using System.IO;

using System.Xml.Serialization;
using System.Xml;

namespace InkIikoIntegration.Core.Serialization
{
    public class SerializerImpl : ISerializer
    {
        private readonly SerializationType _serializationType;

        public SerializerImpl(SerializationType serializationType)
        {
            _serializationType = serializationType;
        }

        public string Serialize<TObject>(TObject @object)
        {
            XmlSerializer xmlSerializer = new XmlSerializer(@object.GetType());
            var xns = new XmlSerializerNamespaces();
            xns.Add(string.Empty, string.Empty);

            using (StringWriter textWriter = new Utf8StringWriter())
            {
                xmlSerializer.Serialize(textWriter, @object, xns);
                return textWriter.ToString();
            }
        }

        public TObject Deserialize<TObject>(string @string)
        {
            TObject result = default(TObject);

            switch (_serializationType)
            {
                case SerializationType.Xml:
                    var serializer = new XmlSerializer(typeof(TObject));
                    using (XmlReader reader = XmlReader.Create(new StringReader(@string)))
                    {
                        result = (TObject)serializer.Deserialize(reader);
                    }
                    break;
                case SerializationType.Json:
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            return result;
        }
    }
}
