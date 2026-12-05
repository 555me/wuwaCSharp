namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IMechaTrackScoreStuntActionT
{
	public EMechaTrackScoreDetectionType Type { get; set; }

	public IMechaTrackScoreStuntActionT()
	{
		Type = EMechaTrackScoreDetectionType.StuntAction;
	}
}
