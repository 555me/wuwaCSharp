namespace CSharpScript.Game.Flow;

public interface IActionInfo
{
	string Name { get; set; }

	bool? Async { get; set; }

	object? Params { get; set; }
}
