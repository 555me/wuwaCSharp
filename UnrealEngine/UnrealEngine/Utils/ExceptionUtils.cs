using System;
using System.Diagnostics;

namespace UnrealEngine.Utils;

public static class ExceptionUtils
{
	public static void RaiseException(string info)
	{
		throw new Exception(info);
	}

	public static string GetStackTrace()
	{
		return new StackTrace(1, fNeedFileInfo: true).ToString();
	}
}
