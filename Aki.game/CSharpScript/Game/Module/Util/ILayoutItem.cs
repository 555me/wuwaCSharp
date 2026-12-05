namespace CSharpScript.Game.Module.Util;

public interface ILayoutItem<TILayoutItemItem>
{
	object Key { get; set; }

	TILayoutItemItem? Value { get; set; }
}
