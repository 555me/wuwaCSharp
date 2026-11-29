namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFollowTrackToStartT
{
	public EFollowTrackEndType Type { get; set; }

	public IFollowTrackToStartT()
	{
		Type = EFollowTrackEndType.ToStart;
	}
}
