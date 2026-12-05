using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IRecallEntityConfig
{
	protected Aki.TDConfigMgr.Quest.Fb.IRecallEntityConfig? FbInstance;

	protected IRecallEntityConfig_SetValue? PocoInterface;

	private List<IRecallEntityGroup> _EntityGroupsCache;

	private bool _EntityGroupsInited;

	private List<IRecallEntry> _RecallsCache;

	private bool _RecallsInited;

	public virtual List<IRecallEntityGroup> EntityGroups
	{
		get
		{
			if (_EntityGroupsInited)
			{
				return _EntityGroupsCache;
			}
			_EntityGroupsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Quest.Fb.IRecallEntityGroup> entityGroups = FbInstance.EntityGroups;
				if (entityGroups != null)
				{
					_EntityGroupsCache = new List<IRecallEntityGroup>(entityGroups.Count);
					for (int i = 0; i < entityGroups.Count; i++)
					{
						_EntityGroupsCache.Add(IRecallEntityGroup.Create(entityGroups[i]));
					}
				}
			}
			else
			{
				_EntityGroupsCache = PocoInterface?.EntityGroups;
			}
			return _EntityGroupsCache;
		}
		set
		{
			GetOrCreatePoco().EntityGroups = value;
			_EntityGroupsInited = false;
		}
	}

	public virtual List<IRecallEntry> Recalls
	{
		get
		{
			if (_RecallsInited)
			{
				return _RecallsCache;
			}
			_RecallsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Quest.Fb.IRecallEntry> recalls = FbInstance.Recalls;
				if (recalls != null)
				{
					_RecallsCache = new List<IRecallEntry>(recalls.Count);
					for (int i = 0; i < recalls.Count; i++)
					{
						_RecallsCache.Add(IRecallEntry.Create(recalls[i]));
					}
				}
			}
			else
			{
				_RecallsCache = PocoInterface?.Recalls;
			}
			return _RecallsCache;
		}
		set
		{
			GetOrCreatePoco().Recalls = value;
			_RecallsInited = false;
		}
	}

	private IRecallEntityConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRecallEntityConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRecallEntityConfig_SetValue());
	}

	public static IRecallEntityConfig Create(Aki.TDConfigMgr.Quest.Fb.IRecallEntityConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRecallEntityConfig
		{
			FbInstance = instance
		};
	}

	public static IRecallEntityConfig CreateFromSetValue(IRecallEntityConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRecallEntityConfig
		{
			PocoInterface = value
		};
	}

	public IRecallEntityConfig_SetValue ToSetValue()
	{
		return new IRecallEntityConfig_SetValue
		{
			EntityGroups = EntityGroups,
			Recalls = Recalls
		};
	}
}
