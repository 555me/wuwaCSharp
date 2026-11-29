using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IAttenuatedGamepadShake : IGamepadShakeConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IAttenuatedGamepadShake Instance;

	public override EGamepadShakeType Type => (EGamepadShakeType)Instance.Type;

	public virtual int CenterEntity => Instance.CenterEntity;

	public virtual bool IsFollowEntityMovement => Instance.IsFollowEntityMovement;

	public virtual string ForceFeedbackAttenuation => Instance.ForceFeedbackAttenuation;

	public virtual float Duration => Instance.Duration;

	public virtual bool IsLoop => Instance.IsLoop;

	public static IAttenuatedGamepadShake Create(Aki.UniverseEditor.Interface.Fbs.Action.IAttenuatedGamepadShake? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAttenuatedGamepadShake
		{
			Instance = instance.Value
		};
	}
}
