using System.IO.Compression;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("🔧 Starting Publish Folder Zipping Tool...");

        string solutionPath = Directory.GetCurrentDirectory();
        Console.WriteLine($"📂 Current solution folder: {solutionPath}");

        // Accept publish path as command-line argument or use default
        string publishPath;
        if (args.Length > 0 && !string.IsNullOrWhiteSpace(args[0]))
        {
            publishPath = args[0];
            Console.WriteLine($"📦 Using custom publish folder: {publishPath}");
        }
        else
        {
            publishPath = Path.Combine(solutionPath, "Server", "bin", "Release", "net8.0", "publish");
            Console.WriteLine($"📦 Using default publish folder: {publishPath}");
        }

        if (!Directory.Exists(publishPath))
        {
            Console.WriteLine("❌ ERROR: Publish folder not found.");
            return;
        }

        // Step 1: Delete unwanted files
        Console.WriteLine("🧹 Removing unwanted files...");
        string[] filesToDelete = { "appsettings.json", "web.config" };
        foreach (var file in filesToDelete)
        {
            string fullPath = Path.Combine(publishPath, file);
            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
                Console.WriteLine($"🗑️ Deleted: {file}");
            }
            else
            {
                Console.WriteLine($"⚠️ Not found (skipped): {file}");
            }
        }

        // Step 2: Prepare temporary directory
        Console.WriteLine("🗂️ Preparing temporary directory...");
        string tempRoot = Path.Combine(solutionPath, "temp_zip");
        string tempPublishDir = Path.Combine(tempRoot, "publish");

        if (Directory.Exists(tempRoot))
        {
            Console.WriteLine("♻️ Cleaning up old temp folder...");
            Directory.Delete(tempRoot, true);
        }

        Directory.CreateDirectory(tempRoot);
        CopyDirectory(publishPath, tempPublishDir);
        Console.WriteLine("✅ Copied publish folder to temporary location.");

        // Step 3: Create zip
        string solutionFolderName = new DirectoryInfo(solutionPath).Name;
        string zipFilePath = Path.Combine(solutionPath, $"{solutionFolderName}.zip");

        Console.WriteLine($"📦 Creating zip: {zipFilePath}");
        if (File.Exists(zipFilePath))
        {
            Console.WriteLine("♻️ Removing existing zip file...");
            File.Delete(zipFilePath);
        }

        ZipFile.CreateFromDirectory(tempRoot, zipFilePath);
        Console.WriteLine("✅ Zip file created successfully.");

        // Step 4: Cleanup
        Console.WriteLine("🧹 Cleaning up temporary files...");
        Directory.Delete(tempRoot, true);

        Console.WriteLine("🎉 Done! Zipping process complete.");
    }

    static void CopyDirectory(string sourceDir, string destinationDir)
    {
        Directory.CreateDirectory(destinationDir);
        foreach (var file in Directory.GetFiles(sourceDir))
        {
            string destFile = Path.Combine(destinationDir, Path.GetFileName(file));
            File.Copy(file, destFile);
        }

        foreach (var dir in Directory.GetDirectories(sourceDir))
        {
            string destSubDir = Path.Combine(destinationDir, Path.GetFileName(dir));
            CopyDirectory(dir, destSubDir);
        }
    }
}
