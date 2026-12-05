using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISlopeSlidePerformT
{
	public ESlidePerformType Type { get; set; }

	public int TriggerLandingDistance { get; set; }

	public int FallbackLandingPointId { get; set; }

	public bool IsAllowJump { get; set; }

	public byte NullMask { get; set; }

	public ISlopeSlidePerformT()
	{
		Type = ESlidePerformType.SlopeSlide;
		TriggerLandingDistance = 0;
		FallbackLandingPointId = 0;
		IsAllowJump = false;
		NullMask = 0;
	}
}
