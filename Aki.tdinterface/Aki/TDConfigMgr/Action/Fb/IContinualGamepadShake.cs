using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IContinualGamepadShake : IGamepadShakeConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IContinualGamepadShake Instance;

	public override EGamepadShakeType Type => (EGamepadShakeType)Instance.Type;

	public virtual bool? IsIgnoreTimeDilation
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsIgnoreTimeDilation;
		}
	}

	public virtual float Duration => Instance.Duration;

	public virtual bool IsLoop => Instance.IsLoop;

	public virtual string? GamepadShakeTag => Instance.GamepadShakeTag;

	public static IContinualGamepadShake Create(Aki.UniverseEditor.Interface.Fbs.Action.IContinualGamepadShake? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IContinualGamepadShake
		{
			Instance = instance.Value
		};
	}
}
