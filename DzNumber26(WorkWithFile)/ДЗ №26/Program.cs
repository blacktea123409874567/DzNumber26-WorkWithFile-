class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("save copy file");

        Console.Write("write path to file: ");
        string sourcePath = Console.ReadLine();

        if (!File.Exists(sourcePath))
        {
            Console.WriteLine("Error file not exist.");
            Log("error file not exist.", sourcePath, null);
            return;
        }

        Console.Write("enter path to copy: ");
        string destinationPath = Console.ReadLine();

        if (File.Exists(destinationPath))
        {
            Console.Write($"file '{destinationPath}'already yet. rewrite? (Y/N): ");
            string response = Console.ReadLine();

            if (response?.ToUpper() != "Y")
            {
                Console.WriteLine("copy canceled user.");
                Log("copy canceled user.", sourcePath, destinationPath);
                return;
            }
        }

        try
        {
            File.Copy(sourcePath, destinationPath, true);
            Console.WriteLine($"file successfully copy '{sourcePath}' in '{destinationPath}'.");
            Log("file successfully copy.", sourcePath, destinationPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error while copying: {ex.Message}");
            Log($"error: {ex.Message}", sourcePath, destinationPath);
        }
    }

    static void Log(string message, string source, string destination)
    {
        string logMessage = $"{DateTime.Now}: {message}. sourse file: '{source}', file destination: '{destination}'";

        Console.WriteLine(logMessage);

        try
        {
            File.AppendAllText("copy_log.txt", logMessage + Environment.NewLine);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error while log: {ex.Message}");
        }
    }
}