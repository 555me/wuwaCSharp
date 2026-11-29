using System;
using Aki.Config;
using CSharpScript.Game.Module.HonamiStory;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckPickUpHonamiStoryItemType : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		string limitParams = inConditionInfo.GetLimitParams("ItemType");
		if (limitParams == null)
		{
			Log.Instance.Error((ELogModule)123, (ELogAuthor)96, "条件：检查穗波物语拾取物品类型 需要配置目标类型作为参数", new ReadOnlySpan<(string, object)>(("condition id", (object)inConditionInfo.Id)));
			return false;
		}
		if (!int.TryParse(limitParams, out var result))
		{
			return false;
		}
		HonamiStoryItemDataBase honamiStoryItemDataBase = eventArgs[0] as HonamiStoryItemDataBase;
		if (honamiStoryItemDataBase == null)
		{
			Log instance = Log.Instance;
			(string, object) reference = ("eventArg", honamiStoryItemDataBase?.GetType().ToString() ?? "null");
			instance.Error((ELogModule)123, (ELogAuthor)96, "条件：检查穗波物语拾取物品类型 事件参数类型错误", new ReadOnlySpan<(string, object)>(in reference));
			return false;
		}
		return honamiStoryItemDataBase.GetItemType() == (EHonamiStoryItemType)result;
	}
}
