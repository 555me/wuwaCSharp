using System.Runtime.CompilerServices;

namespace CSharpScript.Typing;

public static class KuroLoggingLibrary
{
	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void PromoteGlobalLogVerbosity_Internal(byte verbosity);

	public static void PromoteGlobalLogVerbosity(byte verbosity)
	{
		PromoteGlobalLogVerbosity_Internal(verbosity);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void ResetGlobalLogVerbosity_Internal();

	public static void ResetGlobalLogVerbosity()
	{
		ResetGlobalLogVerbosity_Internal();
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void SetCategoryVerbosity_Internal(string categoryName, byte verbosity);

	public static void SetCategoryVerbosity(string categoryName, byte verbosity)
	{
		SetCategoryVerbosity_Internal(categoryName, verbosity);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void RegisterTerminateDelegate_Internal();

	public static void RegisterTerminateDelegate()
	{
		RegisterTerminateDelegate_Internal();
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern string GetLogFilename_Internal();

	public static string GetLogFilename()
	{
		return GetLogFilename_Internal();
	}
}
