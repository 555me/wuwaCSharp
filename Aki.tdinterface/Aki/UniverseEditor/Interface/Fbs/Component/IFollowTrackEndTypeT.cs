namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFollowTrackEndTypeT
{
	public EFollowTrackEndType Type { get; set; }

	public IFollowTrackEndTypeT()
	{
		Type = EFollowTrackEndType.ToStart;
	}
}
