namespace CSharpScript.Game.Module.UiNavigation;

public class ScrollBarComponent : ScrollBarComponentBase
{
	public ScrollBarComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void HandleScrollBarChange(float value)
	{
		UiNavigationNewController.Instance.ScrollBarChangeSchedule(value);
	}
}
