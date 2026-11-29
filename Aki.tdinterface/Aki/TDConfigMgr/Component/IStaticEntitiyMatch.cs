using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IStaticEntitiyMatch
{
	protected Aki.TDConfigMgr.Component.Fb.IStaticEntitiyMatch? FbInstance;

	protected IStaticEntitiyMatch_SetValue? PocoInterface;

	private IEntityCategory _CategoryCache;

	private bool _CategoryInited;

	public virtual IEntityCategory? Category
	{
		get
		{
			if (_CategoryInited)
			{
				return _CategoryCache;
			}
			_CategoryInited = true;
			if (FbInstance != null)
			{
				_CategoryCache = IEntityCategory.Create(FbInstance.Category);
			}
			else
			{
				_CategoryCache = PocoInterface?.Category;
			}
			return _CategoryCache;
		}
		set
		{
			GetOrCreatePoco().Category = value;
			_CategoryInited = false;
		}
	}

	public virtual EEntityCategory? CategoryType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CategoryType;
			}
			return PocoInterface?.CategoryType;
		}
		set
		{
			GetOrCreatePoco().CategoryType = value;
		}
	}

	private IStaticEntitiyMatch_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IStaticEntitiyMatch 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IStaticEntitiyMatch_SetValue());
	}

	public static IStaticEntitiyMatch Create(Aki.TDConfigMgr.Component.Fb.IStaticEntitiyMatch? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IStaticEntitiyMatch
		{
			FbInstance = instance
		};
	}

	public static IStaticEntitiyMatch CreateFromSetValue(IStaticEntitiyMatch_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IStaticEntitiyMatch
		{
			PocoInterface = value
		};
	}

	public IStaticEntitiyMatch_SetValue ToSetValue()
	{
		return new IStaticEntitiyMatch_SetValue
		{
			Category = Category,
			CategoryType = CategoryType
		};
	}
}
