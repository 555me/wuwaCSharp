using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class SkyboxComponent : IComponentBase
{
	private ISkyboxComponent Instance;

	private Aki.TDConfigMgr.Component.ISkyboxTrigger _TriggerModeCache;

	private bool _TriggerModeInited;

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

	public virtual string? WeatherDataAsset => Instance.WeatherDataAsset;

	public virtual string? PPTODDataAsset => Instance.PPTODDataAsset;

	public virtual int? SkyboxSetting
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.SkyboxSetting;
		}
	}

	public virtual float? FadeTime
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.FadeTime;
		}
	}

	public virtual float? Priority
	{
		get
		{
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			return Instance.Priority;
		}
	}

	public virtual Aki.TDConfigMgr.Component.ISkyboxTrigger TriggerMode
	{
		get
		{
			if (_TriggerModeInited)
			{
				return _TriggerModeCache;
			}
			_TriggerModeInited = true;
			_TriggerModeCache = ComponentReadHelper.ReadSkyboxComponent_TriggerMode(Instance);
			return _TriggerModeCache;
		}
	}

	public static SkyboxComponent Create(ISkyboxComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SkyboxComponent
		{
			Instance = instance.Value
		};
	}
}
