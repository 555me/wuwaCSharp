using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IHitBulletGroup
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IHitBulletGroup Instance;

	private List<Aki.TDConfigMgr.Component.IHitBulletType> _HitBulletsCache;

	private bool _HitBulletsInited;

	public virtual bool MatchAny => Instance.MatchAny;

	public virtual List<Aki.TDConfigMgr.Component.IHitBulletType> HitBullets
	{
		get
		{
			if (_HitBulletsInited)
			{
				return _HitBulletsCache;
			}
			_HitBulletsInited = true;
			_HitBulletsCache = ComponentReadHelper.ReadIHitBulletGroup_HitBullets(Instance);
			return _HitBulletsCache;
		}
	}

	public static IHitBulletGroup Create(Aki.UniverseEditor.Interface.Fbs.Component.IHitBulletGroup? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IHitBulletGroup
		{
			Instance = instance.Value
		};
	}
}
