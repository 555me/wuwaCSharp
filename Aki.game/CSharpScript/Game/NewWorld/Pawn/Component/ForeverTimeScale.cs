namespace CSharpScript.Game.NewWorld.Pawn.Component;

public class ForeverTimeScale(int priority, float timeDilation, ETimeScaleSourceType sourceType, ETimeScaleSourceGroup sourceTypeGroup, int id)
{
	public readonly int Priority = priority;

	public readonly float TimeDilation = timeDilation;

	public readonly ETimeScaleSourceType SourceType = sourceType;

	public readonly ETimeScaleSourceGroup SourceTypeGroup = sourceTypeGroup;

	public readonly int Id = id;

	public bool MarkDelete;

	public double EndTime => -1.0;
}
