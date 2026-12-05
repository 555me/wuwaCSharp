using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Role;

public interface IPinballRoleAttributeTabItemData
{
	EPinballRoleAttributeTabIndex TabIndex { get; set; }

	bool IsSelected { get; set; }

	Action<EPinballRoleAttributeTabIndex> OnSelectedDelegate { get; set; }
}
