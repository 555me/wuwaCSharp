using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IBulletHitConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IBulletHitConfig Instance;

	private Aki.TDConfigMgr.Component.IHitBulletType _HitBulletCache;

	private bool _HitBulletInited;

	private IHitTimeScaleRatio? _AttackerHitTimeScaleRatioCache;

	private bool _AttackerHitTimeScaleRatioInited;

	private IHitTimeScaleRatio? _VictimHitTimeScaleRatioCache;

	private bool _VictimHitTimeScaleRatioInited;

	public virtual Aki.TDConfigMgr.Component.IHitBulletType HitBullet
	{
		get
		{
			if (_HitBulletInited)
			{
				return _HitBulletCache;
			}
			_HitBulletInited = true;
			_HitBulletCache = ComponentReadHelper.ReadIBulletHitConfig_HitBullet(Instance);
			return _HitBulletCache;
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
			_AttackerHitTimeScaleRatioCache = IHitTimeScaleRatio.Create(Instance.AttackerHitTimeScaleRatio);
			return _AttackerHitTimeScaleRatioCache;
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
			_VictimHitTimeScaleRatioCache = IHitTimeScaleRatio.Create(Instance.VictimHitTimeScaleRatio);
			return _VictimHitTimeScaleRatioCache;
		}
	}

	public static IBulletHitConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IBulletHitConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IBulletHitConfig
		{
			Instance = instance.Value
		};
	}
}
