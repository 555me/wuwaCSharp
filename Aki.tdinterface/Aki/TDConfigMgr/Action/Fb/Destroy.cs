using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class Destroy : ActionParams
{
	private IDestroy Instance;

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

	public static Destroy Create(IDestroy? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new Destroy
		{
			Instance = instance.Value
		};
	}
}
