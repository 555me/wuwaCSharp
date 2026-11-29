namespace CSharpScript.Game.Module.UiNavigation;

public class InteractReleaseWithoutInterruptComponent : InteractReleaseComponent
{
	public InteractReleaseWithoutInterruptComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void HandleLogicAfterRefresh(UiNavigationViewHandle viewHandle)
	{
	}
}
