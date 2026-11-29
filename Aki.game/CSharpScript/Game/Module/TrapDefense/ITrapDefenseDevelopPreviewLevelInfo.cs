namespace CSharpScript.Game.Module.TrapDefense;

public interface ITrapDefenseDevelopPreviewLevelInfo
{
	int Id { get; set; }

	bool IsCurLevel { get; set; }

	bool? NeedAlpha { get; set; }
}
