using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Role;

public class PinballRoleAttributeTabItemData : IPinballRoleAttributeTabItemData
{
	public EPinballRoleAttributeTabIndex TabIndex { get; set; }

	public bool IsSelected { get; set; }

	public Action<EPinballRoleAttributeTabIndex> OnSelectedDelegate { get; set; }
}
