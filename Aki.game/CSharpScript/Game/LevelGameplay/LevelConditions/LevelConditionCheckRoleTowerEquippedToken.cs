using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckRoleTowerEquippedToken : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		RoleTowerModel instance = RoleTowerModel.Instance;
		if (instance.IsInRoleTowerDungeon())
		{
			return instance.GetEquipTokenId() > 0;
		}
		return false;
	}
}
