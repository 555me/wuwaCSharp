using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISetAreaTimeLock : ISetAreaTimeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISetAreaTimeLock Instance;

	private List<int> _AreaIdsCache;

	private bool _AreaIdsInited;

	private IFixedTime? _LockTimeCache;

	private bool _LockTimeInited;

	public override ESetAreaTime Type => (ESetAreaTime)Instance.Type;

	public virtual List<int> AreaIds
	{
		get
		{
			if (_AreaIdsInited)
			{
				return _AreaIdsCache;
			}
			_AreaIdsInited = true;
			int areaIdsLength = Instance.AreaIdsLength;
			_AreaIdsCache = new List<int>(areaIdsLength);
			for (int i = 0; i < areaIdsLength; i++)
			{
				_AreaIdsCache.Add(Instance.AreaIds(i));
			}
			return _AreaIdsCache;
		}
	}

	public virtual IFixedTime LockTime
	{
		get
		{
			if (_LockTimeInited)
			{
				return _LockTimeCache;
			}
			_LockTimeInited = true;
			_LockTimeCache = IFixedTime.Create(Instance.LockTime);
			return _LockTimeCache;
		}
	}

	public static ISetAreaTimeLock Create(Aki.UniverseEditor.Interface.Fbs.Action.ISetAreaTimeLock? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISetAreaTimeLock
		{
			Instance = instance.Value
		};
	}
}
