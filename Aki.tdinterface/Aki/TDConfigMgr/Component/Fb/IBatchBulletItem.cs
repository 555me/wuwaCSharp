using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IBatchBulletItem
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IBatchBulletItem Instance;

	private List<IBatchBulletCaster> _CasterListCache;

	private bool _CasterListInited;

	public virtual int Time => Instance.Time;

	public virtual List<IBatchBulletCaster> CasterList
	{
		get
		{
			if (_CasterListInited)
			{
				return _CasterListCache;
			}
			_CasterListInited = true;
			int casterListLength = Instance.CasterListLength;
			_CasterListCache = new List<IBatchBulletCaster>(casterListLength);
			for (int i = 0; i < casterListLength; i++)
			{
				_CasterListCache.Add(IBatchBulletCaster.Create(Instance.CasterList(i)));
			}
			return _CasterListCache;
		}
	}

	public static IBatchBulletItem Create(Aki.UniverseEditor.Interface.Fbs.Component.IBatchBulletItem? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IBatchBulletItem
		{
			Instance = instance.Value
		};
	}
}
