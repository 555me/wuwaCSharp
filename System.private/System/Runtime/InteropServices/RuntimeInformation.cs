namespace System.Runtime.InteropServices;

public static class RuntimeInformation
{
	private static string s_runtimeIdentifier;

	private static string s_osDescription;

	private static volatile int s_osArchPlusOne;

	public static string RuntimeIdentifier
	{
		get
		{
			object obj = s_runtimeIdentifier;
			if (obj == null)
			{
				obj = (AppContext.GetData("RUNTIME_IDENTIFIER") as string) ?? "unknown";
				s_runtimeIdentifier = (string)obj;
			}
			return (string)obj;
		}
	}

	public static Architecture ProcessArchitecture => Architecture.Arm64;

	public static string OSDescription
	{
		get
		{
			object obj = s_osDescription;
			if (obj == null)
			{
				obj = null ?? Interop.Sys.GetUnixVersion();
				s_osDescription = (string)obj;
			}
			return (string)obj;
		}
	}

	public static Architecture OSArchitecture
	{
		get
		{
			int num = s_osArchPlusOne - 1;
			if (num < 0)
			{
				num = Interop.Sys.GetOSArchitecture();
				if (num < 0)
				{
					num = 3;
				}
				s_osArchPlusOne = num + 1;
			}
			return (Architecture)num;
		}
	}

	public static string FrameworkDescription => ".NET 9.0.6";

	public static bool IsOSPlatform(OSPlatform osPlatform)
	{
		return OperatingSystem.IsOSPlatform(osPlatform.Name);
	}
}
