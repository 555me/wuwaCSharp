using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISlidePerformStartT
{
	public TCommonTargetUnion SlideTarget { get; set; }

	public int SlideEntityId { get; set; }

	public ISlopeSlidePerformStartT SlidePerformConfig { get; set; }

	public ISlidePerformStartT()
	{
		SlideTarget = null;
		SlideEntityId = 0;
		SlidePerformConfig = null;
	}
}
