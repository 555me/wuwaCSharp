using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IEntityMatch
{
	protected Aki.TDConfigMgr.Component.Fb.IEntityMatch? FbInstance;

	protected IEntityMatch_SetValue? PocoInterface;

	private List<IEntityCategory>? _CategoriesCache;

	private bool _CategoriesInited;

	private List<IEntityState>? _StatesCache;

	private bool _StatesInited;

	public virtual bool? AllCharacter
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AllCharacter;
			}
			return PocoInterface?.AllCharacter;
		}
		set
		{
			GetOrCreatePoco().AllCharacter = value;
		}
	}

	public virtual bool? OnlyPlayer
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.OnlyPlayer;
			}
			return PocoInterface?.OnlyPlayer;
		}
		set
		{
			GetOrCreatePoco().OnlyPlayer = value;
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
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IEntityCategory> categories = FbInstance.Categories;
				if (categories != null)
				{
					_CategoriesCache = new List<IEntityCategory>(categories.Count);
					for (int i = 0; i < categories.Count; i++)
					{
						_CategoriesCache.Add(IEntityCategory.Create(categories[i]));
					}
				}
			}
			else
			{
				_CategoriesCache = PocoInterface?.Categories;
			}
			return _CategoriesCache;
		}
		set
		{
			GetOrCreatePoco().Categories = value;
			_CategoriesInited = false;
		}
	}

	public virtual List<int>? EntityIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityIds;
			}
			return PocoInterface?.EntityIds;
		}
		set
		{
			GetOrCreatePoco().EntityIds = value;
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
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IEntityState> states = FbInstance.States;
				if (states != null)
				{
					_StatesCache = new List<IEntityState>(states.Count);
					for (int i = 0; i < states.Count; i++)
					{
						_StatesCache.Add(IEntityState.Create(states[i]));
					}
				}
			}
			else
			{
				_StatesCache = PocoInterface?.States;
			}
			return _StatesCache;
		}
		set
		{
			GetOrCreatePoco().States = value;
			_StatesInited = false;
		}
	}

	public virtual List<string>? PerformanceStates
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PerformanceStates;
			}
			return PocoInterface?.PerformanceStates;
		}
		set
		{
			GetOrCreatePoco().PerformanceStates = value;
		}
	}

	private IEntityMatch_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEntityMatch 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEntityMatch_SetValue());
	}

	public static IEntityMatch Create(Aki.TDConfigMgr.Component.Fb.IEntityMatch? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEntityMatch
		{
			FbInstance = instance
		};
	}

	public static IEntityMatch CreateFromSetValue(IEntityMatch_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEntityMatch
		{
			PocoInterface = value
		};
	}

	public IEntityMatch_SetValue ToSetValue()
	{
		return new IEntityMatch_SetValue
		{
			AllCharacter = AllCharacter,
			OnlyPlayer = OnlyPlayer,
			Categories = Categories,
			EntityIds = EntityIds,
			States = States,
			PerformanceStates = PerformanceStates
		};
	}
}
