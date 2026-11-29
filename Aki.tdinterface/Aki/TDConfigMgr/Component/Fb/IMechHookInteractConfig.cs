using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IMechHookInteractConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IMechHookInteractConfig Instance;

	private Aki.TDConfigMgr.Component.IMechHookInteractType _InteractTypeCache;

	private bool _InteractTypeInited;

	private IMechHookAcceleration? _MechHookAccelerationCache;

	private bool _MechHookAccelerationInited;

	private IInteractSectorRange? _SectorRangeCache;

	private bool _SectorRangeInited;

	public virtual Aki.TDConfigMgr.Component.IMechHookInteractType InteractType
	{
		get
		{
			if (_InteractTypeInited)
			{
				return _InteractTypeCache;
			}
			_InteractTypeInited = true;
			_InteractTypeCache = ComponentReadHelper.ReadIMechHookInteractConfig_InteractType(Instance);
			return _InteractTypeCache;
		}
	}

	public virtual IMechHookAcceleration? MechHookAcceleration
	{
		get
		{
			if (_MechHookAccelerationInited)
			{
				return _MechHookAccelerationCache;
			}
			_MechHookAccelerationInited = true;
			_MechHookAccelerationCache = IMechHookAcceleration.Create(Instance.MechHookAcceleration);
			return _MechHookAccelerationCache;
		}
	}

	public virtual IInteractSectorRange? SectorRange
	{
		get
		{
			if (_SectorRangeInited)
			{
				return _SectorRangeCache;
			}
			_SectorRangeInited = true;
			_SectorRangeCache = IInteractSectorRange.Create(Instance.SectorRange);
			return _SectorRangeCache;
		}
	}

	public virtual float? Radius
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Radius;
		}
	}

	public virtual float? NonInteractiveInnerRadius
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.NonInteractiveInnerRadius;
		}
	}

	public static IMechHookInteractConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IMechHookInteractConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMechHookInteractConfig
		{
			Instance = instance.Value
		};
	}
}
