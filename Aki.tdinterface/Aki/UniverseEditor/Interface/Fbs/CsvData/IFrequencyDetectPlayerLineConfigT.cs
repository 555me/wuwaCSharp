namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public class IFrequencyDetectPlayerLineConfigT
{
	public EFrequencyDetectLineOwner Type { get; set; }

	public int Batch { get; set; }

	public string LineId { get; set; }

	public float TrackStayDuration { get; set; }

	public IFrequencyDetectPlayerLineConfigT()
	{
		Type = EFrequencyDetectLineOwner.AI;
		Batch = 0;
		LineId = null;
		TrackStayDuration = 0f;
	}
}
