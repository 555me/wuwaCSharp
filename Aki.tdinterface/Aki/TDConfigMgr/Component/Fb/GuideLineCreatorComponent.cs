using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class GuideLineCreatorComponent : IComponentBase
{
	private IGuideLineCreatorComponent Instance;

	private IColorChangeStrategyOfRGB? _ColorChangeOptionCache;

	private bool _ColorChangeOptionInited;

	private IGuideLineCreatorScanOption? _ScanOptionCache;

	private bool _ScanOptionInited;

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

	public virtual IColorChangeStrategyOfRGB? ColorChangeOption
	{
		get
		{
			if (_ColorChangeOptionInited)
			{
				return _ColorChangeOptionCache;
			}
			_ColorChangeOptionInited = true;
			_ColorChangeOptionCache = IColorChangeStrategyOfRGB.Create(Instance.ColorChangeOption);
			return _ColorChangeOptionCache;
		}
	}

	public virtual int SplineEntityId => Instance.SplineEntityId;

	public virtual IGuideLineCreatorScanOption? ScanOption
	{
		get
		{
			if (_ScanOptionInited)
			{
				return _ScanOptionCache;
			}
			_ScanOptionInited = true;
			_ScanOptionCache = IGuideLineCreatorScanOption.Create(Instance.ScanOption);
			return _ScanOptionCache;
		}
	}

	public static GuideLineCreatorComponent Create(IGuideLineCreatorComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new GuideLineCreatorComponent
		{
			Instance = instance.Value
		};
	}
}
