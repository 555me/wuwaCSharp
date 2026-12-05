using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ICheckGearHit
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ICheckGearHit Instance;

	private List<int> _AffectIndexCache;

	private bool _AffectIndexInited;

	public virtual int HitIndex => Instance.HitIndex;

	public virtual List<int> AffectIndex
	{
		get
		{
			if (_AffectIndexInited)
			{
				return _AffectIndexCache;
			}
			_AffectIndexInited = true;
			int affectIndexLength = Instance.AffectIndexLength;
			_AffectIndexCache = new List<int>(affectIndexLength);
			for (int i = 0; i < affectIndexLength; i++)
			{
				_AffectIndexCache.Add(Instance.AffectIndex(i));
			}
			return _AffectIndexCache;
		}
	}

	public virtual EGearHitAffectType AffectType => (EGearHitAffectType)Instance.AffectType;

	public static ICheckGearHit Create(Aki.UniverseEditor.Interface.Fbs.Component.ICheckGearHit? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICheckGearHit
		{
			Instance = instance.Value
		};
	}
}
