namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckLevelPlayStateT
{
	public ECondition Type { get; set; }

	public int LevelId { get; set; }

	public ECompare Compare { get; set; }

	public ELevelPlayState State { get; set; }

	public ICheckLevelPlayStateT()
	{
		Type = ECondition.CompareVar;
		LevelId = 0;
		Compare = ECompare.Eq;
		State = ELevelPlayState.Close;
	}
}
