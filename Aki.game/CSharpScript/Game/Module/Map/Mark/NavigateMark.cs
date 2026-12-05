using CSharpScript.Game.Module.Map.MapDefine;

namespace CSharpScript.Game.Module.Map.Mark;

public class NavigateMark
{
	public required int MarkId;

	public required EMarkType MarkType;

	public float? Height;

	public bool? Focal;

	public bool? FocusTween;

	public int? GamePlayId;

	public string? ExploreTypeName;

	public bool? NeedTempShow;
}
