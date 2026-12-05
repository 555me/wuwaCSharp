using System;

public static class RoleGiftUtil
{
	public static void Debug(string message, params ReadOnlySpan<(string, object?)> pairs)
	{
	}

	public static void Error(string message, params ReadOnlySpan<(string, object?)> pairs)
	{
		Log.Instance.Error((ELogModule)199, (ELogAuthor)96, "[RoleGift] " + message, pairs);
	}
}
