public class GraphNodeWithCyclicDependency : IGraphNodeWithCyclicDependency
{
	public bool HasCycle { get; set; }

	public string[] Cycle { get; set; } = new string[0];
}
