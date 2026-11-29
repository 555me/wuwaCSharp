using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckBuff : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor inTrigger, params object[] eventArgs)
	{
		int pbDataId = UKismetStringLibrary.Conv_StringToInt(inConditionInfo.GetLimitParams("PbDataId"));
		int num = UKismetStringLibrary.Conv_StringToInt(inConditionInfo.GetLimitParams("IsPlayer"));
		long buffId = UKismetStringLibrary.Conv_StringToInt64(inConditionInfo.GetLimitParams("BuffId"));
		if (num != 0)
		{
			int entityIdNoBlueprint = Global.BaseCharacter.GetEntityIdNoBlueprint();
			Entity val = EntitySystem.Instance.Get(entityIdNoBlueprint);
			CharacterBuffComponent obj = ((val != null) ? val.GetComponent<CharacterBuffComponent>() : null);
			return obj != null && obj.GetBuffTotalStackById(buffId) > 0;
		}
		EntityHandle? entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(pbDataId);
		object obj2;
		if (entityByPbDataId == null)
		{
			obj2 = null;
		}
		else
		{
			WorldEntity? entity = entityByPbDataId.Entity;
			obj2 = ((entity != null) ? ((Entity)entity).GetComponent<CharacterBuffComponent>() : null);
		}
		return obj2 != null && ((BaseBuffComponent)obj2).GetBuffTotalStackById(buffId, false) > 0;
	}
}
