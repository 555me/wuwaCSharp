using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class Collect : ActionParams
{
	private ICollect Instance;

	public virtual int? TargetEntity
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.TargetEntity;
		}
	}

	public static Collect Create(ICollect? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new Collect
		{
			Instance = instance.Value
		};
	}
}
