using System;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckInputAction : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0)
		{
			Log.Instance.Error((ELogModule)120, (ELogAuthor)16, "配置错误！条件的参数不应该为空", new ReadOnlySpan<(string, object)>(("inConditionInfo.Id", (object)inConditionInfo.Id)));
			return false;
		}
		string limitParams = inConditionInfo.GetLimitParams("Action");
		string limitParams2 = inConditionInfo.GetLimitParams("Kind");
		EActionKind eActionKind = ((limitParams2 != null) ? ((EActionKind)int.Parse(limitParams2)) : ((EActionKind)0));
		if (limitParams != null)
		{
			switch (eActionKind)
			{
			case (EActionKind)0:
				break;
			case EActionKind.ActionInput:
				if (!actionMappings.HasField(limitParams))
				{
					Log.Instance.Error((ELogModule)120, (ELogAuthor)16, $"配置错误！条件{inConditionInfo.Id}的Kind配了{(int)eActionKind}(操作映射)，但{limitParams}不是操作映射", default(ReadOnlySpan<(string, object)>));
					return false;
				}
				return limitParams == InputDistributeController.Instance.GetCurrentActionName();
			case EActionKind.AxisInput:
				if (!axisMappings.HasField(limitParams))
				{
					Log.Instance.Error((ELogModule)120, (ELogAuthor)16, $"配置错误！条件{inConditionInfo.Id}的Kind配了{(int)eActionKind}(轴映射)，但{limitParams}用不是轴映射", default(ReadOnlySpan<(string, object)>));
					return false;
				}
				return limitParams == InputDistributeController.Instance.GetCurrentAxisName();
			default:
				Log.Instance.Error((ELogModule)120, (ELogAuthor)16, $"配置错误！条件{inConditionInfo.Id}的Kind参数不符合条件类型{ELevelGeneralCondition.CheckInputAction}的定义", default(ReadOnlySpan<(string, object)>));
				return false;
			}
		}
		Log.Instance.Error((ELogModule)120, (ELogAuthor)16, $"配置错误！条件{inConditionInfo.Id}的参数不符合条件类型{ELevelGeneralCondition.CheckInputAction}的定义", default(ReadOnlySpan<(string, object)>));
		return false;
	}
}
