using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Role;

public interface IPinballRoleHeadItemData
{
	PinballRoleConfig RoleConfig { get; set; }

	bool IsSelected { get; set; }

	bool IsLocked { get; set; }

	bool IsTrail { get; set; }

	bool NeedRedDot { get; set; }
}
