namespace CSharpScript.Game.Module.Map.Mark;

public interface IMarkItemData
{
	int[]? ShowRange { get; set; }

	string? MarkPic { get; set; }

	int? ShowPriority { get; set; }

	float? Scale { get; set; }

	float? CornerScale { get; set; }
}
