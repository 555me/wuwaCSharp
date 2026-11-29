namespace Aki.TDConfigMgr.Action;

public class IActorTurnTo_SetValue
{
	public int ActorIndex;

	public IActorTurnToData Target;

	public float? DelayTime;

	public bool? UseLookAtForSmallAngle;

	public bool? UpdatePosCache;
}
