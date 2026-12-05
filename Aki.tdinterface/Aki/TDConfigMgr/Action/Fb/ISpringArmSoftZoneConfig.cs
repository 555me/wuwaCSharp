using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISpringArmSoftZoneConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISpringArmSoftZoneConfig Instance;

	private ISingleAxisSpringArmSoftZoneConfig? _LeftRightConfigCache;

	private bool _LeftRightConfigInited;

	private ISingleAxisSpringArmSoftZoneConfig? _ForwardBackConfigCache;

	private bool _ForwardBackConfigInited;

	private ISingleAxisSpringArmSoftZoneConfig? _UpDownConfigCache;

	private bool _UpDownConfigInited;

	public virtual ISingleAxisSpringArmSoftZoneConfig? LeftRightConfig
	{
		get
		{
			if (_LeftRightConfigInited)
			{
				return _LeftRightConfigCache;
			}
			_LeftRightConfigInited = true;
			_LeftRightConfigCache = ISingleAxisSpringArmSoftZoneConfig.Create(Instance.LeftRightConfig);
			return _LeftRightConfigCache;
		}
	}

	public virtual ISingleAxisSpringArmSoftZoneConfig? ForwardBackConfig
	{
		get
		{
			if (_ForwardBackConfigInited)
			{
				return _ForwardBackConfigCache;
			}
			_ForwardBackConfigInited = true;
			_ForwardBackConfigCache = ISingleAxisSpringArmSoftZoneConfig.Create(Instance.ForwardBackConfig);
			return _ForwardBackConfigCache;
		}
	}

	public virtual ISingleAxisSpringArmSoftZoneConfig? UpDownConfig
	{
		get
		{
			if (_UpDownConfigInited)
			{
				return _UpDownConfigCache;
			}
			_UpDownConfigInited = true;
			_UpDownConfigCache = ISingleAxisSpringArmSoftZoneConfig.Create(Instance.UpDownConfig);
			return _UpDownConfigCache;
		}
	}

	public static ISpringArmSoftZoneConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.ISpringArmSoftZoneConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISpringArmSoftZoneConfig
		{
			Instance = instance.Value
		};
	}
}
