using Aki.TDConfigMgr.Action;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.LevelGamePlay.Hourglass;
using CSharpScript.Game.LevelGamePlay.ItemInspect;
using CSharpScript.Game.LevelGamePlay.SceneInspection;
using CSharpScript.Game.Module.Interaction;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.Plot.FlowActions;

public class FlowActionOpenSimpleGameplay : FlowActionBase
{
	protected override void OnExecute()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between Unknown and I4
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Invalid comparison between Unknown and I4
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Invalid comparison between Unknown and I4
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Expected Obj, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Invalid comparison between Unknown and I4
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Invalid comparison between Unknown and I4
		//IL_00ec: Expected Obj, but got Unknown
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Expected Obj, but got Unknown
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected Obj, but got Unknown
		ActionParams val = ActionInfo.Params;
		OpenSimpleGameplay val2 = (OpenSimpleGameplay)(object)((val is OpenSimpleGameplay) ? val : null);
		if (val2 == null)
		{
			return;
		}
		ESimpleGameplayType type = val2.GameplayConfig.Type;
		if ((int)type <= 19)
		{
			if ((int)type != 13)
			{
				if ((int)type != 19)
				{
					return;
				}
				IDaemonHack val3 = (IDaemonHack)val2.GameplayConfig;
				GolemHackingController.Instance.OpenGameplayViewByPlot(val3.Ids, (bool result) =>
				{
					if (result)
					{
						FinishExecute(isSuccess: true);
					}
				}, val3.FinishOnClose == true);
			}
			else
			{
				ItemInspectController.Instance.OpenItemInspect((IItemInspection)val2.GameplayConfig, TsInteractionUtils.RegisterOpenViewName, (bool _) =>
				{
					FinishExecute(isSuccess: true);
				});
			}
		}
		else if ((int)type != 25)
		{
			if ((int)type == 26)
			{
				PlotContext context = PlotContext.Create(Context.FlowIncId, Context.Context?.SubType);
				CheckInteractionOpenParam param = new CheckInteractionOpenParam
				{
					Config = (ISceneInspection)val2.GameplayConfig,
					Context = context
				};
				UiManager.Instance.OpenViewByPlot(EUiViewName.CheckInteractionView, param);
				FinishExecute(isSuccess: true);
			}
		}
		else
		{
			QteHourglassModel.Instance.OpenGameplay((IQteHourglass)val2.GameplayConfig);
			FinishExecute(isSuccess: true);
		}
	}

	protected override void OnInterruptExecute()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		ActionParams val = ActionInfo.Params;
		if ((int)((OpenSimpleGameplay)((val is OpenSimpleGameplay) ? val : null)).GameplayConfig.Type == 13)
		{
			ItemInspectController.Instance.InterruptItemInspect();
		}
	}
}
