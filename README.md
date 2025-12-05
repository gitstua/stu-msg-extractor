# stu-msg-extractor

A simple .NET 10 console app that extracts all attachments from a `.msg` file, recursing into any nested `.msg` attachments.

## Requirements
- .NET 10 SDK (or set `rollForward` in a `global.json` to use the latest installed SDK).
- NuGet restore to pull `MsgReader`.

## Usage
```bash
dotnet restore
dotnet run -- <path-to-msg> [output-folder]
```

- If `output-folder` is omitted, a folder next to the source file is used.
- Attachments are saved with sanitized names; any `.msg` attachments are opened and their attachments are extracted into a subfolder named after the nested message.

## Notes
- If the machine has a different `global.json` pinned (e.g., at `~/global.json`), you may need to add a repo-local `global.json` that points to the installed SDK or set `DOTNET_ROLL_FORWARD=latestMajor` when running the commands above.

## Test data
To get test data either create an email in Microsoft Outlook or download from outlook.com

## Samples 

### example1.msg
There is a file `example.eml` which I converted to `example.msg` using this service https://products.groupdocs.app/conversion/eml-to-msg?taskId=bd22fcb1-2741-4481-a2d5-792eceb8d74d

### example2.msg
This file was generated as follows:
1. Open live.com
2. create a draft email and download as `.eml` file
3. create another draft email and attach previous `.eml` file. Download this new `.eml` file