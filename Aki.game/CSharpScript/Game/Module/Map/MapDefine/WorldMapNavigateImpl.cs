namespace CSharpScript.Game.Module.Map.MapDefine;

public class WorldMapNavigateImpl : IWorldMapNavigate
{
	public int AreaId { get; set; }

	public int? StateId { get; set; }

	public int CountryId { get; set; }

	public int MarkId { get; set; }

	public EMarkType MarkType { get; set; }

	public int SortIndex { get; set; }

	public int MapConfigId { get; set; }
}
