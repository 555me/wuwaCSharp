using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IAreaQuestTracking
{
	protected Aki.TDConfigMgr.Quest.Fb.IAreaQuestTracking? FbInstance;

	protected IAreaQuestTracking_SetValue? PocoInterface;

	public virtual int QuestId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.QuestId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.QuestId;
		}
		set
		{
			GetOrCreatePoco().QuestId = value;
		}
	}

	public virtual int NodeId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.NodeId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.NodeId;
		}
		set
		{
			GetOrCreatePoco().NodeId = value;
		}
	}

	public virtual List<int> AreaIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AreaIds;
			}
			return PocoInterface?.AreaIds;
		}
		set
		{
			GetOrCreatePoco().AreaIds = value;
		}
	}

	private IAreaQuestTracking_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAreaQuestTracking 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAreaQuestTracking_SetValue());
	}

	public static IAreaQuestTracking Create(Aki.TDConfigMgr.Quest.Fb.IAreaQuestTracking? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAreaQuestTracking
		{
			FbInstance = instance
		};
	}

	public static IAreaQuestTracking CreateFromSetValue(IAreaQuestTracking_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAreaQuestTracking
		{
			PocoInterface = value
		};
	}

	public IAreaQuestTracking_SetValue ToSetValue()
	{
		return new IAreaQuestTracking_SetValue
		{
			QuestId = QuestId,
			NodeId = NodeId,
			AreaIds = AreaIds
		};
	}
}
