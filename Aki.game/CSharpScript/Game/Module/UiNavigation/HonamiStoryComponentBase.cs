namespace CSharpScript.Game.Module.UiNavigation;

public class HonamiStoryComponentBase : HotKeyComponent
{
	protected HonamiStoryGamepadLogicController? Logic => HonamiStoryModel.Instance.GetGamepadLogic();

	public HonamiStoryComponentBase(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}
}
