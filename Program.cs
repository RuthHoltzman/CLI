
using System.CommandLine;

// --- הגדרת פקודת ה-Bundle ---
var bundleCommand = new Command("bundle", "Bundle code files to a single file");

// אופציות עם כינויים (Aliases) וולידציה
var outputOption = new Option<FileInfo>(new[] { "--output", "-o" }, "File path and name");

var languageOption = new Option<string[]>(new[] { "--language", "-l" }, "List of languages (e.g., cs, py) or 'all'")
{
    IsRequired = true,
    AllowMultipleArgumentsPerToken = true
};

var noteOption = new Option<bool>(new[] { "--note", "-n" }, "Include source information");

var sortOption = new Option<string>(new[] { "--sort", "-s" }, () => "name", "Sort files by 'name' or 'type'");

var removeEmptyLinesOption = new Option<bool>(new[] { "--remove-empty-lines", "-r" }, "Remove empty lines");

var authorOption = new Option<string>(new[] { "--author", "-a" }, "Name of the creator");

// הוספת האופציות
bundleCommand.AddOption(outputOption);
bundleCommand.AddOption(languageOption);
bundleCommand.AddOption(noteOption);
bundleCommand.AddOption(sortOption);
bundleCommand.AddOption(removeEmptyLinesOption);
bundleCommand.AddOption(authorOption);

bundleCommand.SetHandler((output, languages, note, sort, removeEmptyLines, author) =>
{
    try
    {
        // ולידציה: בדיקה שהמשתמש סיפק נתיב פלט
        if (output == null)
        {
            Console.WriteLine("Error: Output file path is required.");
            return;
        }

        // 1. בדיקה אם הקובץ כבר קיים כדי למנוע דריסה
        if (File.Exists(output.FullName))
        {
            Console.WriteLine($"Error: The file '{output.Name}' already exists. Please choose a different name or delete the existing file.");
            return; // מפסיק את הפעולה כאן
        }

        // שליפת כל הקבצים בתיקייה הנוכחית ובתיקיות משנה (Recursive)
        // סינון תיקיות bin ו-obj ו-debug
        var excludedFolders = new[] { "bin", "debug", "obj", ".git" };
        var allFiles = Directory.GetFiles(Directory.GetCurrentDirectory(), "*.*", SearchOption.AllDirectories)
            .Where(file => !excludedFolders.Any(folder => file.ToLower().Contains(Path.DirectorySeparatorChar + folder + Path.DirectorySeparatorChar)))
            .ToList();

        var codeExtensions = new[] { "cs", "js", "py", "html", "css", "java", "cpp", "ts" };

        var filteredFiles = allFiles.Where(file =>
        {
            if (file == output.FullName) return false; // לא לכלול את קובץ היעד עצמו
            var extension = Path.GetExtension(file).TrimStart('.').ToLower();
            return languages.Contains("all") ? codeExtensions.Contains(extension) : languages.Contains(extension);
        }).ToList();

        if (!filteredFiles.Any())
        {
            Console.WriteLine("No matching files found to bundle.");
            return;
        }

        // מיון
        filteredFiles = sort?.ToLower() == "type"
            ? filteredFiles.OrderBy(f => Path.GetExtension(f)).ThenBy(f => Path.GetFileName(f)).ToList()
            : filteredFiles.OrderBy(f => Path.GetFileName(f)).ToList();

        using var writer = new StreamWriter(output.FullName);

        if (!string.IsNullOrWhiteSpace(author))
        {
            writer.WriteLine($"// Author: {author}");
            writer.WriteLine();
        }

        foreach (var file in filteredFiles)
        {
            writer.WriteLine("==================================================");
            if (note)
            {
                writer.WriteLine($"// Source: {Path.GetFileName(file)}");
                writer.WriteLine($"// Path: {Path.GetRelativePath(Directory.GetCurrentDirectory(), file)}");
                writer.WriteLine("==================================================");
            }

            var lines = File.ReadAllLines(file);
            foreach (var line in lines)
            {
                if (removeEmptyLines && string.IsNullOrWhiteSpace(line)) continue;
                writer.WriteLine(line);
            }
            writer.WriteLine("\n");
        }
        Console.WriteLine($"Success! Bundled {filteredFiles.Count} files into {output.Name}");
    }
    catch (Exception ex) { Console.WriteLine($"Critical Error: {ex.Message}"); }
}, outputOption, languageOption, noteOption, sortOption, removeEmptyLinesOption, authorOption);

// --- פקודת create-rsp עם ולידציה בסיסית ---
var rspCommand = new Command("create-rsp", "Interactive response file creation");

rspCommand.SetHandler(() =>
{
    string GetInput(string prompt, bool required = false)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine();
            if (!required || !string.IsNullOrWhiteSpace(input)) return input;
            Console.WriteLine("This field is required!");
        }
    }

    var output = GetInput("Enter output file name (required): ", true);
    var langs = GetInput("Enter languages (all / cs,py...): ", true);
    var note = GetInput("Include note? (y/n): ").ToLower() == "y" ? "-n" : "";
    var sort = GetInput("Sort by (name/type): ");
    var removeEmpty = GetInput("Remove empty lines? (y/n): ").ToLower() == "y" ? "-r" : "";
    var author = GetInput("Author name: ");

    var rspContent = $"bundle -o \"{output}\" -l {langs} {note} -s {sort} {removeEmpty}";
    if (!string.IsNullOrWhiteSpace(author)) rspContent += $" -a \"{author}\"";

    File.WriteAllText("bundle.rsp", rspContent);
    Console.WriteLine("\n'bundle.rsp' created! Run it with: cli @bundle.rsp");
});

var rootCommand = new RootCommand("CLI Tool for Bundling Code Files");
rootCommand.AddCommand(bundleCommand);
rootCommand.AddCommand(rspCommand);
await rootCommand.InvokeAsync(args);