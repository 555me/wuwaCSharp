namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckSystemStateTypeT
{
	public ECheckSystemStateType Type { get; set; }

	public ICheckSystemStateTypeT()
	{
		Type = ECheckSystemStateType.TrackMoonBuilding;
	}
}
