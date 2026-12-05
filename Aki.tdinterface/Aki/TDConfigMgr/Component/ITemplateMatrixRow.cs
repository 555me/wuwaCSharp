using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ITemplateMatrixRow
{
	protected Aki.TDConfigMgr.Component.Fb.ITemplateMatrixRow? FbInstance;

	protected ITemplateMatrixRow_SetValue? PocoInterface;

	private List<ISpawnTemplateEntityConfig> _ItemsCache;

	private bool _ItemsInited;

	public virtual List<ISpawnTemplateEntityConfig> Items
	{
		get
		{
			if (_ItemsInited)
			{
				return _ItemsCache;
			}
			_ItemsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.ISpawnTemplateEntityConfig> items = FbInstance.Items;
				if (items != null)
				{
					_ItemsCache = new List<ISpawnTemplateEntityConfig>(items.Count);
					for (int i = 0; i < items.Count; i++)
					{
						_ItemsCache.Add(ISpawnTemplateEntityConfig.Create(items[i]));
					}
				}
			}
			else
			{
				_ItemsCache = PocoInterface?.Items;
			}
			return _ItemsCache;
		}
		set
		{
			GetOrCreatePoco().Items = value;
			_ItemsInited = false;
		}
	}

	private ITemplateMatrixRow_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITemplateMatrixRow 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITemplateMatrixRow_SetValue());
	}

	public static ITemplateMatrixRow Create(Aki.TDConfigMgr.Component.Fb.ITemplateMatrixRow? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITemplateMatrixRow
		{
			FbInstance = instance
		};
	}

	public static ITemplateMatrixRow CreateFromSetValue(ITemplateMatrixRow_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITemplateMatrixRow
		{
			PocoInterface = value
		};
	}

	public ITemplateMatrixRow_SetValue ToSetValue()
	{
		return new ITemplateMatrixRow_SetValue
		{
			Items = Items
		};
	}
}
