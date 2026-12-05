using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Role;

public class PinballRoleLevelUpButtonItemData : IPinballRoleLevelUpButtonItemData
{
	public int Times { get; set; }

	public bool IsToMaxLevel { get; set; }

	public Action<int> ConfirmDelegate { get; set; }

	public ICostData CostItemData { get; set; }
}
