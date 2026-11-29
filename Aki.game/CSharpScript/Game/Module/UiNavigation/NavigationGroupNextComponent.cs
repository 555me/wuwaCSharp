namespace CSharpScript.Game.Module.UiNavigation;

public class NavigationGroupNextComponent : NavigationGroupNextComponentBase
{
	public NavigationGroupNextComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override ENavigationDirectionType GetDirection()
	{
		return ENavigationDirectionType.Right;
	}
}
