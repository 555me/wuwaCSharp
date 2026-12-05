using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.UiNavigation;

public class RoleLookUpComponent : RoleInteractComponentBase
{
	public RoleLookUpComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnInputAxis(string axisName, float value)
	{
		EventSystem.Instance.Emit(EEventName.NavigationTriggerRoleLookUp, value);
	}
}
