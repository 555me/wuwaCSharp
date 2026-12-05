using System;
using System.Collections.Generic;

public class ActivityDefine : IStaticVariableResetter
{
	public const int LOW_MEMORY_CACHE_VIEW_COUNT = 3;

	public const int NORMAL_MEMORY_CACHE_VIEW_COUNT = 10;

	public static Dictionary<ECaptionDecorationFunc, Func<ActivityCaptionDecorationTagBase>> captionDecorationFuncMap;

	public static Dictionary<ECaptionDecorationFunc, string> captionDecorationResourceIdMap;

	public const int ACTIVITY_BUBBLE_CACHE_KEY = 1011;

	static ActivityDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		captionDecorationFuncMap = new Dictionary<ECaptionDecorationFunc, Func<ActivityCaptionDecorationTagBase>> { 
		{
			ECaptionDecorationFunc.AnniversaryCelebrationTitleIcon,
			() => new AnniversaryCelebrationTitleIcon()
		} };
		captionDecorationResourceIdMap = new Dictionary<ECaptionDecorationFunc, string> { 
		{
			ECaptionDecorationFunc.AnniversaryCelebrationTitleIcon,
			"UiItem_AnniversaryCelebrationTitleIcon"
		} };
	}

	public static void ResetStaticDefaultValue()
	{
		captionDecorationFuncMap = null;
		captionDecorationResourceIdMap = null;
	}
}
