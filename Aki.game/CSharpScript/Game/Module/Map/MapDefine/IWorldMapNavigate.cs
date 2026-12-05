namespace CSharpScript.Game.Module.Map.MapDefine;

public interface IWorldMapNavigate
{
	int AreaId { get; }

	int? StateId { get; }

	int SortIndex { get; }

	int CountryId { get; }

	int MarkId { get; }

	EMarkType MarkType { get; }

	int MapConfigId { get; }
}
