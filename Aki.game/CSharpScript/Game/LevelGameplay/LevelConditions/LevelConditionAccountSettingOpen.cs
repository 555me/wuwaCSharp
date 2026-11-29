using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionAccountSettingOpen : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0)
		{
			return false;
		}
		string limitParams = inConditionInfo.GetLimitParams("Id");
		if (limitParams == null)
		{
			return false;
		}
		int type = int.Parse(limitParams);
		return ChannelController.Instance.CheckAccountSettingOpen((EChannelAccountSetting)type);
	}
}
