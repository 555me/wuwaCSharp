namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public class IFrequencyDetectAiLineConfigT
{
	public EFrequencyDetectLineOwner Type { get; set; }

	public int Batch { get; set; }

	public string LineId { get; set; }

	public float TrackStayDuration { get; set; }

	public float StartDelay { get; set; }

	public float PaintSpeed { get; set; }

	public IFrequencyDetectAiLineConfigT()
	{
		Type = EFrequencyDetectLineOwner.AI;
		Batch = 0;
		LineId = null;
		TrackStayDuration = 0f;
		StartDelay = 0f;
		PaintSpeed = 0f;
	}
}
