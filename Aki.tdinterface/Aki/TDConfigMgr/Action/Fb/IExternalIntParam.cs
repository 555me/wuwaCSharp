using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IExternalIntParam
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IExternalIntParam Instance;

	public virtual int? Value
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Value;
		}
	}

	public virtual bool? IsUseExternal
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.IsUseExternal;
		}
	}

	public static IExternalIntParam Create(Aki.UniverseEditor.Interface.Fbs.Action.IExternalIntParam? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IExternalIntParam
		{
			Instance = instance.Value
		};
	}
}
