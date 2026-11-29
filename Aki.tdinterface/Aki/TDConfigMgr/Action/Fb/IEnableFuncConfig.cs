using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IEnableFuncConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IEnableFuncConfig Instance;

	public virtual float? DelayDuration
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.DelayDuration;
		}
	}

	public virtual bool? IsEnableEsc
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.IsEnableEsc;
		}
	}

	public virtual bool? IsEnablePhoto
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.IsEnablePhoto;
		}
	}

	public static IEnableFuncConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IEnableFuncConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEnableFuncConfig
		{
			Instance = instance.Value
		};
	}
}
