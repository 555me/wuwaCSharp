namespace CSharpScript.Game.Flow;

public interface ITalkItem
{
	int Id { get; set; }

	string Name { get; set; }

	int WhoId { get; set; }

	int TextId { get; set; }

	double? WaitTime { get; set; }

	IActionInfo[]? Actions { get; set; }

	ITalkOption[]? Options { get; set; }
}
