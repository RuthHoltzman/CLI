# File Bundler CLI 🚀

A powerful and user-friendly Command Line Interface (CLI) tool built with .NET to bundle source code files into a single, organized document. Perfect for code reviews, sharing projects, or archiving.

## Features ✨

* **Smart Bundling**: Combine multiple source files into one output file.
* **Language Filtering**: Include specific languages (e.g., `cs`, `js`, `py`) or bundle everything using the `all` keyword.
* **Auto-Sorting**: Sort files alphabetically by name or group them by file extension (type).
* **Clean Output**: Option to remove empty lines to keep the bundle concise.
* **Source Tracking**: Add comments to the bundle showing the source file's name and its relative path.
* **Author Tags**: Include the creator's name at the top of the bundled file.
* **Interactive Setup**: Use the `create-rsp` command to generate response files easily.
* **Security**: Automatically ignores sensitive directories like `bin`, `debug`, `obj`, and `.git`.

---

## Installation 🛠️

1. **Download/Build**: Build the project in Visual Studio.
2. **Path Setup**: Add the `publish` (or `bin/Debug/net8.0`) folder to your system's Environment Variables (**Path**).
3. **Restart Terminal**: Open a new Command Prompt (CMD).

---

## Usage 💻

### 1. The Bundle Command
Use this command to pack your files.

**Basic Syntax:**
```bash
cli bundle --output <file_path> --language <list> [options]

```

**Full Example:**

```bash
cli bundle -o project_bundle.txt -l cs js -n -s type -r -a "YourName"

```

**Options:**

* `-o, --output` : (Required) Path and name of the resulting file.
* `-l, --language`: (Required) List of extensions to include or `all`.
* `-n, --note`    : Include a comment header for each file.
* `-s, --sort`    : Sort by `name` (default) or `type`.
* `-r, --remove-empty-lines`: Strip whitespace-only lines.
* `-a, --author`  : Add author name to the file header.

---

### 2. Response Files (@)

To avoid typing long commands every time, you can use a response file.

1. Run the interactive creator:
```bash
cli create-rsp

```


2. Follow the prompts to set your preferences.
3. Execute the saved configuration:
```bash
cli @bundle.rsp

```



---

## Technical Details ⚙️

* **Language**: C#
* **Framework**: .NET 8.0
* **Library**: System.CommandLine

## Author ✍️

**Created by Ruti**


```
