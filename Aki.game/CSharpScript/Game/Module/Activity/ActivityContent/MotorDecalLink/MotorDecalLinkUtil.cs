using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorDecalLink;

public static class MotorDecalLinkUtil
{
	public static void Debug(string message, params ReadOnlySpan<(string, object?)> pairs)
	{
	}

	public static void Error(string message, params ReadOnlySpan<(string, object?)> pairs)
	{
		Log.Instance.Error((ELogModule)199, (ELogAuthor)96, "[摩托贴纸联动33] " + message, pairs);
	}
}
