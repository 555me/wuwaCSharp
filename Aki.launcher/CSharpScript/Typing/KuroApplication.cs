using System.Runtime.CompilerServices;

namespace CSharpScript.Typing;

public static class KuroApplication
{
	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void ExitWithReason_Internal(bool isForce, string reason);

	public static void ExitWithReason(bool isForce, string reason)
	{
		ExitWithReason_Internal(isForce, reason);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void ExitWithCode_Internal(bool isForce, string reason, int exitCode);

	public static void ExitWithCode(bool isForce, string reason, int exitCode)
	{
		ExitWithCode_Internal(isForce, reason, exitCode);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern string GetAppReleaseType_Internal();

	public static string GetAppReleaseType()
	{
		return GetAppReleaseType_Internal();
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern string GetCommandLine_Internal();

	public static string GetCommandLine()
	{
		return GetCommandLine_Internal();
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern string IniPlatformName_Internal();

	public static string IniPlatformName()
	{
		return IniPlatformName_Internal();
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern string IniPlatformNameIncludeEditor_Internal();

	public static string IniPlatformNameIncludeEditor()
	{
		return IniPlatformNameIncludeEditor_Internal();
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool IsAsyncLoadingThreadEnabled_Internal();

	public static bool IsAsyncLoadingThreadEnabled()
	{
		return IsAsyncLoadingThreadEnabled_Internal();
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool IsBuildShipping_Internal();

	public static bool IsBuildShipping()
	{
		return IsBuildShipping_Internal();
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool IsBuildTest_Internal();

	public static bool IsBuildTest()
	{
		return IsBuildTest_Internal();
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool IsWithEditor_Internal();

	public static bool IsWithEditor()
	{
		return IsWithEditor_Internal();
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool IsWithStat_Internal();

	public static bool IsWithStat()
	{
		return IsWithStat_Internal();
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern string ProjectContentDir_Internal();

	public static string ProjectContentDir()
	{
		return ProjectContentDir_Internal();
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern string GetSessionCachedUserName_Internal();

	public static string GetSessionCachedUserName()
	{
		return GetSessionCachedUserName_Internal();
	}
}
