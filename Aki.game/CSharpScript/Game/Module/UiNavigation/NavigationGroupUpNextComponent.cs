namespace CSharpScript.Game.Module.UiNavigation;

public class NavigationGroupUpNextComponent : NavigationGroupNextComponentBase
{
	public NavigationGroupUpNextComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override ENavigationDirectionType GetDirection()
	{
		return ENavigationDirectionType.Up;
	}
}
