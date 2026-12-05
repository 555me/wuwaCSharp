using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IEntityMatch
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IEntityMatch Instance;

	private List<IEntityCategory>? _CategoriesCache;

	private bool _CategoriesInited;

	private List<int>? _EntityIdsCache;

	private bool _EntityIdsInited;

	private List<IEntityState>? _StatesCache;

	private bool _StatesInited;

	private List<string>? _PerformanceStatesCache;

	private bool _PerformanceStatesInited;

	public virtual bool? AllCharacter
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.AllCharacter;
		}
	}

	public virtual bool? OnlyPlayer
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.OnlyPlayer;
		}
	}

	public virtual List<IEntityCategory>? Categories
	{
		get
		{
			if (_CategoriesInited)
			{
				return _CategoriesCache;
			}
			_CategoriesInited = true;
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			int categoriesLength = Instance.CategoriesLength;
			_CategoriesCache = new List<IEntityCategory>(categoriesLength);
			for (int i = 0; i < categoriesLength; i++)
			{
				_CategoriesCache.Add(IEntityCategory.Create(Instance.Categories(i)));
			}
			return _CategoriesCache;
		}
	}

	public virtual List<int>? EntityIds
	{
		get
		{
			if (_EntityIdsInited)
			{
				return _EntityIdsCache;
			}
			_EntityIdsInited = true;
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			int entityIdsLength = Instance.EntityIdsLength;
			_EntityIdsCache = new List<int>(entityIdsLength);
			for (int i = 0; i < entityIdsLength; i++)
			{
				_EntityIdsCache.Add(Instance.EntityIds(i));
			}
			return _EntityIdsCache;
		}
	}

	public virtual List<IEntityState>? States
	{
		get
		{
			if (_StatesInited)
			{
				return _StatesCache;
			}
			_StatesInited = true;
			if ((Instance.NullMask & 0x10) == 0)
			{
				return null;
			}
			int statesLength = Instance.StatesLength;
			_StatesCache = new List<IEntityState>(statesLength);
			for (int i = 0; i < statesLength; i++)
			{
				_StatesCache.Add(IEntityState.Create(Instance.States(i)));
			}
			return _StatesCache;
		}
	}

	public virtual List<string>? PerformanceStates
	{
		get
		{
			if (_PerformanceStatesInited)
			{
				return _PerformanceStatesCache;
			}
			_PerformanceStatesInited = true;
			if ((Instance.NullMask & 0x20) == 0)
			{
				return null;
			}
			int performanceStatesLength = Instance.PerformanceStatesLength;
			_PerformanceStatesCache = new List<string>(performanceStatesLength);
			for (int i = 0; i < performanceStatesLength; i++)
			{
				_PerformanceStatesCache.Add(Instance.PerformanceStates(i));
			}
			return _PerformanceStatesCache;
		}
	}

	public static IEntityMatch Create(Aki.UniverseEditor.Interface.Fbs.Component.IEntityMatch? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEntityMatch
		{
			Instance = instance.Value
		};
	}
}
