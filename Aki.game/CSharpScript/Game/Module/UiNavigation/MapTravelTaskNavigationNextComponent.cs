using Aki.Config;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.UiNavigation;

public class MapTravelTaskNavigationNextComponent : NavigationGroupNextComponent
{
	public MapTravelTaskNavigationNextComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void JumpToNextGroupListener()
	{
		EventSystem.Instance.Emit(EEventName.MapTravelTaskNavigationNext);
	}

	protected override void OnRelease(HotKeyMap config)
	{
		EventSystem.Instance.Emit(EEventName.MapTravelTaskNavigationNext);
	}
}
