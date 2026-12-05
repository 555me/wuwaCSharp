using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IHideWorldEntityAndLevelPlayGroup : IHideGroupType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IHideWorldEntityAndLevelPlayGroup Instance;

	private List<int> _HideRangeEntitiesCache;

	private bool _HideRangeEntitiesInited;

	private List<int>? _ExcludeEntitiesCache;

	private bool _ExcludeEntitiesInited;

	private List<int>? _ExcludeLevelPlaysCache;

	private bool _ExcludeLevelPlaysInited;

	private List<int>? _AppendEntitiesCache;

	private bool _AppendEntitiesInited;

	private List<int>? _AppendLevelPlaysCache;

	private bool _AppendLevelPlaysInited;

	public override EHideType Type => (EHideType)Instance.Type;

	public virtual List<int> HideRangeEntities
	{
		get
		{
			if (_HideRangeEntitiesInited)
			{
				return _HideRangeEntitiesCache;
			}
			_HideRangeEntitiesInited = true;
			int hideRangeEntitiesLength = Instance.HideRangeEntitiesLength;
			_HideRangeEntitiesCache = new List<int>(hideRangeEntitiesLength);
			for (int i = 0; i < hideRangeEntitiesLength; i++)
			{
				_HideRangeEntitiesCache.Add(Instance.HideRangeEntities(i));
			}
			return _HideRangeEntitiesCache;
		}
	}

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

	public virtual List<int>? ExcludeLevelPlays
	{
		get
		{
			if (_ExcludeLevelPlaysInited)
			{
				return _ExcludeLevelPlaysCache;
			}
			_ExcludeLevelPlaysInited = true;
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			int excludeLevelPlaysLength = Instance.ExcludeLevelPlaysLength;
			_ExcludeLevelPlaysCache = new List<int>(excludeLevelPlaysLength);
			for (int i = 0; i < excludeLevelPlaysLength; i++)
			{
				_ExcludeLevelPlaysCache.Add(Instance.ExcludeLevelPlays(i));
			}
			return _ExcludeLevelPlaysCache;
		}
	}

	public virtual List<int>? AppendEntities
	{
		get
		{
			if (_AppendEntitiesInited)
			{
				return _AppendEntitiesCache;
			}
			_AppendEntitiesInited = true;
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			int appendEntitiesLength = Instance.AppendEntitiesLength;
			_AppendEntitiesCache = new List<int>(appendEntitiesLength);
			for (int i = 0; i < appendEntitiesLength; i++)
			{
				_AppendEntitiesCache.Add(Instance.AppendEntities(i));
			}
			return _AppendEntitiesCache;
		}
	}

	public virtual List<int>? AppendLevelPlays
	{
		get
		{
			if (_AppendLevelPlaysInited)
			{
				return _AppendLevelPlaysCache;
			}
			_AppendLevelPlaysInited = true;
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			int appendLevelPlaysLength = Instance.AppendLevelPlaysLength;
			_AppendLevelPlaysCache = new List<int>(appendLevelPlaysLength);
			for (int i = 0; i < appendLevelPlaysLength; i++)
			{
				_AppendLevelPlaysCache.Add(Instance.AppendLevelPlays(i));
			}
			return _AppendLevelPlaysCache;
		}
	}

	public static IHideWorldEntityAndLevelPlayGroup Create(Aki.UniverseEditor.Interface.Fbs.Action.IHideWorldEntityAndLevelPlayGroup? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IHideWorldEntityAndLevelPlayGroup
		{
			Instance = instance.Value
		};
	}
}
