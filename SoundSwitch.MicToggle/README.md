# SoundSwitch.MicToggle

A lightweight, standalone utility extracted from SoundSwitch that provides simple microphone mute toggle functionality.

## Description

This is a minimal console application that allows you to toggle, set, or check the mute state of your default communication microphone. It uses the NAudio library to interact with Windows audio devices directly.

## Features

- Toggle microphone mute/unmute state
- Set specific mute state (mute or unmute)
- Check current microphone status
- No dependencies on the main SoundSwitch application

## Usage

```bash
# Toggle microphone mute state (default behavior)
SoundSwitch.MicToggle
SoundSwitch.MicToggle --toggle

# Check current microphone status
SoundSwitch.MicToggle --status

# Set specific mute state
SoundSwitch.MicToggle --mute true
SoundSwitch.MicToggle --mute false
SoundSwitch.MicToggle --mute on
SoundSwitch.MicToggle --mute unmute

# Show help
SoundSwitch.MicToggle --help
```

## Command Line Options

- `(no arguments)` - Toggle the microphone mute state
- `-t, --toggle` - Toggle the microphone mute state
- `-s, --status` - Show current microphone status
- `-m, --mute <state>` - Set mute state (accepts: true/false, 1/0, on/off, mute/unmute)
- `-h, --help` - Show help message

## Building

This project targets .NET 9.0 for Windows and can be built using:

```bash
dotnet build SoundSwitch.MicToggle/SoundSwitch.MicToggle.csproj
```

Or build from the solution:

```bash
dotnet build SoundSwitch.sln
```

## Implementation Details

The utility:
- Uses NAudio's `MMDeviceEnumerator` to access audio devices
- Targets the default communication microphone (`DataFlow.Capture`, `Role.Communications`)
- Toggles the `AudioEndpointVolume.Mute` property
- Provides clear console output showing the device name and state changes

## Source Code

The implementation is contained in a single file (`Program.cs`) making it easy to understand and modify. The core functionality is extracted from SoundSwitch's `MicrophoneMuteToggler` class but simplified to remove dependencies on the main application's infrastructure.

## License

This utility is part of the SoundSwitch project and follows the same license terms.
