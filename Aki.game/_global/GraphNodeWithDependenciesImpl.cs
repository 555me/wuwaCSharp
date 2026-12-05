using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;

public class GraphNodeWithDependenciesImpl : IGraphNodeWithDependencies, IGraphNode
{
	public Func<UniTask> Run { get; set; }

	public int? Priority { get; set; }

	public HashSet<string> DependsOn { get; set; }

	public HashSet<string> DependedOnBy { get; set; }

	public bool Failed { get; set; }
}
