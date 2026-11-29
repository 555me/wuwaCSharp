using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class SkyboxComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.SkyboxComponent? FbInstance;

	protected new SkyboxComponent_SetValue? PocoInterface;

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

	public virtual string? WeatherDataAsset
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.WeatherDataAsset;
			}
			return PocoInterface?.WeatherDataAsset;
		}
		set
		{
			GetOrCreatePoco().WeatherDataAsset = value;
		}
	}

	public virtual string? PPTODDataAsset
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PPTODDataAsset;
			}
			return PocoInterface?.PPTODDataAsset;
		}
		set
		{
			GetOrCreatePoco().PPTODDataAsset = value;
		}
	}

	public virtual int? SkyboxSetting
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SkyboxSetting;
			}
			return PocoInterface?.SkyboxSetting;
		}
		set
		{
			GetOrCreatePoco().SkyboxSetting = value;
		}
	}

	public virtual float? FadeTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FadeTime;
			}
			return PocoInterface?.FadeTime;
		}
		set
		{
			GetOrCreatePoco().FadeTime = value;
		}
	}

	public virtual float? Priority
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Priority;
			}
			return PocoInterface?.Priority;
		}
		set
		{
			GetOrCreatePoco().Priority = value;
		}
	}

	public virtual ISkyboxTrigger? TriggerMode
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TriggerMode;
			}
			return PocoInterface?.TriggerMode;
		}
		set
		{
			GetOrCreatePoco().TriggerMode = value;
		}
	}

	private SkyboxComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SkyboxComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SkyboxComponent_SetValue());
	}

	public static SkyboxComponent Create(Aki.TDConfigMgr.Component.Fb.SkyboxComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SkyboxComponent
		{
			FbInstance = instance
		};
	}

	public static SkyboxComponent CreateFromSetValue(SkyboxComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SkyboxComponent
		{
			PocoInterface = value
		};
	}

	public new SkyboxComponent_SetValue ToSetValue()
	{
		return new SkyboxComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			WeatherDataAsset = WeatherDataAsset,
			PPTODDataAsset = PPTODDataAsset,
			SkyboxSetting = SkyboxSetting,
			FadeTime = FadeTime,
			Priority = Priority,
			TriggerMode = TriggerMode
		};
	}
}
