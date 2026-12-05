using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IControlTrackingOther : IControlTrackingType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IControlTrackingOther Instance;

	private List<int> _EntitiesCache;

	private bool _EntitiesInited;

	public override EControlTrackingType Type => (EControlTrackingType)Instance.Type;

	public virtual List<int> Entities
	{
		get
		{
			if (_EntitiesInited)
			{
				return _EntitiesCache;
			}
			_EntitiesInited = true;
			int entitiesLength = Instance.EntitiesLength;
			_EntitiesCache = new List<int>(entitiesLength);
			for (int i = 0; i < entitiesLength; i++)
			{
				_EntitiesCache.Add(Instance.Entities(i));
			}
			return _EntitiesCache;
		}
	}

	public static IControlTrackingOther Create(Aki.UniverseEditor.Interface.Fbs.Action.IControlTrackingOther? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IControlTrackingOther
		{
			Instance = instance.Value
		};
	}
}
