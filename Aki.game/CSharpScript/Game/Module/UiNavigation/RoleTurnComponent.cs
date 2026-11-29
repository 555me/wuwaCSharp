using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.UiNavigation;

public class RoleTurnComponent : RoleInteractComponentBase
{
	public RoleTurnComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnInputAxis(string axisName, float value)
	{
		EventSystem.Instance.Emit(EEventName.NavigationTriggerRoleTurn, value);
	}
}
