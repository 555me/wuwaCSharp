namespace CSharpScript.Game.Module.Map.MapDefine;

public interface IMarkConfig
{
	int MarkId { get; }

	int TrackHudEnable { get; }

	float TrackAutoCancelDistance { get; }

	int? RelativeId { get; }

	int? RelativeDungeonId { get; }

	EMarkRelativeType? RelativeType { get; }

	EMarkRelativeSubType? RelativeSubType { get; }

	int? FogHide { get; }

	int AssociatedGameplayMarksLength { get; }

	int AssociatedGameplayMarks(int index);
}
