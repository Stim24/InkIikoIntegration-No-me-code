using CommandLine;

namespace InkIikoIntegration.Service
{
    public class Options
    {
        [Option('c', "console", Required = false, HelpText = "Запуск в режиме консольного приложения")]
        public bool Console { get; set; }
    }
}
