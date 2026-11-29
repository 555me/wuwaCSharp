namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckInfrActivityExpT
{
	public ECheckSystemStateType Type { get; set; }

	public ECompare Compare { get; set; }

	public int Exp { get; set; }

	public ICheckInfrActivityExpT()
	{
		Type = ECheckSystemStateType.TrackMoonBuilding;
		Compare = ECompare.Eq;
		Exp = 0;
	}
}
