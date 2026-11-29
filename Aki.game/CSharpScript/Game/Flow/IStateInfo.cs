namespace CSharpScript.Game.Flow;

public interface IStateInfo
{
	int Id { get; set; }

	string Name { get; set; }

	bool? _folded { get; set; }

	IActionInfo[] Actions { get; set; }
}
