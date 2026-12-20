using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IExternalFloatParam
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IExternalFloatParam Instance;

	public virtual float? Value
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

	public static IExternalFloatParam Create(Aki.UniverseEditor.Interface.Fbs.Action.IExternalFloatParam? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IExternalFloatParam
		{
			Instance = instance.Value
		};
	}
}
