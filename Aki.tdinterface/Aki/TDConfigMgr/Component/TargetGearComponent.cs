using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class TargetGearComponent : IHitComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.TargetGearComponent? FbInstance;

	protected new TargetGearComponent_SetValue? PocoInterface;

	private IHitTimeScaleRatio _AttackerHitTimeScaleRatioCache;

	private bool _AttackerHitTimeScaleRatioInited;

	private IHitTimeScaleRatio _VictimHitTimeScaleRatioCache;

	private bool _VictimHitTimeScaleRatioInited;

	private List<IAimPart>? _AimPartsCache;

	private bool _AimPartsInited;

	private ISplineMove _PatrolCache;

	private bool _PatrolInited;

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

	public override IHitBulletType? HitBullet
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.HitBullet;
			}
			return PocoInterface?.HitBullet;
		}
		set
		{
			GetOrCreatePoco().HitBullet = value;
		}
	}

	public override IHitTimeScaleRatio? AttackerHitTimeScaleRatio
	{
		get
		{
			if (_AttackerHitTimeScaleRatioInited)
			{
				return _AttackerHitTimeScaleRatioCache;
			}
			_AttackerHitTimeScaleRatioInited = true;
			if (FbInstance != null)
			{
				_AttackerHitTimeScaleRatioCache = IHitTimeScaleRatio.Create(FbInstance.AttackerHitTimeScaleRatio);
			}
			else
			{
				_AttackerHitTimeScaleRatioCache = PocoInterface?.AttackerHitTimeScaleRatio;
			}
			return _AttackerHitTimeScaleRatioCache;
		}
		set
		{
			GetOrCreatePoco().AttackerHitTimeScaleRatio = value;
			_AttackerHitTimeScaleRatioInited = false;
		}
	}

	public override IHitTimeScaleRatio? VictimHitTimeScaleRatio
	{
		get
		{
			if (_VictimHitTimeScaleRatioInited)
			{
				return _VictimHitTimeScaleRatioCache;
			}
			_VictimHitTimeScaleRatioInited = true;
			if (FbInstance != null)
			{
				_VictimHitTimeScaleRatioCache = IHitTimeScaleRatio.Create(FbInstance.VictimHitTimeScaleRatio);
			}
			else
			{
				_VictimHitTimeScaleRatioCache = PocoInterface?.VictimHitTimeScaleRatio;
			}
			return _VictimHitTimeScaleRatioCache;
		}
		set
		{
			GetOrCreatePoco().VictimHitTimeScaleRatio = value;
			_VictimHitTimeScaleRatioInited = false;
		}
	}

	public override List<IAimPart>? AimParts
	{
		get
		{
			if (_AimPartsInited)
			{
				return _AimPartsCache;
			}
			_AimPartsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IAimPart> aimParts = FbInstance.AimParts;
				if (aimParts != null)
				{
					_AimPartsCache = new List<IAimPart>(aimParts.Count);
					for (int i = 0; i < aimParts.Count; i++)
					{
						_AimPartsCache.Add(IAimPart.Create(aimParts[i]));
					}
				}
			}
			else
			{
				_AimPartsCache = PocoInterface?.AimParts;
			}
			return _AimPartsCache;
		}
		set
		{
			GetOrCreatePoco().AimParts = value;
			_AimPartsInited = false;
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

	public virtual string Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual bool IsCycle
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsCycle;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsCycle;
		}
		set
		{
			GetOrCreatePoco().IsCycle = value;
		}
	}

	public virtual int CycleInterval
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CycleInterval;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.CycleInterval;
		}
		set
		{
			GetOrCreatePoco().CycleInterval = value;
		}
	}

	public virtual List<string> CycleStates
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CycleStates;
			}
			return PocoInterface?.CycleStates;
		}
		set
		{
			GetOrCreatePoco().CycleStates = value;
		}
	}

	public virtual IHitLogicType HitLogicType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.HitLogicType;
			}
			return PocoInterface?.HitLogicType;
		}
		set
		{
			GetOrCreatePoco().HitLogicType = value;
		}
	}

	public virtual ISplineMove? Patrol
	{
		get
		{
			if (_PatrolInited)
			{
				return _PatrolCache;
			}
			_PatrolInited = true;
			if (FbInstance != null)
			{
				_PatrolCache = ISplineMove.Create(FbInstance.Patrol);
			}
			else
			{
				_PatrolCache = PocoInterface?.Patrol;
			}
			return _PatrolCache;
		}
		set
		{
			GetOrCreatePoco().Patrol = value;
			_PatrolInited = false;
		}
	}

	public virtual float? HitCd
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.HitCd;
			}
			return PocoInterface?.HitCd;
		}
		set
		{
			GetOrCreatePoco().HitCd = value;
		}
	}

	private TargetGearComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("TargetGearComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new TargetGearComponent_SetValue());
	}

	public static TargetGearComponent Create(Aki.TDConfigMgr.Component.Fb.TargetGearComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new TargetGearComponent
		{
			FbInstance = instance
		};
	}

	public static TargetGearComponent CreateFromSetValue(TargetGearComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new TargetGearComponent
		{
			PocoInterface = value
		};
	}

	public new TargetGearComponent_SetValue ToSetValue()
	{
		return new TargetGearComponent_SetValue
		{
			Disabled = Disabled,
			HitBullet = HitBullet,
			AttackerHitTimeScaleRatio = AttackerHitTimeScaleRatio,
			VictimHitTimeScaleRatio = VictimHitTimeScaleRatio,
			AimParts = AimParts,
			EdIsLocked = EdIsLocked,
			Type = Type,
			IsCycle = IsCycle,
			CycleInterval = CycleInterval,
			CycleStates = CycleStates,
			HitLogicType = HitLogicType,
			Patrol = Patrol,
			HitCd = HitCd
		};
	}
}
