namespace Internal;

public static class Console
{
	public static class Error
	{
		public static void WriteLine()
		{
			Write("\n");
		}

		public static void Write(string s)
		{
			Interop.Logcat.AndroidLogPrint(Interop.Logcat.LogLevel.Error, "DOTNET", s ?? string.Empty);
		}
	}

	public static void WriteLine(string? s)
	{
		Write(s + "\n");
	}

	public static void WriteLine()
	{
		Write("\n");
	}

	public static void Write(string s)
	{
		Interop.Logcat.AndroidLogPrint(Interop.Logcat.LogLevel.Debug, "DOTNET", s ?? string.Empty);
	}
}
