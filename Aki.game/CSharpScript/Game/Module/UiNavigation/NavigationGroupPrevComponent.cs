namespace CSharpScript.Game.Module.UiNavigation;

public class NavigationGroupPrevComponent : NavigationGroupPrevComponentBase
{
	public NavigationGroupPrevComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override ENavigationDirectionType GetDirection()
	{
		return ENavigationDirectionType.Left;
	}
}
