using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Geograph;

public static class GeographCardInfo
{
	public static string FormatPhotoDate(long photoTime)
	{
		if (photoTime <= 0)
		{
			return string.Empty;
		}
		return DateTimeOffset.FromUnixTimeSeconds(photoTime).ToLocalTime().ToString("yyyy.M.d");
	}
}
