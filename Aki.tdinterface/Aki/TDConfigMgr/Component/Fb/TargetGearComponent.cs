using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class TargetGearComponent : IHitComponentBase
{
	private ITargetGearComponent Instance;

	private Aki.TDConfigMgr.Component.IHitBulletType _HitBulletCache;

	private bool _HitBulletInited;

	private IHitTimeScaleRatio? _AttackerHitTimeScaleRatioCache;

	private bool _AttackerHitTimeScaleRatioInited;

	private IHitTimeScaleRatio? _VictimHitTimeScaleRatioCache;

	private bool _VictimHitTimeScaleRatioInited;

	private List<IAimPart>? _AimPartsCache;

	private bool _AimPartsInited;

	private List<string> _CycleStatesCache;

	private bool _CycleStatesInited;

	private Aki.TDConfigMgr.Component.IHitLogicType _HitLogicTypeCache;

	private bool _HitLogicTypeInited;

	private ISplineMove? _PatrolCache;

	private bool _PatrolInited;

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

	public override Aki.TDConfigMgr.Component.IHitBulletType HitBullet
	{
		get
		{
			if (_HitBulletInited)
			{
				return _HitBulletCache;
			}
			_HitBulletInited = true;
			_HitBulletCache = ComponentReadHelper.ReadTargetGearComponent_HitBullet(Instance);
			return _HitBulletCache;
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
			_AttackerHitTimeScaleRatioCache = IHitTimeScaleRatio.Create(Instance.AttackerHitTimeScaleRatio);
			return _AttackerHitTimeScaleRatioCache;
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
			_VictimHitTimeScaleRatioCache = IHitTimeScaleRatio.Create(Instance.VictimHitTimeScaleRatio);
			return _VictimHitTimeScaleRatioCache;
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
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			int aimPartsLength = Instance.AimPartsLength;
			_AimPartsCache = new List<IAimPart>(aimPartsLength);
			for (int i = 0; i < aimPartsLength; i++)
			{
				_AimPartsCache.Add(IAimPart.Create(Instance.AimParts(i)));
			}
			return _AimPartsCache;
		}
	}

	public override bool? EdIsLocked => null;

	public virtual string Type => Instance.Type;

	public virtual bool IsCycle => Instance.IsCycle;

	public virtual int CycleInterval => Instance.CycleInterval;

	public virtual List<string> CycleStates
	{
		get
		{
			if (_CycleStatesInited)
			{
				return _CycleStatesCache;
			}
			_CycleStatesInited = true;
			int cycleStatesLength = Instance.CycleStatesLength;
			_CycleStatesCache = new List<string>(cycleStatesLength);
			for (int i = 0; i < cycleStatesLength; i++)
			{
				_CycleStatesCache.Add(Instance.CycleStates(i));
			}
			return _CycleStatesCache;
		}
	}

	public virtual Aki.TDConfigMgr.Component.IHitLogicType HitLogicType
	{
		get
		{
			if (_HitLogicTypeInited)
			{
				return _HitLogicTypeCache;
			}
			_HitLogicTypeInited = true;
			_HitLogicTypeCache = ComponentReadHelper.ReadTargetGearComponent_HitLogicType(Instance);
			return _HitLogicTypeCache;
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
			_PatrolCache = ISplineMove.Create(Instance.Patrol);
			return _PatrolCache;
		}
	}

	public virtual float? HitCd
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.HitCd;
		}
	}

	public static TargetGearComponent Create(ITargetGearComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new TargetGearComponent
		{
			Instance = instance.Value
		};
	}
}
