using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ISunSpiritGearPerformScaleUp : ISunSpiritGearPerformConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ISunSpiritGearPerformScaleUp Instance;

	private IScaleUpSpiritPerformConfig? _ScaleUpPerformConfigCache;

	private bool _ScaleUpPerformConfigInited;

	public override ESunSpiritGearPerformType Type => (ESunSpiritGearPerformType)Instance.Type;

	public virtual float Scale => Instance.Scale;

	public virtual IScaleUpSpiritPerformConfig? ScaleUpPerformConfig
	{
		get
		{
			if (_ScaleUpPerformConfigInited)
			{
				return _ScaleUpPerformConfigCache;
			}
			_ScaleUpPerformConfigInited = true;
			_ScaleUpPerformConfigCache = IScaleUpSpiritPerformConfig.Create(Instance.ScaleUpPerformConfig);
			return _ScaleUpPerformConfigCache;
		}
	}

	public static ISunSpiritGearPerformScaleUp Create(Aki.UniverseEditor.Interface.Fbs.Component.ISunSpiritGearPerformScaleUp? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISunSpiritGearPerformScaleUp
		{
			Instance = instance.Value
		};
	}
}
