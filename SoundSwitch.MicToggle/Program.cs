using System;
using NAudio.CoreAudioApi;

namespace SoundSwitch.MicToggle;

/// <summary>
/// Simple utility to toggle the default microphone mute state
/// </summary>
class Program
{
    static int Main(string[] args)
    {
        try
        {
            // Parse command line arguments
            bool showHelp = args.Length > 0 && (args[0] == "-h" || args[0] == "--help" || args[0] == "/?");
            bool getStatus = args.Length > 0 && (args[0] == "-s" || args[0] == "--status");
            bool setMute = args.Length > 1 && (args[0] == "-m" || args[0] == "--mute");
            bool toggle = args.Length == 0 || (args.Length > 0 && (args[0] == "-t" || args[0] == "--toggle"));

            if (showHelp)
            {
                ShowHelp();
                return 0;
            }

            // Get the default communication microphone
            using var enumerator = new MMDeviceEnumerator();
            using var microphone = enumerator.GetDefaultAudioEndpoint(DataFlow.Capture, Role.Communications);

            if (microphone == null)
            {
                Console.Error.WriteLine("Error: No default microphone found");
                return 1;
            }

            var currentMuteState = microphone.AudioEndpointVolume.Mute;

            if (getStatus)
            {
                // Just show the current status
                Console.WriteLine($"Microphone: {microphone.FriendlyName}");
                Console.WriteLine($"Status: {(currentMuteState ? "MUTED" : "UNMUTED")}");
                return 0;
            }

            if (setMute)
            {
                // Set specific mute state
                bool desiredState = args[1].ToLowerInvariant() switch
                {
                    "true" => true,
                    "1" => true,
                    "on" => true,
                    "mute" => true,
                    "false" => false,
                    "0" => false,
                    "off" => false,
                    "unmute" => false,
                    _ => throw new ArgumentException($"Invalid mute state: {args[1]}. Use: true/false, 1/0, on/off, mute/unmute")
                };

                microphone.AudioEndpointVolume.Mute = desiredState;
                Console.WriteLine($"Microphone: {microphone.FriendlyName}");
                Console.WriteLine($"Set to: {(desiredState ? "MUTED" : "UNMUTED")}");
                return 0;
            }

            if (toggle)
            {
                // Toggle the mute state
                var newMuteState = !currentMuteState;
                microphone.AudioEndpointVolume.Mute = newMuteState;
                Console.WriteLine($"Microphone: {microphone.FriendlyName}");
                Console.WriteLine($"Toggled: {(currentMuteState ? "MUTED" : "UNMUTED")} -> {(newMuteState ? "MUTED" : "UNMUTED")}");
                return 0;
            }

            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            return 1;
        }
    }

    static void ShowHelp()
    {
        Console.WriteLine("SoundSwitch.MicToggle - Simple microphone mute toggle utility");
        Console.WriteLine();
        Console.WriteLine("Usage:");
        Console.WriteLine("  SoundSwitch.MicToggle [options]");
        Console.WriteLine();
        Console.WriteLine("Options:");
        Console.WriteLine("  (no args)           Toggle the microphone mute state");
        Console.WriteLine("  -t, --toggle        Toggle the microphone mute state");
        Console.WriteLine("  -s, --status        Show current microphone status");
        Console.WriteLine("  -m, --mute <state>  Set mute state (true/false, 1/0, on/off, mute/unmute)");
        Console.WriteLine("  -h, --help          Show this help message");
        Console.WriteLine();
        Console.WriteLine("Examples:");
        Console.WriteLine("  SoundSwitch.MicToggle              # Toggle mute");
        Console.WriteLine("  SoundSwitch.MicToggle --status     # Show status");
        Console.WriteLine("  SoundSwitch.MicToggle -m true      # Mute microphone");
        Console.WriteLine("  SoundSwitch.MicToggle -m unmute    # Unmute microphone");
    }
}
