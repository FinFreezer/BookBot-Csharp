namespace BookBot.Util
{
    public static class FileUtil
    {
        public static string ReadFile(string path)
        {
            string content = "";
            try
            {
                if (!File.Exists(path))
                {
                    Console.WriteLine($"Error: File not found at {Path.GetFullPath(path)}");
                    return content;
                }
                content = File.ReadAllText(path);
                return content;
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Error: You do not have permission to access this file.");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"I/O Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error: {ex.Message}");
            }
            return content;
        }
    }
}
