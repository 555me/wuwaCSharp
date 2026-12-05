using System;

namespace CSharpScript.Game.Module.InstanceDungeon;

public class PowerMagnificationRewardPopViewData
{
	public int SinglePowerCost { get; set; }

	public Action<int> RewardCallBack { get; set; }

	public Action? CloseCallBack { get; set; }

	public bool? NeedResetLevelPlayModelRewardFlag { get; set; }

	public string? Tip { get; set; }
}
