using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IOnetimeGamepadShake : IGamepadShakeConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IOnetimeGamepadShake Instance;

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

	public virtual string? GamepadShakeTag => Instance.GamepadShakeTag;

	public static IOnetimeGamepadShake Create(Aki.UniverseEditor.Interface.Fbs.Action.IOnetimeGamepadShake? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IOnetimeGamepadShake
		{
			Instance = instance.Value
		};
	}
}
