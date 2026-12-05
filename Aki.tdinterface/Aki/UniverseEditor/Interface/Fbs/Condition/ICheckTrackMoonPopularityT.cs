namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckTrackMoonPopularityT
{
	public ECheckSystemStateType Type { get; set; }

	public ECompare Compare { get; set; }

	public int Popularity { get; set; }

	public ICheckTrackMoonPopularityT()
	{
		Type = ECheckSystemStateType.TrackMoonBuilding;
		Compare = ECompare.Eq;
		Popularity = 0;
	}
}
