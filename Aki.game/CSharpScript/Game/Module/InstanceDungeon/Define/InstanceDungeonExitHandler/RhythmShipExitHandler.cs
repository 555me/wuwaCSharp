using System;
using Aki.Config;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.InstanceDungeon.Define.InstanceDungeonExitHandler;

public class RhythmShipExitHandler : InstanceDungeonExitHandlerBase
{
	public override bool Checker()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (!GameModeController.Instance.IsInInstance())
		{
			return false;
		}
		int instanceId = CreatureModel.Instance.GetInstanceId();
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		if (config.HasValue)
		{
			InstanceDungeon value = config.Value;
			if (value.InstSubType == 53)
			{
				return true;
			}
		}
		return false;
	}

	public override void HandleExit(InstanceDungeonExitHandlerData? data)
	{
		UiManager.Instance.OpenView(EUiViewName.RhythmShipPauseView);
	}
}
