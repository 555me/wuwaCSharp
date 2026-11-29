using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ICategoryMatchingCondition
{
	protected Aki.TDConfigMgr.Component.Fb.ICategoryMatchingCondition? FbInstance;

	protected ICategoryMatchingCondition_SetValue? PocoInterface;

	private IDynamicEntityMatch _EntityMatchCache;

	private bool _EntityMatchInited;

	public virtual IDynamicEntityMatch? EntityMatch
	{
		get
		{
			if (_EntityMatchInited)
			{
				return _EntityMatchCache;
			}
			_EntityMatchInited = true;
			if (FbInstance != null)
			{
				_EntityMatchCache = IDynamicEntityMatch.Create(FbInstance.EntityMatch);
			}
			else
			{
				_EntityMatchCache = PocoInterface?.EntityMatch;
			}
			return _EntityMatchCache;
		}
		set
		{
			GetOrCreatePoco().EntityMatch = value;
			_EntityMatchInited = false;
		}
	}

	public virtual string? SelfState
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SelfState;
			}
			return PocoInterface?.SelfState;
		}
		set
		{
			GetOrCreatePoco().SelfState = value;
		}
	}

	private ICategoryMatchingCondition_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICategoryMatchingCondition 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICategoryMatchingCondition_SetValue());
	}

	public static ICategoryMatchingCondition Create(Aki.TDConfigMgr.Component.Fb.ICategoryMatchingCondition? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICategoryMatchingCondition
		{
			FbInstance = instance
		};
	}

	public static ICategoryMatchingCondition CreateFromSetValue(ICategoryMatchingCondition_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICategoryMatchingCondition
		{
			PocoInterface = value
		};
	}

	public ICategoryMatchingCondition_SetValue ToSetValue()
	{
		return new ICategoryMatchingCondition_SetValue
		{
			EntityMatch = EntityMatch,
			SelfState = SelfState
		};
	}
}
