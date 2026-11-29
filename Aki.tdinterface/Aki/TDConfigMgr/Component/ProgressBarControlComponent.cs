using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ProgressBarControlComponent : IHitComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.ProgressBarControlComponent? FbInstance;

	protected new ProgressBarControlComponent_SetValue? PocoInterface;

	private IHitTimeScaleRatio _AttackerHitTimeScaleRatioCache;

	private bool _AttackerHitTimeScaleRatioInited;

	private IHitTimeScaleRatio _VictimHitTimeScaleRatioCache;

	private bool _VictimHitTimeScaleRatioInited;

	private List<IAimPart>? _AimPartsCache;

	private bool _AimPartsInited;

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

	public virtual IProgressBarControl Control
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Control;
			}
			return PocoInterface?.Control;
		}
		set
		{
			GetOrCreatePoco().Control = value;
		}
	}

	private ProgressBarControlComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ProgressBarControlComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ProgressBarControlComponent_SetValue());
	}

	public static ProgressBarControlComponent Create(Aki.TDConfigMgr.Component.Fb.ProgressBarControlComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ProgressBarControlComponent
		{
			FbInstance = instance
		};
	}

	public static ProgressBarControlComponent CreateFromSetValue(ProgressBarControlComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ProgressBarControlComponent
		{
			PocoInterface = value
		};
	}

	public new ProgressBarControlComponent_SetValue ToSetValue()
	{
		return new ProgressBarControlComponent_SetValue
		{
			Disabled = Disabled,
			HitBullet = HitBullet,
			AttackerHitTimeScaleRatio = AttackerHitTimeScaleRatio,
			VictimHitTimeScaleRatio = VictimHitTimeScaleRatio,
			AimParts = AimParts,
			EdIsLocked = EdIsLocked,
			Control = Control
		};
	}
}
