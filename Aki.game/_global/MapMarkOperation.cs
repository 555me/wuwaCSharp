using System;
using CSharpScript.Game.Module.Map.MapDefine;
using Cysharp.Threading.Tasks;

public class MapMarkOperation : IMapMarkOperation, IMapOperation
{
	public string? OpName { get; set; }

	public EMapOperationType Type { get; set; }

	public Func<bool> IsValidate { get; set; }

	public Func<UniTask> Execute { get; set; }

	public EMarkType MarkType { get; set; }

	public int? MarkId { get; set; }
}
