using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Geograph;

public static class GeographCardInfo
{
	public static void Refresh(UUIItem? cardRoot, int levelId)
	{
		if (cardRoot == null || levelId == 0)
		{
			return;
		}
		List<UUIText> list = GeographUiUtil.FindAllTexts(cardRoot);
		if (list.Count == 0)
		{
			return;
		}
		UUIText val = null;
		UUIText val2 = null;
		UUIText val3 = null;
		List<UUIText> list2 = new List<UUIText>();
		foreach (UUIText item in list)
		{
			string source = ((UUIItem)item).GetDisplayName() ?? string.Empty;
			if (val3 == null && (Contains(source, "Date") || Contains(source, "Time")))
			{
				val3 = item;
			}
			else if (val2 == null && (Contains(source, "Place") || Contains(source, "Location") || Contains(source, "Address")))
			{
				val2 = item;
			}
			else if (val == null && (Contains(source, "Title") || Contains(source, "Theme")))
			{
				val = item;
			}
			else
			{
				list2.Add(item);
			}
		}
		int num = 0;
		if (val == null)
		{
			val = ((num < list2.Count) ? list2[num++] : null);
		}
		if (val2 == null)
		{
			val2 = ((num < list2.Count) ? list2[num++] : null);
		}
		if (val3 == null)
		{
			val3 = ((num < list2.Count) ? list2[num] : null);
		}
		ActivityGeographConfig instance = ActivityGeographConfig.Instance;
		LguiUtil.Instance.TrySetLocalTextNew(val, instance.GetTitleTextId(levelId));
		LguiUtil.Instance.TrySetLocalTextNew(val2, instance.GetDialogueTextId(levelId));
		if (val3 != null)
		{
			val3.SetText(FormatPhotoDate(ActivityGeographModel.Instance.GetLevel(levelId)?.PhotoTime ?? 0), true);
		}
	}

	public static string FormatPhotoDate(long photoTime)
	{
		if (photoTime <= 0)
		{
			return string.Empty;
		}
		return DateTimeOffset.FromUnixTimeSeconds(photoTime).ToLocalTime().ToString("yyyy.M.d");
	}

	private static bool Contains(string source, string keyword)
	{
		return source.Contains(keyword, StringComparison.OrdinalIgnoreCase);
	}
}
