using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp;

public static class TotalTopUpUtil
{
	public static void Debug(string message, params ReadOnlySpan<(string, object?)> pairs)
	{
	}

	public static void Error(string message, params ReadOnlySpan<(string, object?)> pairs)
	{
		Log.Instance.Error((ELogModule)323, (ELogAuthor)96, message, pairs);
	}
}
