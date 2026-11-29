using System.Collections.Generic;

public interface IGraphNodeWithDependencies : IGraphNode
{
	HashSet<string> DependsOn { get; set; }

	HashSet<string> DependedOnBy { get; set; }

	bool Failed { get; set; }
}
