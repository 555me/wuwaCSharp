namespace CSharpScript.Game.Module.UiNavigation;

public class StaticJoyStickLeftComponent : StaticJoyStickComponentBase
{
	public StaticJoyStickLeftComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
		Pivot = Vector2D.Create(0.009999999776482582, 0.5);
	}
}
