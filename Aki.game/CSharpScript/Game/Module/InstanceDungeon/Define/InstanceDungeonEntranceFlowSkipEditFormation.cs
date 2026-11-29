using System;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.InstanceDungeon.Define;

public class InstanceDungeonEntranceFlowSkipEditFormation : InstanceDungeonEntranceFlowBase
{
	protected override void OnCreate()
	{
		AddStep(() =>
		{
			UiManager.Instance.OpenView(EUiViewName.InstanceDungeonEntranceView);
		});
		AddStep(() =>
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			UniTaskExtensions.ContinueWith<bool>(InstanceDungeonEntranceController.Instance.EnterInstanceDungeonByAutoRole(), (Action<bool>)((bool result) =>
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
