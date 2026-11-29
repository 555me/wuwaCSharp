using CSharpScript.Game.Module.MapRogue;

namespace CSharpScript.Game.Ui;

public class ViewHotKeyHandleRoleRootView : ViewHotKeyHandle
{
	public ViewHotKeyHandleRoleRootView(IOpenAndCloseViewHotKey parameters)
		: base(parameters)
	{
	}

	protected override bool SpecialConditionCheck()
	{
		if (MapRogueController.Instance.CheckInMapRogueInstance())
		{
			return false;
		}
		return true;
	}
}
