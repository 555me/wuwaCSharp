using Aki.Config;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.UiNavigation;

public class RoleResetComponent : RoleInteractComponentBase
{
	public RoleResetComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnPress(HotKeyMap config)
	{
		EventSystem.Instance.Emit(EEventName.NavigationTriggerRoleReset);
	}
}
