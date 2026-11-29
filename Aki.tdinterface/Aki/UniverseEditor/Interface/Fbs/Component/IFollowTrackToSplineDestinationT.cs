namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFollowTrackToSplineDestinationT
{
	public EFollowTrackEndType Type { get; set; }

	public string ChangeSelfState { get; set; }

	public IFollowTrackToSplineDestinationT()
	{
		Type = EFollowTrackEndType.ToStart;
		ChangeSelfState = null;
	}
}
