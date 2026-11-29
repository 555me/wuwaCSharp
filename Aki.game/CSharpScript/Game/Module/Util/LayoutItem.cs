namespace CSharpScript.Game.Module.Util;

public class LayoutItem<TLayoutItemItem> : ILayoutItem<TLayoutItemItem>
{
	public object Key { get; set; }

	public TLayoutItemItem? Value { get; set; }
}
