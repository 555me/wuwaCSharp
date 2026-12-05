namespace CSharpScript.Game.Module.UiNavigation;

public class NavigationGroupDownNextComponent : NavigationGroupNextComponentBase
{
	public NavigationGroupDownNextComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override ENavigationDirectionType GetDirection()
	{
		return ENavigationDirectionType.Down;
	}
}
