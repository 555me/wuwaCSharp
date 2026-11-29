namespace CSharpScript.Game.Module.UiNavigation;

public class StaticJoyStickRightComponent : StaticJoyStickComponentBase
{
	public StaticJoyStickRightComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
		Pivot = Vector2D.Create(0.9900000095367432, 0.5);
	}
}
