using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ITimeStopTarget
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ITimeStopTarget Instance;

	private List<int> _EntityIdsCache;

	private bool _EntityIdsInited;

	private IDynamicEntityMatch? _EntityMatchCache;

	private bool _EntityMatchInited;

	public virtual List<int> EntityIds
	{
		get
		{
			if (_EntityIdsInited)
			{
				return _EntityIdsCache;
			}
			_EntityIdsInited = true;
			int entityIdsLength = Instance.EntityIdsLength;
			_EntityIdsCache = new List<int>(entityIdsLength);
			for (int i = 0; i < entityIdsLength; i++)
			{
				_EntityIdsCache.Add(Instance.EntityIds(i));
			}
			return _EntityIdsCache;
		}
	}

	public virtual IDynamicEntityMatch? EntityMatch
	{
		get
		{
			if (_EntityMatchInited)
			{
				return _EntityMatchCache;
			}
			_EntityMatchInited = true;
			_EntityMatchCache = IDynamicEntityMatch.Create(Instance.EntityMatch);
			return _EntityMatchCache;
		}
	}

	public static ITimeStopTarget Create(Aki.UniverseEditor.Interface.Fbs.Component.ITimeStopTarget? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITimeStopTarget
		{
			Instance = instance.Value
		};
	}
}
