namespace Aki.TDConfigMgr.Action;

public class IDisableMoveOperation_SetValue
{
	public EMoveOperationType Type;

	public bool Forward;

	public bool Back;

	public bool Left;

	public bool Right;

	public bool? ForceWalk;

	public bool? ForceJog;

	public bool? ForbidSprint;

	public bool? ForbidAndDisableSprint;

	public bool? ForbidAndDisableMotorcycleSprint;

	public bool? DisableClimbAndStep;
}
