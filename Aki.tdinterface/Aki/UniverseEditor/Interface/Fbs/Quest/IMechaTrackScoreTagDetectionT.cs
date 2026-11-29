namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IMechaTrackScoreTagDetectionT
{
	public EMechaTrackScoreDetectionType Type { get; set; }

	public IMechaTrackScoreTagDetectionT()
	{
		Type = EMechaTrackScoreDetectionType.StuntAction;
	}
}
