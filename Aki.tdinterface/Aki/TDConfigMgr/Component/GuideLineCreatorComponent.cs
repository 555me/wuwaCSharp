using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class GuideLineCreatorComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.GuideLineCreatorComponent? FbInstance;

	protected new GuideLineCreatorComponent_SetValue? PocoInterface;

	private IColorChangeStrategyOfRGB _ColorChangeOptionCache;

	private bool _ColorChangeOptionInited;

	private IGuideLineCreatorScanOption _ScanOptionCache;

	private bool _ScanOptionInited;

	public override bool? Disabled
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Disabled;
			}
			return PocoInterface?.Disabled;
		}
		set
		{
			GetOrCreatePoco().Disabled = value;
		}
	}

	public override bool? EdIsLocked
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdIsLocked;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdIsLocked = value;
		}
	}

	public virtual IColorChangeStrategyOfRGB? ColorChangeOption
	{
		get
		{
			if (_ColorChangeOptionInited)
			{
				return _ColorChangeOptionCache;
			}
			_ColorChangeOptionInited = true;
			if (FbInstance != null)
			{
				_ColorChangeOptionCache = IColorChangeStrategyOfRGB.Create(FbInstance.ColorChangeOption);
			}
			else
			{
				_ColorChangeOptionCache = PocoInterface?.ColorChangeOption;
			}
			return _ColorChangeOptionCache;
		}
		set
		{
			GetOrCreatePoco().ColorChangeOption = value;
			_ColorChangeOptionInited = false;
		}
	}

	public virtual int SplineEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SplineEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.SplineEntityId;
		}
		set
		{
			GetOrCreatePoco().SplineEntityId = value;
		}
	}

	public virtual IGuideLineCreatorScanOption? ScanOption
	{
		get
		{
			if (_ScanOptionInited)
			{
				return _ScanOptionCache;
			}
			_ScanOptionInited = true;
			if (FbInstance != null)
			{
				_ScanOptionCache = IGuideLineCreatorScanOption.Create(FbInstance.ScanOption);
			}
			else
			{
				_ScanOptionCache = PocoInterface?.ScanOption;
			}
			return _ScanOptionCache;
		}
		set
		{
			GetOrCreatePoco().ScanOption = value;
			_ScanOptionInited = false;
		}
	}

	private GuideLineCreatorComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("GuideLineCreatorComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new GuideLineCreatorComponent_SetValue());
	}

	public static GuideLineCreatorComponent Create(Aki.TDConfigMgr.Component.Fb.GuideLineCreatorComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new GuideLineCreatorComponent
		{
			FbInstance = instance
		};
	}

	public static GuideLineCreatorComponent CreateFromSetValue(GuideLineCreatorComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new GuideLineCreatorComponent
		{
			PocoInterface = value
		};
	}

	public new GuideLineCreatorComponent_SetValue ToSetValue()
	{
		return new GuideLineCreatorComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			ColorChangeOption = ColorChangeOption,
			SplineEntityId = SplineEntityId,
			ScanOption = ScanOption
		};
	}
}
