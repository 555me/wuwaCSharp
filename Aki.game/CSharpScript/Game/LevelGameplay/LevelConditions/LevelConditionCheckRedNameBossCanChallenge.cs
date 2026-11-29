using Aki.Config;
using Aki.Game.Module.Activity.ActivityContent.RedNameMonster;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckRedNameBossCanChallenge : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		foreach (RedNameBoss item in RedNameMonsterConfig.Instance.GetAllBossConfig())
		{
			RedNameBoss current = item;
			if (RedNameMonsterUtil.RedNameMonsterState(current.PlayId) == ERedNameMonsterState.Unchecked && RedNameMonsterUtil.IsBossUnlocked(current.Id))
			{
				return true;
			}
		}
		return false;
	}
}
