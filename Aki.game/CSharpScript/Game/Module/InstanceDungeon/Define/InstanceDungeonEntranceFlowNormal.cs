using System;
using CSharpScript.Game.Module.InstanceDungeon.InstanceDungeonViewModel;
using CSharpScript.Game.Ui;
using CSharpScript.Module.InstanceDungeon;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.InstanceDungeon.Define;

public class InstanceDungeonEntranceFlowNormal : InstanceDungeonEntranceFlowBase
{
	protected override void OnCreate()
	{
		AddStep(() =>
		{
			int entranceId = InstanceDungeonEntranceModel.Instance.EntranceId;
			InstanceDungeonViewModelBase instanceDungeonViewModelBase = null;
			instanceDungeonViewModelBase = ((entranceId != 9000) ? ((InstanceDungeonViewModelBase)new BaseInstanceDungeonViewModel()) : ((InstanceDungeonViewModelBase)new SolarSpeedInstanceDungeonViewModel()));
			UiManager.Instance.OpenView(EUiViewName.InstanceDungeonEntranceView, instanceDungeonViewModelBase);
		});
		AddStep(() =>
		{
			FormationController.Instance.OpenBattleTeamView(InstanceDungeonEntranceModel.Instance.InstanceId);
		});
		AddStep(() =>
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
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
