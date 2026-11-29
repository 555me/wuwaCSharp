using System;
using Cysharp.Threading.Tasks;

public interface IMapOperation
{
	string? OpName { get; set; }

	EMapOperationType Type { get; }

	Func<bool> IsValidate { get; }

	Func<UniTask> Execute { get; }
}
