using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionOnSceneItemDurabilityEmpty : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (inConditionInfo.LimitParamsLength == 0)
		{
			return false;
		}
		string limitParams = inConditionInfo.GetLimitParams("EntityTemplateId");
		if (limitParams == null)
		{
			return true;
		}
		if (int.TryParse(limitParams, out var result))
		{
			Entity val = (Entity)eventArgs[0];
			return (((int)val == 0) ? ((int?)null) : val.GetComponent<CreatureDataComponent>()?.GetTemplateId()) == result;
		}
		return false;
	}
}
