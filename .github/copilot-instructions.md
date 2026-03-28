# FolderSizes V2 (C# Edition) - Project Instructions

## Project Overview

**FolderSizes V2** is a high-performance C# rewrite of the original PowerShell-based FolderSizes application. It delivers 3-5x better performance while maintaining full feature parity.

## Technology Stack

- **Language**: C# 11+
- **.NET Runtime**: .NET 7.0+
- **Build Tool**: .NET SDK
- **Dependencies**: CsvHelper for CSV export

## Build & Development Workflow

### Prerequisites

- .NET 7.0 SDK or later
- Visual Studio, VS Code, or any text editor
- Windows 10/11 for testing (Windows-only at this time)

### Building

```powershell
# Restore dependencies
dotnet restore

# Build for development
dotnet build

# Build for release (optimized)
dotnet build -c Release

# Publish self-contained executable (single file)
dotnet publish -c Release -r win-x64
```

**Output**: `bin/Release/net7.0/win-x64/publish/foldersizes.exe`

## Project Structure

```
FolderSizes_V2/
├── FolderSizes.csproj    # Project configuration
├── Program.cs            # All application code
├── README.md             # User documentation
├── .gitignore           # Git ignore rules
├── .github/
│   └── copilot-instructions.md  # This file
├── bin/                 # Build output (generated)
└── obj/                 # Build artifacts (generated)
```

## Key Features to Maintain

- ✅ Human-readable size formatting (B, KB, MB, GB, TB)
- ✅ Raw byte display with `--BYTES` flag
- ✅ Sorting by name or size (shorthand: `name`/`size`)
- ✅ CSV and JSON export
- ✅ Folder path as argument (shorthand: path instead of `--PATH`)
- ✅ Summary statistics (total, count, average)
- ✅ Proper column alignment
- ✅ Parallel folder scanning
- ✅ Error handling for inaccessible folders
- ✅ Same command-line interface as PowerShell version

## Performance Considerations

The C# version prioritizes:

1. **Parallel I/O** - Scans multiple folders simultaneously
2. **Direct .NET APIs** - Uses `DirectoryInfo` for faster file enumeration
3. **Memory efficiency** - Streams results rather than accumulating
4. **Compiled code** - Runs 3-5x faster than PowerShell interpretation

Current bottleneck: **Disk I/O**, not CPU. Further optimization would require:
- Async I/O (consider for future)
- Progress reporting (streaming display)
- Exclude patterns (skip unwanted directories)

## Code Organization

All code is in `Program.cs` with the following classes:

- **CommandLineOptions** - Stores parsed command-line arguments
- **FolderInfo** - Represents a folder with name and size
- **FolderAnalyzer** - Handles parallel folder scanning
- **Program** - Main entry point and display logic

## Testing Checklist

After any code changes:

- [ ] `foldersizes` - Default behavior, sorts by name
- [ ] `foldersizes size` - Shorthand sort by size
- [ ] `foldersizes name` - Explicit name sort
- [ ] `foldersizes --bytes` - Raw byte display
- [ ] `foldersizes --help` - Help text displays correctly
- [ ] `foldersizes --CSV=test.csv` - CSV export works
- [ ] `foldersizes --JSON=test.json` - JSON export works
- [ ] `foldersizes C:\some\path` - Custom path scanning
- [ ] Column alignment - Verify header/underline/data alignment
- [ ] Summary statistics - Verify total, count, average calculations

## Common Tasks

### Add a new command-line option

1. Add property to `CommandLineOptions` class
2. Add parsing logic in `ParseArguments()` method
3. Update `ShowHelp()` method with documentation
4. Implement functionality using the option
5. Test with checklist above

### Fix a bug

1. Identify issue with targeted test
2. Make minimal code change
3. Verify fix with full test checklist
4. Commit with descriptive message

### Performance investigation

1. Use `Stopwatch` class to measure performance
2. Profile with `dotnet run -c Release`
3. Focus on I/O operations (folder enumeration)
4. Test with large directory trees (10,000+ folders)

## Publishing & Distribution

### Create self-contained executable

```powershell
dotnet publish -c Release -r win-x64 --self-contained
```

This creates a single `foldersizes.exe` (~40MB) that requires no .NET runtime on target machines.

### For global installation

1. Publish to single file
2. Add to `C:\Windows\` or user PATH
3. Test with `foldersizes --help`

## Differences vs PowerShell Version

| Aspect | PowerShell V1 | C# V2 |
|--------|---------------|-------|
| Speed | Baseline | 3-5x faster |
| Executable Size | ~10KB | ~40MB (self-contained) |
| Runtime Required | PowerShell 5.1+ | None (self-contained) |
| Cross-platform | Yes (PS7+) | Windows only |
| Memory | Moderate | Lower |
| Parallel Scanning | PS7+ only | Always |

## Future Enhancement Ideas

- **Async I/O** - Use async/await for better responsiveness
- **Progress bar** - Show real-time scanning progress
- **Exclude patterns** - Skip folders matching patterns (e.g., `--exclude "node_modules,.*"`)
- **Watch mode** - Monitor directory for changes
- **GUI wrapper** - Windows desktop application
- **Cross-platform** - .NET 7+ supports Linux/macOS

## Dependencies

**External**:
- **CsvHelper** (NuGet) - CSV file export

**Framework**:
- System.IO
- System.Linq
- System.Text.Json
- System.Threading.Tasks

## Git Workflow

1. Make code changes
2. Build: `dotnet build -c Release`
3. Test with checklist
4. Commit: `git commit -m "Add: Feature or Fix: Bug description"`
5. Push: `git push origin main`

## Environment Variables

None currently used. All configuration via command-line arguments.

## Troubleshooting

**Build fails with "Could not find .NET SDK"**
- Install .NET 7.0 SDK from https://dotnet.microsoft.com/download

**Executable won't run on other computers**
- Ensure you published with `--self-contained` flag
- Use target runtime `win-x64` or `win-arm64` as needed

**Slow performance on large directories**
- Check disk I/O (normal bottleneck)
- Ensure antivirus isn't scanning during operation
- Try parallel vs sequential (current: parallel for speed)
