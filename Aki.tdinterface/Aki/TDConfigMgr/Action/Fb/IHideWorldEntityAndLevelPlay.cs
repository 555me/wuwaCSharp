using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IHideWorldEntityAndLevelPlay : IHideRangeType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IHideWorldEntityAndLevelPlay Instance;

	private List<int>? _ExcludeEntitiesCache;

	private bool _ExcludeEntitiesInited;

	public override EHideType Type => (EHideType)Instance.Type;

	public virtual List<int>? ExcludeEntities
	{
		get
		{
			if (_ExcludeEntitiesInited)
			{
				return _ExcludeEntitiesCache;
			}
			_ExcludeEntitiesInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int excludeEntitiesLength = Instance.ExcludeEntitiesLength;
			_ExcludeEntitiesCache = new List<int>(excludeEntitiesLength);
			for (int i = 0; i < excludeEntitiesLength; i++)
			{
				_ExcludeEntitiesCache.Add(Instance.ExcludeEntities(i));
			}
			return _ExcludeEntitiesCache;
		}
	}

	public static IHideWorldEntityAndLevelPlay Create(Aki.UniverseEditor.Interface.Fbs.Action.IHideWorldEntityAndLevelPlay? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IHideWorldEntityAndLevelPlay
		{
			Instance = instance.Value
		};
	}
}
