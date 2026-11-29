using Aki.Config;
using CSharpScript.Game.Module.MingSu;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionDragonPoolState : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0)
		{
			return false;
		}
		string limitParams = inConditionInfo.GetLimitParams("DragonPoolId");
		string limitParams2 = inConditionInfo.GetLimitParams("State");
		if (limitParams == null || limitParams2 == null)
		{
			return false;
		}
		return MingSuModel.Instance.GetTargetDragonPoolActiveById(int.Parse(limitParams)) == int.Parse(limitParams2);
	}
}
