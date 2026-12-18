using static System.Environment;

namespace Automobily.Data;

public class AutomobilyDbContextLogger
{
    public static void WriteLine(string message)
    {
        string folder = Path.Combine(GetFolderPath(SpecialFolder.DesktopDirectory), "logs");

        if (!Directory.Exists(folder))
        {
            Directory.CreateDirectory(folder);
        }

        string dateTimeStamp = DateTime.Now.ToString("yyyyMMdddd_HHmmss");

        string path = Path.Combine(folder, $"automobilylog-{dateTimeStamp}.txt");

        StreamWriter textFile = File.AppendText(path);
        textFile.WriteLine(message);
        textFile.Close();

    }
}



