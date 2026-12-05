using System;

namespace CSharpScript.Game.Module.SolarSchool;

public static class SolarSchoolPopupData
{
	public static string GetFavorLevelTextKey(int level)
	{
		if (level > 1)
		{
			return level switch
			{
				2 => "SolarSchool_humanitiesClassFavor_2", 
				3 => "SolarSchool_humanitiesClassFavor_3", 
				_ => "SolarSchool_humanitiesClassFavor_4", 
			};
		}
		return "SolarSchool_humanitiesClassFavor_1";
	}

	public static string GetFavorLevelIcon(int level, ESolarSchoolFavorIconSize size)
	{
		bool flag = size == ESolarSchoolFavorIconSize.Large;
		string resourceId;
		switch (level)
		{
		case 1:
			resourceId = (flag ? "T_SolarSchoolInfoFriendSongGray01" : "T_SolarSchoolInfoFriendSongGray02");
			break;
		case 2:
			resourceId = (flag ? "T_SolarSchoolInfoFriendSongGreen01" : "T_SolarSchoolInfoFriendSongGreen02");
			break;
		case 3:
			resourceId = (flag ? "T_SolarSchoolInfoFriendSongBlue01" : "T_SolarSchoolInfoFriendSongBlue02");
			break;
		case 4:
			resourceId = (flag ? "T_SolarSchoolInfoFriendSongPink01" : "T_SolarSchoolInfoFriendSongPink02");
			break;
		default:
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("level", level);
			buffer[1] = ("size", size);
			instance.Error((ELogModule)352, (ELogAuthor)100, "[SolarSchool] 好感等级没有对应图标", (ReadOnlySpan<(string, object)>)buffer);
			return string.Empty;
		}
		}
		return UiResourceConfig.Instance.GetResourcePath(resourceId);
	}
}
