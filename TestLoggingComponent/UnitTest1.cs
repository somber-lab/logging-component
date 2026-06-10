using LoggingComponent;
using Microsoft.VisualStudio.TestPlatform.Utilities.Helpers;
using System.IO;

namespace TestLoggingComponent
{
    public class Tests
    {
        private FileHelper fileHelper;

        string path = "logs";
        string logFileName = $"log_{DateTime.Now:yyyy-MM-dd}.txt";

        string fullLogFile;

        LoggerService logging;

        [SetUp]
        public void Setup()
        {
            fileHelper = new FileHelper();
            fullLogFile = Path.Combine(path, logFileName);

            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }

            if (File.Exists(fullLogFile))
            {
                File.Delete(fullLogFile);
            }

            logging = new(path);

        }

        [Test]
        public void WriteLogEntry()
        {
            logging.Log("Test");
            bool resultado = File.Exists(fullLogFile);
            Assert.IsTrue(resultado);
        }
    }
}