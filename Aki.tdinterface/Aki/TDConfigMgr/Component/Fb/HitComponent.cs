using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class HitComponent : IHitComponentBase
{
	private IHitComponent Instance;

	private Aki.TDConfigMgr.Component.IHitBulletType _HitBulletCache;

	private bool _HitBulletInited;

	private IHitTimeScaleRatio? _AttackerHitTimeScaleRatioCache;

	private bool _AttackerHitTimeScaleRatioInited;

	private IHitTimeScaleRatio? _VictimHitTimeScaleRatioCache;

	private bool _VictimHitTimeScaleRatioInited;

	private List<IAimPart>? _AimPartsCache;

	private bool _AimPartsInited;

	private List<IBulletHitConfig>? _BulletHitConfigsCache;

	private bool _BulletHitConfigsInited;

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
			_HitBulletCache = ComponentReadHelper.ReadHitComponent_HitBullet(Instance);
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

	public virtual List<IBulletHitConfig>? BulletHitConfigs
	{
		get
		{
			if (_BulletHitConfigsInited)
			{
				return _BulletHitConfigsCache;
			}
			_BulletHitConfigsInited = true;
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			int bulletHitConfigsLength = Instance.BulletHitConfigsLength;
			_BulletHitConfigsCache = new List<IBulletHitConfig>(bulletHitConfigsLength);
			for (int i = 0; i < bulletHitConfigsLength; i++)
			{
				_BulletHitConfigsCache.Add(IBulletHitConfig.Create(Instance.BulletHitConfigs(i)));
			}
			return _BulletHitConfigsCache;
		}
	}

	public static HitComponent Create(IHitComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new HitComponent
		{
			Instance = instance.Value
		};
	}
}
