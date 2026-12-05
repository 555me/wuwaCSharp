namespace Aki.TDConfigMgr.Action;

public class IAirPassageMove_SetValue
{
	public ESplineMovePattern Type;

	public float? MaxOffsetDistance;

	public bool? IsOneWay;

	public float? LayerVerticalLimit;

	public bool? DynamicGravity;

	public float? GravitySwitchAngularVelocity;

	public int? AutoExitDistance;

	public IAirPassageMoveLimit? Limit;
}
