namespace CSharpScript.Game.Module.UiNavigation;

public class NavigationGroupRightPrevComponent : NavigationGroupPrevComponentBase
{
	public NavigationGroupRightPrevComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override ENavigationDirectionType GetDirection()
	{
		return ENavigationDirectionType.Right;
	}
}
