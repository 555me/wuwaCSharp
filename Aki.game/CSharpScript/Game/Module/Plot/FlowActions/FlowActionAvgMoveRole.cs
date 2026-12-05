using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.Plot.Avg;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.Plot.FlowActions;

public class FlowActionAvgMoveRole : FlowActionBase
{
	protected override void OnExecute()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		ActionParams val = ActionInfo.Params;
		AvgMoveRole val2 = (AvgMoveRole)(object)((val is AvgMoveRole) ? val : null);
		AvgTalkerMoveActionContext context = new AvgTalkerMoveActionContext
		{
			CharacterId = val2.RoleId,
			AnimationType = val2.AnimationType,
			TargetPosition = val2.TargetPosition,
			EaseCurve = val2.EaseCurve
		};
		if (ActionInfo.Async == true)
		{
			UniTaskExtensions.Forget(PlotModel.Instance.PlotAvg.AvgCharacterMoveAsync(context));
			FinishExecute(isSuccess: true);
		}
		else
		{
			UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(PlotModel.Instance.PlotAvg.AvgCharacterMoveAsync(context), (Action)(() =>
			{
				FinishExecute(isSuccess: true);
			})));
		}
	}
}
