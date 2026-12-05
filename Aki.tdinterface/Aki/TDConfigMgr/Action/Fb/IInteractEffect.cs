using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IInteractEffect
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IInteractEffect Instance;

	public virtual EInteractEffectType Type => (EInteractEffectType)Instance.Type;

	public virtual float? DelayTime
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.DelayTime;
		}
	}

	public static IInteractEffect Create(Aki.UniverseEditor.Interface.Fbs.Action.IInteractEffect? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IInteractEffect
		{
			Instance = instance.Value
		};
	}
}
