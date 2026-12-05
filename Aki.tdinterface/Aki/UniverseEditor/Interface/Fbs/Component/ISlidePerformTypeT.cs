using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISlidePerformTypeT
{
	public ESlidePerformType Type { get; set; }

	public ISlidePerformTypeT()
	{
		Type = ESlidePerformType.SlopeSlide;
	}
}
