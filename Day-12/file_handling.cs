
using System;
using System.IO;
using System.Reflection.Metadata;

class Nithees
{
    static string folderPath = Directory.GetCurrentDirectory();
    static string filePath = Path.Combine(folderPath, "Isha");

    public static void Main(string[] args)
    {
        try
        {
            // Create directory
            Directory.CreateDirectory(filePath);
            Console.WriteLine("Folder created");

            // Create file inside folder
            string file = Path.Combine(filePath, "sample.txt");

            // Write into file
            Console.WriteLine("Enter the content:");
            string content = Console.ReadLine();

            File.WriteAllText(file, content);
            Console.WriteLine("File written successfully");

            // Read from file
            string read = File.ReadAllText(file);

            Console.WriteLine("File Content:");
            Console.WriteLine(read);

            // Get all files
            string[] files = Directory.GetFiles(filePath);

            Console.WriteLine("Files in folder:");
            foreach (string f in files)
            {
                Console.WriteLine(f);
            }
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine("Access denied");
        }
        catch (IOException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
        finally
        {
            Console.WriteLine("Program completed");
        }
    }
}
