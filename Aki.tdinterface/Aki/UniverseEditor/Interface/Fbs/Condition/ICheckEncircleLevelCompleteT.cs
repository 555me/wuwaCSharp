namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckEncircleLevelCompleteT
{
	public ECheckSystemStateType Type { get; set; }

	public int EncircleLevelId { get; set; }

	public bool IsCompleted { get; set; }

	public ICheckEncircleLevelCompleteT()
	{
		Type = ECheckSystemStateType.TrackMoonBuilding;
		EncircleLevelId = 0;
		IsCompleted = false;
	}
}
