namespace CSharpScript.Game.Flow;

public interface ITalkOption
{
	int TextId { get; set; }

	IActionInfo[] Actions { get; set; }
}
