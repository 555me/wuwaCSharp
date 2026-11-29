using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IBulletHitConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IBulletHitConfig? FbInstance;

	protected IBulletHitConfig_SetValue? PocoInterface;

	private IHitTimeScaleRatio _AttackerHitTimeScaleRatioCache;

	private bool _AttackerHitTimeScaleRatioInited;

	private IHitTimeScaleRatio _VictimHitTimeScaleRatioCache;

	private bool _VictimHitTimeScaleRatioInited;

	public virtual IHitBulletType HitBullet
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

	private IBulletHitConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IBulletHitConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IBulletHitConfig_SetValue());
	}

	public static IBulletHitConfig Create(Aki.TDConfigMgr.Component.Fb.IBulletHitConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IBulletHitConfig
		{
			FbInstance = instance
		};
	}

	public static IBulletHitConfig CreateFromSetValue(IBulletHitConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IBulletHitConfig
		{
			PocoInterface = value
		};
	}

	public IBulletHitConfig_SetValue ToSetValue()
	{
		return new IBulletHitConfig_SetValue
		{
			HitBullet = HitBullet,
			AttackerHitTimeScaleRatio = AttackerHitTimeScaleRatio,
			VictimHitTimeScaleRatio = VictimHitTimeScaleRatio
		};
	}
}
