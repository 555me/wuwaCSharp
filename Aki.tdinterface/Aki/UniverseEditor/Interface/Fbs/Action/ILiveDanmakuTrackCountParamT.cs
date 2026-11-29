namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILiveDanmakuTrackCountParamT
{
	public ELiveParamType Type { get; set; }

	public int TrackCount { get; set; }

	public ILiveDanmakuTrackCountParamT()
	{
		Type = ELiveParamType.Heat;
		TrackCount = 0;
	}
}
