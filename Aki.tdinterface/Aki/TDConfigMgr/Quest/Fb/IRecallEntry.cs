using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IRecallEntry
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IRecallEntry Instance;

	private List<int> _IncludeGroupsCache;

	private bool _IncludeGroupsInited;

	private List<int> _ExcludeGroupsCache;

	private bool _ExcludeGroupsInited;

	public virtual int RecallId => Instance.RecallId;

	public virtual List<int> IncludeGroups
	{
		get
		{
			if (_IncludeGroupsInited)
			{
				return _IncludeGroupsCache;
			}
			_IncludeGroupsInited = true;
			int includeGroupsLength = Instance.IncludeGroupsLength;
			_IncludeGroupsCache = new List<int>(includeGroupsLength);
			for (int i = 0; i < includeGroupsLength; i++)
			{
				_IncludeGroupsCache.Add(Instance.IncludeGroups(i));
			}
			return _IncludeGroupsCache;
		}
	}

	public virtual List<int> ExcludeGroups
	{
		get
		{
			if (_ExcludeGroupsInited)
			{
				return _ExcludeGroupsCache;
			}
			_ExcludeGroupsInited = true;
			int excludeGroupsLength = Instance.ExcludeGroupsLength;
			_ExcludeGroupsCache = new List<int>(excludeGroupsLength);
			for (int i = 0; i < excludeGroupsLength; i++)
			{
				_ExcludeGroupsCache.Add(Instance.ExcludeGroups(i));
			}
			return _ExcludeGroupsCache;
		}
	}

	public static IRecallEntry Create(Aki.UniverseEditor.Interface.Fbs.Quest.IRecallEntry? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRecallEntry
		{
			Instance = instance.Value
		};
	}
}
