using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IScaleUpSpiritPerformConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IScaleUpSpiritPerformConfig Instance;

	public virtual bool? IsInitHide
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsInitHide;
		}
	}

	public virtual string? AppearEffectDa => Instance.AppearEffectDa;

	public virtual string? ScaleUpEffectDa => Instance.ScaleUpEffectDa;

	public virtual int? ScaleUpPerformTag
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.ScaleUpPerformTag;
		}
	}

	public static IScaleUpSpiritPerformConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IScaleUpSpiritPerformConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IScaleUpSpiritPerformConfig
		{
			Instance = instance.Value
		};
	}
}
