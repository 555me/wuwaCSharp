using System;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventToggleScanSplineEffect : LevelEventBase
{
	public LevelEventToggleScanSplineEffect(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Invalid comparison between Unknown and I4
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Invalid comparison between Unknown and I4
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Invalid comparison between Unknown and I4
		if (inParams == null)
		{
			Log.Instance.Error((ELogModule)10, (ELogAuthor)32, "参数配置错误", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (context.Type != EGeneralContextType.GeneralLogicTree)
		{
			goto IL_0062;
		}
		GeneralLogicTreeContext obj = context as GeneralLogicTreeContext;
		if (obj == null || (int)obj.BtType != 1)
		{
			GeneralLogicTreeContext obj2 = context as GeneralLogicTreeContext;
			if (obj2 == null || (int)obj2.BtType != 5)
			{
				goto IL_0062;
			}
		}
		goto IL_007e;
		IL_0062:
		Log.Instance.Error((ELogModule)10, (ELogAuthor)32, "该事件仅用于任务/回顾任务行为树内配置", default(ReadOnlySpan<(string, object)>));
		goto IL_007e;
		IL_007e:
		GeneralLogicTreeContext generalLogicTreeContext = context as GeneralLogicTreeContext;
		ToggleScanSplineEffect val = (ToggleScanSplineEffect)(object)((inParams is ToggleScanSplineEffect) ? inParams : null);
		ETraceSplineOptionType type = val.Type;
		if ((int)type != 0)
		{
			if ((int)type == 1)
			{
				ICloseTraceSpline val2 = (ICloseTraceSpline)(object)((val is ICloseTraceSpline) ? val : null);
				QuestNewController.Instance.RemoveQuestTraceEffect(generalLogicTreeContext.TreeConfigId, val2.SplineEntityId);
			}
		}
		else
		{
			IOpenTraceSpline val3 = (IOpenTraceSpline)(object)((val is IOpenTraceSpline) ? val : null);
			QuestNewController.Instance.AddQuestTraceEffect(generalLogicTreeContext.TreeConfigId, val3.Duration, val3.SplineEntityId);
		}
	}
}
