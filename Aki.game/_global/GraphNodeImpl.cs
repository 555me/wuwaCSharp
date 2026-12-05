using System;
using Cysharp.Threading.Tasks;

public class GraphNodeImpl : IGraphNode
{
	public Func<UniTask> Run { get; set; }

	public int? Priority { get; set; }
}
