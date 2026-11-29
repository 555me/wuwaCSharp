namespace CSharpScript.Game.Module.Map.Mark;

public class MarkItemData : IMarkItemData
{
	public int[]? ShowRange { get; set; }

	public string? MarkPic { get; set; }

	public int? ShowPriority { get; set; }

	public float? Scale { get; set; }

	public float? CornerScale { get; set; }
}
