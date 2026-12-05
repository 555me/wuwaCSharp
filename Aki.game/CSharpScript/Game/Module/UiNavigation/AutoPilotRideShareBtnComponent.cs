using CSharpScript.Game.Module.AutoPilot;

namespace CSharpScript.Game.Module.UiNavigation;

public class AutoPilotRideShareBtnComponent : LongPressWithProgressComponent
{
	public AutoPilotRideShareBtnComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override float OnGetProgress()
	{
		return AutoPilotModel.Instance.RideShareBtnProgress;
	}
}
