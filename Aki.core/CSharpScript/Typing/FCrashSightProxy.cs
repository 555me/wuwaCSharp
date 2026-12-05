using System.Runtime.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Typing;

public static class FCrashSightProxy
{
	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void TestCriticalError_Internal();

	public static void TestCriticalError()
	{
		TestCriticalError_Internal();
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Test_Internal();

	public static void Test()
	{
		Test_Internal();
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void SetUserId_Internal(string userId);

	public static void SetUserId(string userId)
	{
		SetUserId_Internal(userId);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void SetCustomDataCache_Internal(string key, string value);

	public static void SetCustomDataCache(string key, string value)
	{
		SetCustomDataCache_Internal(key, value);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void SetCustomDataByFName_Internal(in FName key, string value);

	public static void SetCustomDataByFName(in FName key, string value)
	{
		SetCustomDataByFName_Internal(in key, value);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void SetCustomData_Internal(string key, string value);

	public static void SetCustomData(string key, string value)
	{
		SetCustomData_Internal(key, value);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void SetBranchInfo_Internal(string stream, string changelist);

	public static void SetBranchInfo(string stream, string changelist)
	{
		SetBranchInfo_Internal(stream, changelist);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void ReportException_Internal(int type, string name, string message, string stack, string extras, bool async, bool quit, int dumpNativeType);

	public static void ReportException(int type, string name, string message, string stack, string extras, bool async, bool quit, int dumpNativeType)
	{
		ReportException_Internal(type, name, message, stack, extras, async, quit, dumpNativeType);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern string GetSdkDeviceId_Internal();

	public static string GetSdkDeviceId()
	{
		return GetSdkDeviceId_Internal();
	}
}
