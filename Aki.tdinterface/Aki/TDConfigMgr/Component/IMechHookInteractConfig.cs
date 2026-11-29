using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IMechHookInteractConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IMechHookInteractConfig? FbInstance;

	protected IMechHookInteractConfig_SetValue? PocoInterface;

	private IMechHookAcceleration _MechHookAccelerationCache;

	private bool _MechHookAccelerationInited;

	private IInteractSectorRange _SectorRangeCache;

	private bool _SectorRangeInited;

	public virtual IMechHookInteractType InteractType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.InteractType;
			}
			return PocoInterface?.InteractType;
		}
		set
		{
			GetOrCreatePoco().InteractType = value;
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
			if (FbInstance != null)
			{
				_MechHookAccelerationCache = IMechHookAcceleration.Create(FbInstance.MechHookAcceleration);
			}
			else
			{
				_MechHookAccelerationCache = PocoInterface?.MechHookAcceleration;
			}
			return _MechHookAccelerationCache;
		}
		set
		{
			GetOrCreatePoco().MechHookAcceleration = value;
			_MechHookAccelerationInited = false;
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
			if (FbInstance != null)
			{
				_SectorRangeCache = IInteractSectorRange.Create(FbInstance.SectorRange);
			}
			else
			{
				_SectorRangeCache = PocoInterface?.SectorRange;
			}
			return _SectorRangeCache;
		}
		set
		{
			GetOrCreatePoco().SectorRange = value;
			_SectorRangeInited = false;
		}
	}

	public virtual float? Radius
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Radius;
			}
			return PocoInterface?.Radius;
		}
		set
		{
			GetOrCreatePoco().Radius = value;
		}
	}

	public virtual float? NonInteractiveInnerRadius
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.NonInteractiveInnerRadius;
			}
			return PocoInterface?.NonInteractiveInnerRadius;
		}
		set
		{
			GetOrCreatePoco().NonInteractiveInnerRadius = value;
		}
	}

	private IMechHookInteractConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMechHookInteractConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMechHookInteractConfig_SetValue());
	}

	public static IMechHookInteractConfig Create(Aki.TDConfigMgr.Component.Fb.IMechHookInteractConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMechHookInteractConfig
		{
			FbInstance = instance
		};
	}

	public static IMechHookInteractConfig CreateFromSetValue(IMechHookInteractConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMechHookInteractConfig
		{
			PocoInterface = value
		};
	}

	public IMechHookInteractConfig_SetValue ToSetValue()
	{
		return new IMechHookInteractConfig_SetValue
		{
			InteractType = InteractType,
			MechHookAcceleration = MechHookAcceleration,
			SectorRange = SectorRange,
			Radius = Radius,
			NonInteractiveInnerRadius = NonInteractiveInnerRadius
		};
	}
}
