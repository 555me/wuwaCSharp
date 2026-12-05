namespace Aki.TDConfigMgr.Action;

public class IAccelerateSkiConfig_SetValue
{
	public ESkiConfig Type;

	public ITargetEntityType Target;

	public int Duration;

	public int LimitSpeed;

	public int Acceleration;

	public int? InstantSpeed;
}
