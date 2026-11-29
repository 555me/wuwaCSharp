using System;
using Cysharp.Threading.Tasks;

public interface IGraphNode
{
	Func<UniTask> Run { get; set; }

	int? Priority { get; set; }
}
