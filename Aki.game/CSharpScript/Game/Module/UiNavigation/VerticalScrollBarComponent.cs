namespace CSharpScript.Game.Module.UiNavigation;

public class VerticalScrollBarComponent : ScrollBarComponentBase
{
	private const float SCROLL_COEFFICIENT = 4.5f;

	public VerticalScrollBarComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void HandleScrollBarChange(float value)
	{
		UiNavigationNewController.Instance.VerticalScrollBarChangeSchedule(value * 4.5f);
	}
}
