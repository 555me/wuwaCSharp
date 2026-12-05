using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SolarisSpeed;

public class SolarSpeedActivitySubViewData : ISolarSpeedActivitySubViewData
{
	public string RewardTextId { get; set; }

	public string ButtonTextId { get; set; }

	public Func<bool> RewardRedDotStateGetter { get; set; }

	public Func<bool> ConfirmRedDotStateGetter { get; set; }

	public Func<string> RewardProgressCurrentGetter { get; set; }

	public string RewardProgressTextId { get; set; }

	public string RewardProgressTotal { get; set; }
}
