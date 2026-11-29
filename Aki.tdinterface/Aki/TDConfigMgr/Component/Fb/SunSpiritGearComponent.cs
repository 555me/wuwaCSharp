using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class SunSpiritGearComponent : IComponentBase
{
	private ISunSpiritGearComponent Instance;

	private Aki.TDConfigMgr.Component.ISunSpiritGearPerformConfig _PerformConfigCache;

	private bool _PerformConfigInited;

	public override bool? Disabled
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Disabled;
		}
	}

	public override bool? EdIsLocked => null;

	public virtual Aki.TDConfigMgr.Component.ISunSpiritGearPerformConfig PerformConfig
	{
		get
		{
			if (_PerformConfigInited)
			{
				return _PerformConfigCache;
			}
			_PerformConfigInited = true;
			_PerformConfigCache = ComponentReadHelper.ReadSunSpiritGearComponent_PerformConfig(Instance);
			return _PerformConfigCache;
		}
	}

	public static SunSpiritGearComponent Create(ISunSpiritGearComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SunSpiritGearComponent
		{
			Instance = instance.Value
		};
	}
}
