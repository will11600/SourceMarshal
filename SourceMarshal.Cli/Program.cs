using SourceMarshal.Interface;
using SourceMarshal.Linux;
using SourceMarshal.Mac;
using SourceMarshal.Windows;
using System.Runtime.InteropServices;

SourceMarshallApp app;

if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
{
    app = new WindowsApp();
}
else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
{
    app = new MacApp();
}
else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
{
    app = new LinuxApp();
}
else
{
    throw new PlatformNotSupportedException("Unsupported operating system");
}

app.Run(args);