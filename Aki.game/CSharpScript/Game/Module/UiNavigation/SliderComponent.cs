namespace CSharpScript.Game.Module.UiNavigation;

public class SliderComponent : HotKeyComponent
{
	private const float INTERVAL = 0.05f;

	private const float DEAD_AREA = 0.4f;

	public SliderComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected virtual void SetValue(float value)
	{
		UiNavigationNewController.Instance.SliderComponentSetValue(GetBindButtonTag(), value);
	}
}
