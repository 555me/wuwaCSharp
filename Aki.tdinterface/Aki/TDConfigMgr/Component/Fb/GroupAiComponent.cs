using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class GroupAiComponent : IComponentBase
{
	private IGroupAiComponent Instance;

	private List<int> _EntitiesCache;

	private bool _EntitiesInited;

	private Aki.TDConfigMgr.Component.IGroupAiMode _OptionCache;

	private bool _OptionInited;

	private List<string>? _SyncTagsCache;

	private bool _SyncTagsInited;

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

	public virtual List<int> Entities
	{
		get
		{
			if (_EntitiesInited)
			{
				return _EntitiesCache;
			}
			_EntitiesInited = true;
			int entitiesLength = Instance.EntitiesLength;
			_EntitiesCache = new List<int>(entitiesLength);
			for (int i = 0; i < entitiesLength; i++)
			{
				_EntitiesCache.Add(Instance.Entities(i));
			}
			return _EntitiesCache;
		}
	}

	public virtual Aki.TDConfigMgr.Component.IGroupAiMode Option
	{
		get
		{
			if (_OptionInited)
			{
				return _OptionCache;
			}
			_OptionInited = true;
			_OptionCache = ComponentReadHelper.ReadGroupAiComponent_Option(Instance);
			return _OptionCache;
		}
	}

	public virtual List<string>? SyncTags
	{
		get
		{
			if (_SyncTagsInited)
			{
				return _SyncTagsCache;
			}
			_SyncTagsInited = true;
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			int syncTagsLength = Instance.SyncTagsLength;
			_SyncTagsCache = new List<string>(syncTagsLength);
			for (int i = 0; i < syncTagsLength; i++)
			{
				_SyncTagsCache.Add(Instance.SyncTags(i));
			}
			return _SyncTagsCache;
		}
	}

	public static GroupAiComponent Create(IGroupAiComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new GroupAiComponent
		{
			Instance = instance.Value
		};
	}
}
