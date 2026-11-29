using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IHandInItems
{
	protected Aki.TDConfigMgr.Quest.Fb.IHandInItems? FbInstance;

	protected IHandInItems_SetValue? PocoInterface;

	private List<IHandInItem>? _ItemsCache;

	private bool _ItemsInited;

	private IHandInGroup _GroupConfigCache;

	private bool _GroupConfigInited;

	public virtual List<IHandInItem>? Items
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
				List<Aki.TDConfigMgr.Quest.Fb.IHandInItem> items = FbInstance.Items;
				if (items != null)
				{
					_ItemsCache = new List<IHandInItem>(items.Count);
					for (int i = 0; i < items.Count; i++)
					{
						_ItemsCache.Add(IHandInItem.Create(items[i]));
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

	public virtual IHandInGroup? GroupConfig
	{
		get
		{
			if (_GroupConfigInited)
			{
				return _GroupConfigCache;
			}
			_GroupConfigInited = true;
			if (FbInstance != null)
			{
				_GroupConfigCache = IHandInGroup.Create(FbInstance.GroupConfig);
			}
			else
			{
				_GroupConfigCache = PocoInterface?.GroupConfig;
			}
			return _GroupConfigCache;
		}
		set
		{
			GetOrCreatePoco().GroupConfig = value;
			_GroupConfigInited = false;
		}
	}

	public virtual string? TidTitleText
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TidTitleText;
			}
			return PocoInterface?.TidTitleText;
		}
		set
		{
			GetOrCreatePoco().TidTitleText = value;
		}
	}

	public virtual string TidDescText
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TidDescText;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.TidDescText;
		}
		set
		{
			GetOrCreatePoco().TidDescText = value;
		}
	}

	public virtual bool RepeatItems
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RepeatItems;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.RepeatItems;
		}
		set
		{
			GetOrCreatePoco().RepeatItems = value;
		}
	}

	public virtual string? EdTidTitleText
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdTidTitleText;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdTidTitleText = value;
		}
	}

	public virtual string? EdTidDescText
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdTidDescText;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdTidDescText = value;
		}
	}

	private IHandInItems_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IHandInItems 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IHandInItems_SetValue());
	}

	public static IHandInItems Create(Aki.TDConfigMgr.Quest.Fb.IHandInItems? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHandInItems
		{
			FbInstance = instance
		};
	}

	public static IHandInItems CreateFromSetValue(IHandInItems_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHandInItems
		{
			PocoInterface = value
		};
	}

	public IHandInItems_SetValue ToSetValue()
	{
		return new IHandInItems_SetValue
		{
			Items = Items,
			GroupConfig = GroupConfig,
			TidTitleText = TidTitleText,
			TidDescText = TidDescText,
			RepeatItems = RepeatItems,
			EdTidTitleText = EdTidTitleText,
			EdTidDescText = EdTidDescText
		};
	}
}
