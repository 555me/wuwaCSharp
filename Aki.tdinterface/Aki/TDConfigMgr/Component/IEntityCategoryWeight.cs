using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IEntityCategoryWeight
{
	protected Aki.TDConfigMgr.Component.Fb.IEntityCategoryWeight? FbInstance;

	protected IEntityCategoryWeight_SetValue? PocoInterface;

	private IStaticEntitiyMatch _EntitiyMatchCache;

	private bool _EntitiyMatchInited;

	public virtual IStaticEntitiyMatch EntitiyMatch
	{
		get
		{
			if (_EntitiyMatchInited)
			{
				return _EntitiyMatchCache;
			}
			_EntitiyMatchInited = true;
			if (FbInstance != null)
			{
				_EntitiyMatchCache = IStaticEntitiyMatch.Create(FbInstance.EntitiyMatch);
			}
			else
			{
				_EntitiyMatchCache = PocoInterface?.EntitiyMatch;
			}
			return _EntitiyMatchCache;
		}
		set
		{
			GetOrCreatePoco().EntitiyMatch = value;
			_EntitiyMatchInited = false;
		}
	}

	public virtual int Weight
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Weight;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Weight;
		}
		set
		{
			GetOrCreatePoco().Weight = value;
		}
	}

	private IEntityCategoryWeight_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEntityCategoryWeight 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEntityCategoryWeight_SetValue());
	}

	public static IEntityCategoryWeight Create(Aki.TDConfigMgr.Component.Fb.IEntityCategoryWeight? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEntityCategoryWeight
		{
			FbInstance = instance
		};
	}

	public static IEntityCategoryWeight CreateFromSetValue(IEntityCategoryWeight_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEntityCategoryWeight
		{
			PocoInterface = value
		};
	}

	public IEntityCategoryWeight_SetValue ToSetValue()
	{
		return new IEntityCategoryWeight_SetValue
		{
			EntitiyMatch = EntitiyMatch,
			Weight = Weight
		};
	}
}
