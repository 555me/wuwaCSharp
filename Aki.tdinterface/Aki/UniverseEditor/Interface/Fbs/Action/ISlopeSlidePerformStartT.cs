namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISlopeSlidePerformStartT
{
	public ESlidePerformType Type { get; set; }

	public string SlopeSlidePerformDaPath { get; set; }

	public ISlopeSlidePerformStartT()
	{
		Type = ESlidePerformType.SlopeSlide;
		SlopeSlidePerformDaPath = null;
	}
}
