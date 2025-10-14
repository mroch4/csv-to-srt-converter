# CSV to SRT Converter

A .NET 8 console application that converts CSV files containing subtitle data into SRT (SubRip Subtitle) format files.

## 📋 Table of Contents

- [Overview](#overview)
- [Features](#features)
- [Prerequisites](#prerequisites)
- [Installation](#installation)
- [Usage](#usage)
- [Project Structure](#project-structure)
- [Input Format](#input-format)
- [Output Format](#output-format)
- [Examples](#examples)
- [Development](#development)
- [Testing](#testing)
- [Contributing](#contributing)
- [License](#license)

## 🎯 Overview

This application converts CSV files containing timing and text data into properly formatted SRT subtitle files. It's particularly useful for processing subtitle data that comes in CSV format and needs to be converted to the standard SRT format used by video players and subtitle editors.

## ✨ Features

- **CSV to SRT Conversion**: Converts CSV files with timing and text columns to SRT format
- **Flexible Time Format Support**: Handles various time input formats (seconds, MM:SS, HH:MM:SS)
- **Automatic Time Range Generation**: Creates proper SRT time ranges from start times
- **Pipe-Delimited Output**: Generates output in pipe-delimited format for further processing
- **Performance Monitoring**: Built-in execution time measurement
- **Comprehensive Testing**: Unit tests for time formatting functions

## 🔧 Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Windows, macOS, or Linux operating system

## 📦 Installation

1. **Clone the repository**

   ```bash
   git clone <repository-url>
   cd CSV_to_SRT
   ```

2. **Build the solution**

   ```bash
   dotnet build
   ```

3. **Run the application**
   ```bash
   dotnet run --project CSV_to_SRT
   ```

## 🚀 Usage

### Basic Usage

1. Place your CSV file as `input.csv` in the project directory
2. Run the application:
   ```bash
   dotnet run --project CSV_to_SRT
   ```
3. The converted output will be saved as `output.csv` in the output directory

### Input File Format

Your `input.csv` should contain two columns:

- **Column 1**: Timing information (various formats supported)
- **Column 2**: Subtitle text

**Example input.csv:**

```csv
1:32,"Hello, good day."
1:35,"Welcome everyone from around the world"
1:36,"Great that you are here."
1:40,"You are participating in our second global event."
```

### Output Format

The application generates a pipe-delimited file with three columns:

- **Column 1**: Sequential ID number
- **Column 2**: Time range in SRT format (start --> end)
- **Column 3**: Subtitle text

**Example output:**

```
1|00:01:32,000 --> 00:01:35,000|Hello, good day.
2|00:01:35,000 --> 00:01:36,000|Welcome everyone from around the world
3|00:01:36,000 --> 00:01:40,000|Great that you are here.
4|00:01:40,000 --> 00:01:40,000|You are participating in our second global event.
```

## 📁 Project Structure

```
CSV_to_SRT/
├── CSV_to_SRT/
│   ├── Models/
│   │   ├── CSVModel.cs             # Input CSV data model
│   │   └── SRTModel.cs             # Output SRT data model
│   ├── Helpers.cs                  # Time formatting utilities
│   ├── Program.cs                  # Main application logic
│   ├── input.csv                   # Sample input file
│   └── CSV_to_SRT.csproj           # Project configuration
├── CSV_to_SRT.Test/
│   ├── PaddingFormatterTests.cs    # Tests for time padding
│   ├── TimeFormatterTests.cs       # Tests for time range formatting
│   └── CSV_to_SRT.Test.csproj      # Test project configuration
└── README.md                       # This file
```

## 📊 Input Format

The application supports flexible time input formats:

| Input Format | Description           | Example                    |
| ------------ | --------------------- | -------------------------- |
| `"5"`        | Seconds only          | `"5"` → 00:00:05,000       |
| `"1:30"`     | Minutes:Seconds       | `"1:30"` → 00:01:30,000    |
| `"1:25:45"`  | Hours:Minutes:Seconds | `"1:25:45"` → 01:25:45,000 |

## 📤 Output Format

The output follows SRT subtitle format specifications:

- Time format: `HH:MM:SS,mmm --> HH:MM:SS,mmm`
- Sequential numbering starting from 1
- Pipe-delimited for easy parsing

## 💡 Examples

### Example 1: Basic Conversion

**Input (input.csv):**

```csv
30,"Welcome to our presentation"
45,"Today we will discuss our strategy"
1:15,"Let's begin with the overview"
```

**Output (output.csv):**

```
1|00:00:30,000 --> 00:00:45,000|Welcome to our presentation
2|00:00:45,000 --> 00:01:15,000|Today we will discuss our strategy
3|00:01:15,000 --> 00:01:15,000|Let's begin with the overview
```

### Example 2: Long Format Times

**Input:**

```csv
1:30:45,"Extended presentation begins"
1:32:15,"First major topic"
1:35:30,"Second major topic"
```

**Output:**

```
1|01:30:45,000 --> 01:32:15,000|Extended presentation begins
2|01:32:15,000 --> 01:35:30,000|First major topic
3|01:35:30,000 --> 01:35:30,000|Second major topic
```

## 🛠️ Development

### Key Components

#### Models

- **`CsvModel`**: Represents input CSV data with `Timing` and `Text` properties
- **`SrtModel`**: Represents output SRT data with `Id`, `Timing`, and `Text` properties

#### Helpers

- **`TimeFormatter`**: Converts time strings to SRT time range format
- **`ToTimeFormat`**: Normalizes various time formats to HH:MM:SS,mmm format

#### Dependencies

- **CsvHelper**: For reading and writing CSV files
- **Newtonsoft.Json**: For JSON processing capabilities

### Configuration

The application uses:

- **InvariantCulture** for consistent CSV parsing
- **Pipe delimiter** (|) for output formatting
- **No header records** in both input and output
- **No quote escaping** in output for cleaner formatting

## 🧪 Testing

The project includes comprehensive unit tests:

```bash
# Run all tests
dotnet test

# Run tests with detailed output
dotnet test --verbosity normal
```

### Test Coverage

- **PaddingFormatterTests**: Validates time format padding and normalization
- **TimeFormatterTests**: Validates SRT time range generation

### Test Examples

```csharp
[DataRow("1:2:3", "4:5:6", "01:02:03,000 --> 04:05:06,000")]
[DataRow("30", "45", "00:00:30,000 --> 00:00:45,000")]
```

## 🔍 Performance

The application includes built-in performance monitoring:

- Execution time is measured and displayed in milliseconds
- Optimized CSV processing with CsvHelper
- Efficient LINQ operations for data transformation

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add some amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

### Development Guidelines

- Follow C# coding conventions
- Add unit tests for new functionality
- Update documentation as needed
- Ensure all tests pass before submitting PR

## 📝 License

This project is licensed under the MIT License - see the LICENSE file for details.

## 🆘 Support

If you encounter any issues or have questions:

1. Check the existing issues in the repository
2. Create a new issue with detailed information about the problem
3. Include sample input data and expected output when reporting bugs

## 🔄 Version History

- **v1.0.0**: Initial release with basic CSV to SRT conversion functionality
- Support for flexible time formats
- Comprehensive unit test coverage
- Performance monitoring capabilities

---

**Built with ❤️ using .NET 8**
