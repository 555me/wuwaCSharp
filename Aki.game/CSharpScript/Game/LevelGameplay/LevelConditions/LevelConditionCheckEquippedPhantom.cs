using System;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckEquippedPhantom : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0)
		{
			Log.Instance.Error((ELogModule)123, (ELogAuthor)16, "配置错误！条件的参数不应该为空", new ReadOnlySpan<(string, object)>(("inConditionInfo.Id", (object)inConditionInfo.Id)));
			return false;
		}
		int num = int.Parse(inConditionInfo.GetLimitParams("声骸位置"));
		int num2 = int.Parse(inConditionInfo.GetLimitParams("是否装备"));
		switch (num)
		{
		default:
			Log.Instance.Error((ELogModule)123, (ELogAuthor)16, $"配置错误！条件{inConditionInfo.Id}的声骸位置值的范围是[{1}-{5}]", default(ReadOnlySpan<(string, object)>));
			return false;
		case 0:
		case 1:
		case 2:
		case 3:
		case 4:
		case 5:
		{
			if (num2 != 0 && num2 != 1)
			{
				Log.Instance.Error((ELogModule)123, (ELogAuthor)16, $"配置错误！条件{inConditionInfo.Id}的是否装备应该是0或1", default(ReadOnlySpan<(string, object)>));
				return false;
			}
			FormationData currentFormationData = FormationModel.Instance.CurrentFormationData;
			if (currentFormationData == null)
			{
				return false;
			}
			int valueOrDefault = currentFormationData.CurrentRoleConfigId.GetValueOrDefault();
			if (valueOrDefault == 0)
			{
				return false;
			}
			int equipByIndex = PhantomBattleController.Instance.GetEquipByIndex(valueOrDefault, num - 1);
			return num2 != 0 == (equipByIndex != 0);
		}
		}
	}
}
