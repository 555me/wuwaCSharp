using Aki.Config;
using AkiClient.Game.Aki.GamePlay.InteractiveObject;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckOnTrap : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0)
		{
			return false;
		}
		string limitParams = inConditionInfo.GetLimitParams("TrapState");
		if (!(inTrigger is IBPI_PhysicInteraction_C iBPI_PhysicInteraction_C) || limitParams == null)
		{
			return false;
		}
		bool OutInteracted = false;
		iBPI_PhysicInteraction_C.IsPhysicInteracted(ref OutInteracted);
		if (limitParams == "1")
		{
			return OutInteracted;
		}
		return !OutInteracted;
	}
}
