using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SolarisSpeed;

public interface ISolarSpeedActivitySubViewData
{
	string RewardTextId { get; set; }

	string ButtonTextId { get; set; }

	Func<bool> RewardRedDotStateGetter { get; set; }

	Func<bool> ConfirmRedDotStateGetter { get; set; }

	Func<string> RewardProgressCurrentGetter { get; set; }

	string RewardProgressTextId { get; set; }

	string RewardProgressTotal { get; set; }
}
