using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class WuWaGoComponent : IComponentBase
{
	private IWuWaGoComponent Instance;

	private Aki.TDConfigMgr.Component.IWuWaGoEntityBase _WuWaGoEntityCache;

	private bool _WuWaGoEntityInited;

	private List<int>? _OpenAddClientTagsCache;

	private bool _OpenAddClientTagsInited;

	public override bool? Disabled
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Disabled;
		}
	}

	public override bool? EdIsLocked => null;

	public virtual Aki.TDConfigMgr.Component.IWuWaGoEntityBase WuWaGoEntity
	{
		get
		{
			if (_WuWaGoEntityInited)
			{
				return _WuWaGoEntityCache;
			}
			_WuWaGoEntityInited = true;
			_WuWaGoEntityCache = ComponentReadHelper.ReadWuWaGoComponent_WuWaGoEntity(Instance);
			return _WuWaGoEntityCache;
		}
	}

	public virtual List<int>? OpenAddClientTags
	{
		get
		{
			if (_OpenAddClientTagsInited)
			{
				return _OpenAddClientTagsCache;
			}
			_OpenAddClientTagsInited = true;
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			int openAddClientTagsLength = Instance.OpenAddClientTagsLength;
			_OpenAddClientTagsCache = new List<int>(openAddClientTagsLength);
			for (int i = 0; i < openAddClientTagsLength; i++)
			{
				_OpenAddClientTagsCache.Add(Instance.OpenAddClientTags(i));
			}
			return _OpenAddClientTagsCache;
		}
	}

	public static WuWaGoComponent Create(IWuWaGoComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new WuWaGoComponent
		{
			Instance = instance.Value
		};
	}
}
