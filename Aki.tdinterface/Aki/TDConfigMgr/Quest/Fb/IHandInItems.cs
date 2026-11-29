using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IHandInItems
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IHandInItems Instance;

	private List<IHandInItem>? _ItemsCache;

	private bool _ItemsInited;

	private IHandInGroup? _GroupConfigCache;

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
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int itemsLength = Instance.ItemsLength;
			_ItemsCache = new List<IHandInItem>(itemsLength);
			for (int i = 0; i < itemsLength; i++)
			{
				_ItemsCache.Add(IHandInItem.Create(Instance.Items(i)));
			}
			return _ItemsCache;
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
			_GroupConfigCache = IHandInGroup.Create(Instance.GroupConfig);
			return _GroupConfigCache;
		}
	}

	public virtual string? TidTitleText => Instance.TidTitleText;

	public virtual string TidDescText => Instance.TidDescText;

	public virtual bool RepeatItems => Instance.RepeatItems;

	public virtual string? EdTidTitleText => null;

	public virtual string? EdTidDescText => null;

	public static IHandInItems Create(Aki.UniverseEditor.Interface.Fbs.Quest.IHandInItems? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IHandInItems
		{
			Instance = instance.Value
		};
	}
}
