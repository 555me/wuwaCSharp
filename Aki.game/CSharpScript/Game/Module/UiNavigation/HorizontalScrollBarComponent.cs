namespace CSharpScript.Game.Module.UiNavigation;

public class HorizontalScrollBarComponent : ScrollBarComponentBase
{
	private const float SCROLL_COEFFICIENT = 4.5f;

	public HorizontalScrollBarComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void HandleScrollBarChange(float value)
	{
		UiNavigationNewController.Instance.HorizontalScrollBarChangeSchedule((0f - value) * 4.5f);
	}
}
