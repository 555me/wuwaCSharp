using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Sheriff;

namespace CSharpScript.Game.Module.WorldMap.RegionalTerminal.Data;

public abstract class RegionalTerminalGameplayData
{
	public int Id;

	public int GameplayId;

	public int GroupId;

	public int SortId;

	public bool CloseTerminalWhenForwarding = true;

	public abstract ERedDotName? GetRedDotName();

	public abstract int GetRedDotId();

	public abstract bool GetRedDotState();

	public abstract void BarFunction();

	public abstract void TerminalFunction(Action<bool>? callback = null);

	public abstract bool GetShowState();

	public abstract bool GetLockState();

	public abstract IRegionalTerminalViewParams GetViewParams();

	public virtual List<TItem>? GetRewardPreviewList()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		AreaTerminal gameplayConfig = GetGameplayConfig();
		int rewardPreview = gameplayConfig.RewardPreview;
		if (rewardPreview == 0)
		{
			return null;
		}
		return RewardConfig.Instance.GetDropPackagePreviewItemList(rewardPreview);
	}

	protected AreaTerminal GetGameplayConfig()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		return RegionalTerminalConfig.Instance.GetAreaTerminalByGameplayId(Id).Value;
	}

	public void OnSelected()
	{
		if (GetRedDotName() == ERedDotName.SheriffMap)
		{
			SheriffController.Instance.ReadTerminalFirstOpenRedDot();
		}
	}
}
