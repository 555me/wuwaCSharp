namespace CSharpScript.Game.Module.UiNavigation;

public class NavigationGroupLeftNextComponent : NavigationGroupNextComponentBase
{
	public NavigationGroupLeftNextComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override ENavigationDirectionType GetDirection()
	{
		return ENavigationDirectionType.Left;
	}
}
