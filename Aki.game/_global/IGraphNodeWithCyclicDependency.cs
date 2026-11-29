public interface IGraphNodeWithCyclicDependency
{
	bool HasCycle => true;

	string[] Cycle { get; set; }
}
