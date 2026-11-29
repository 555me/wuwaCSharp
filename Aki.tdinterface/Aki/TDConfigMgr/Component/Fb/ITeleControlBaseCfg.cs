using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ITeleControlBaseCfg
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ITeleControlBaseCfg Instance;

	public virtual string CommonConfig => Instance.CommonConfig;

	public virtual bool? CanRotate
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.CanRotate;
		}
	}

	public virtual bool? InitialGravity
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.InitialGravity;
		}
	}

	public static ITeleControlBaseCfg Create(Aki.UniverseEditor.Interface.Fbs.Component.ITeleControlBaseCfg? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITeleControlBaseCfg
		{
			Instance = instance.Value
		};
	}
}
