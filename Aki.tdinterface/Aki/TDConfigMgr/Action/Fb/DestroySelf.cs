using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class DestroySelf : ActionParams
{
	private IDestroySelf Instance;

	public virtual bool? DelayDestroy
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.DelayDestroy;
		}
	}

	public static DestroySelf Create(IDestroySelf? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new DestroySelf
		{
			Instance = instance.Value
		};
	}
}
