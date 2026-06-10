namespace LoggingComponent
{
    public class LoggerService: ILoggerService
    {
        private string logDirectory;

        public LoggerService(string logDirectory)
        {
            this.logDirectory = logDirectory;
        }

        public void Log(string message)
        {
            try
            {
                string logFileName = $"log_{DateTime.Now:yyyy-MM-dd}.txt";
                string logFilePath = Path.Combine(logDirectory, logFileName);
                Console.WriteLine(logFilePath);

                // Abre o crea el archivo de registro
                using (StreamWriter writer = File.AppendText(logFilePath))
                {
                    writer.WriteLine($"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}");
                }
            }
            catch (Exception ex)
            {
                // Maneja cualquier excepción que pueda ocurrir al escribir en el archivo de registro
                Console.WriteLine($"Error al escribir en el archivo de registro: {ex.Message}");
            }
        }

    }
}
