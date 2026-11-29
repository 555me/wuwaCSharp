using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Role;

public interface IPinballRoleLevelUpButtonItemData
{
	int Times { get; set; }

	bool IsToMaxLevel { get; set; }

	Action<int> ConfirmDelegate { get; set; }

	ICostData CostItemData { get; set; }
}
