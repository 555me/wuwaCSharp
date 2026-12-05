using System;
using CSharpScript.Game.Module.InstanceDungeon.InstanceDungeonViewModel;
using CSharpScript.Game.Ui;
using CSharpScript.Module.InstanceDungeon;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.InstanceDungeon.Define;

public class InstanceDungeonEntranceFlowMowingRisk : InstanceDungeonEntranceFlowBase
{
	protected override void OnCreate()
	{
		AddStep(() =>
		{
			MowingRiskInstanceDungeonViewModel param = new MowingRiskInstanceDungeonViewModel();
			UiManager.Instance.OpenView(EUiViewName.InstanceDungeonEntranceView, param);
		});
		AddStep(() =>
		{
			FormationController.Instance.OpenBattleTeamView(InstanceDungeonEntranceModel.Instance.InstanceId);
		});
		AddStep(() =>
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			UniTaskExtensions.ContinueWith<bool>(InstanceDungeonEntranceController.Instance.EnterInstanceDungeon(), (Action<bool>)((bool result) =>
			{
				FormationController.Instance.CloseBattleTeamView();
				if (result)
				{
					Reset();
				}
				else
				{
					RevertStep();
				}
			}));
		});
	}
}
