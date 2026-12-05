using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Component;

public class ISlopeSlidePerform_SetValue
{
	public ESlidePerformType Type;

	public int? TriggerLandingDistance;

	public int? FallbackLandingPointId;

	public bool? IsAllowJump;
}
