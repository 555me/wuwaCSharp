using CSharpScript.Game.Module.Map.MapDefine;

public interface IMapMarkOperation : IMapOperation
{
	EMarkType MarkType { get; set; }

	int? MarkId { get; set; }
}
