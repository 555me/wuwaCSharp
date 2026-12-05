using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IQuestRecallConfig : IRecallConfig
{
	protected new Aki.TDConfigMgr.Quest.Fb.IQuestRecallConfig? FbInstance;

	protected new IQuestRecallConfig_SetValue? PocoInterface;

	private List<IRecallEntityList> _RecallEntityListCache;

	private bool _RecallEntityListInited;

	public override int RecallId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RecallId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.RecallId;
		}
		set
		{
			GetOrCreatePoco().RecallId = value;
		}
	}

	public virtual List<IRecallEntityList> RecallEntityList
	{
		get
		{
			if (_RecallEntityListInited)
			{
				return _RecallEntityListCache;
			}
			_RecallEntityListInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Quest.Fb.IRecallEntityList> recallEntityList = FbInstance.RecallEntityList;
				if (recallEntityList != null)
				{
					_RecallEntityListCache = new List<IRecallEntityList>(recallEntityList.Count);
					for (int i = 0; i < recallEntityList.Count; i++)
					{
						_RecallEntityListCache.Add(IRecallEntityList.Create(recallEntityList[i]));
					}
				}
			}
			else
			{
				_RecallEntityListCache = PocoInterface?.RecallEntityList;
			}
			return _RecallEntityListCache;
		}
		set
		{
			GetOrCreatePoco().RecallEntityList = value;
			_RecallEntityListInited = false;
		}
	}

	private IQuestRecallConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IQuestRecallConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IQuestRecallConfig_SetValue());
	}

	public static IQuestRecallConfig Create(Aki.TDConfigMgr.Quest.Fb.IQuestRecallConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IQuestRecallConfig
		{
			FbInstance = instance
		};
	}

	public static IQuestRecallConfig CreateFromSetValue(IQuestRecallConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IQuestRecallConfig
		{
			PocoInterface = value
		};
	}

	public new IQuestRecallConfig_SetValue ToSetValue()
	{
		return new IQuestRecallConfig_SetValue
		{
			RecallId = RecallId,
			RecallEntityList = RecallEntityList
		};
	}
}
