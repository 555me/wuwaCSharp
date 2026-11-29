using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckDangoAbyssHasItemByType : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		string limitParams = inConditionInfo.GetLimitParams("Type");
		if (limitParams == null || !int.TryParse(limitParams, out var result))
		{
			return false;
		}
		return DangoAbyssModel.Instance.GetPluginItemListByType((DangoAbyssDefine.ESlotType)result).Length != 0;
	}
}
