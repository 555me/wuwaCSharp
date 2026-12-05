namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IStartSlidePerformTypeT
{
	public ESlidePerformType Type { get; set; }

	public IStartSlidePerformTypeT()
	{
		Type = ESlidePerformType.SlopeSlide;
	}
}
