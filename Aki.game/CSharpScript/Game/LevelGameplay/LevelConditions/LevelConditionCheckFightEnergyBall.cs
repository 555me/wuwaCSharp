using System;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckFightEnergyBall : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0)
		{
			Log.Instance.Error((ELogModule)123, (ELogAuthor)16, "配置错误！条件的参数不应该为空", new ReadOnlySpan<(string, object)>(("inConditionInfo.Id", (object)inConditionInfo.Id)));
			return false;
		}
		int num = int.Parse(inConditionInfo.GetLimitParams("能量球状态"));
		if (num < 0 || num > 2)
		{
			Log.Instance.Error((ELogModule)123, (ELogAuthor)16, $"配置错误！条件{inConditionInfo.Id}的能量球状态只能是0，1", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		EntityHandle? getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		float? num2;
		if (getCurrentEntity == null)
		{
			num2 = null;
		}
		else
		{
			WorldEntity? entity = getCurrentEntity.Entity;
			num2 = ((entity == null) ? ((float?)null) : ((Entity)entity).GetComponent<RoleElementComponent>()?.RoleElementEnergy);
		}
		float? num3 = num2;
		float? num4;
		if (getCurrentEntity == null)
		{
			num4 = null;
		}
		else
		{
			WorldEntity? entity2 = getCurrentEntity.Entity;
			num4 = ((entity2 == null) ? ((float?)null) : ((Entity)entity2).GetComponent<RoleElementComponent>()?.RoleElementEnergyMax);
		}
		float? num5 = num4;
		if (num3 == 0f && num == 0)
		{
			return true;
		}
		if (num3 > 0f && num3 < num5 && num == 2)
		{
			return true;
		}
		if (num3 >= num5 && num == 1)
		{
			return true;
		}
		return false;
	}
}
