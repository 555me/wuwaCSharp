namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckHandBookPageCompleteT
{
	public ECheckSystemStateType Type { get; set; }

	public int Id { get; set; }

	public bool IsComplete { get; set; }

	public ICheckHandBookPageCompleteT()
	{
		Type = ECheckSystemStateType.TrackMoonBuilding;
		Id = 0;
		IsComplete = false;
	}
}
