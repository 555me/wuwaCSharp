namespace Aki.TDConfigMgr.Action;

public class IAttenuatedGamepadShake_SetValue
{
	public EGamepadShakeType Type;

	public int CenterEntity;

	public bool IsFollowEntityMovement;

	public string ForceFeedbackAttenuation;

	public float Duration;

	public bool IsLoop;
}
