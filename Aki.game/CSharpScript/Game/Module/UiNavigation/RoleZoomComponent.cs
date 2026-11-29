using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.UiNavigation;

public class RoleZoomComponent : RoleInteractComponentBase
{
	public RoleZoomComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnInputAxis(string axisName, float value)
	{
		EventSystem.Instance.Emit(EEventName.NavigationTriggerRoleZoom, axisName, value);
	}
}
