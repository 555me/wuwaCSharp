namespace CSharpScript.Game.Flow;

public interface IFlowInfo
{
	int Id { get; set; }

	string Name { get; set; }

	bool? _folded { get; set; }

	int StateGenId { get; set; }

	IStateInfo[] States { get; set; }
}
