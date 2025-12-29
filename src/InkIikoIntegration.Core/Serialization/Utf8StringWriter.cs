using System.IO;
using System.Text;

namespace InkIikoIntegration.Core.Serialization
{
    public class Utf8StringWriter : StringWriter
    {
        public override Encoding Encoding => Encoding.UTF8;
    }
}
