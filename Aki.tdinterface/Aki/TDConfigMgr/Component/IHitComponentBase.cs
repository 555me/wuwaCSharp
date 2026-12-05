using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IHitComponentBase : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IHitComponentBase? FbInstance;

	protected new IHitComponentBase_SetValue? PocoInterface;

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

	public virtual IHitBulletType? HitBullet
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

	public virtual IHitTimeScaleRatio? AttackerHitTimeScaleRatio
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

	public virtual IHitTimeScaleRatio? VictimHitTimeScaleRatio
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

	public virtual List<IAimPart>? AimParts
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

	private IHitComponentBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IHitComponentBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IHitComponentBase_SetValue());
	}

	public static IHitComponentBase Create(Aki.TDConfigMgr.Component.Fb.IHitComponentBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHitComponentBase
		{
			FbInstance = instance
		};
	}

	public static IHitComponentBase CreateFromSetValue(IHitComponentBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHitComponentBase
		{
			PocoInterface = value
		};
	}

	public new IHitComponentBase_SetValue ToSetValue()
	{
		return new IHitComponentBase_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			HitBullet = HitBullet,
			AttackerHitTimeScaleRatio = AttackerHitTimeScaleRatio,
			VictimHitTimeScaleRatio = VictimHitTimeScaleRatio,
			AimParts = AimParts
		};
	}
}
