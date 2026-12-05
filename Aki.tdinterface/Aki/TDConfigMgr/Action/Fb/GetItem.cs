using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class GetItem : ActionParams
{
	private IGetItem Instance;

	private List<IItemData> _ItemsCache;

	private bool _ItemsInited;

	private IItemGetUiConfigSpecialQuest? _UiConfigCache;

	private bool _UiConfigInited;

	public virtual List<IItemData> Items
	{
		get
		{
			if (_ItemsInited)
			{
				return _ItemsCache;
			}
			_ItemsInited = true;
			int itemsLength = Instance.ItemsLength;
			_ItemsCache = new List<IItemData>(itemsLength);
			for (int i = 0; i < itemsLength; i++)
			{
				_ItemsCache.Add(IItemData.Create(Instance.Items(i)));
			}
			return _ItemsCache;
		}
	}

	public virtual EItemGetUiType? UiType
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return (EItemGetUiType)Instance.UiType;
		}
	}

	public virtual IItemGetUiConfigSpecialQuest? UiConfig
	{
		get
		{
			if (_UiConfigInited)
			{
				return _UiConfigCache;
			}
			_UiConfigInited = true;
			_UiConfigCache = IItemGetUiConfigSpecialQuest.Create(Instance.UiConfig);
			return _UiConfigCache;
		}
	}

	public static GetItem Create(IGetItem? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new GetItem
		{
			Instance = instance.Value
		};
	}
}
