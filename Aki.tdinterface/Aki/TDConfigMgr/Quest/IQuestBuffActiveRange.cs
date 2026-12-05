using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IQuestBuffActiveRange
{
	protected Aki.TDConfigMgr.Quest.Fb.IQuestBuffActiveRange? FbInstance;

	protected IQuestBuffActiveRange_SetValue? PocoInterface;

	private IQuestBuffActiveCenterRange _QuestBuffActiveCenterRangeCache;

	private bool _QuestBuffActiveCenterRangeInited;

	public virtual IQuestBuffActiveCenterRange? QuestBuffActiveCenterRange
	{
		get
		{
			if (_QuestBuffActiveCenterRangeInited)
			{
				return _QuestBuffActiveCenterRangeCache;
			}
			_QuestBuffActiveCenterRangeInited = true;
			if (FbInstance != null)
			{
				_QuestBuffActiveCenterRangeCache = IQuestBuffActiveCenterRange.Create(FbInstance.QuestBuffActiveCenterRange);
			}
			else
			{
				_QuestBuffActiveCenterRangeCache = PocoInterface?.QuestBuffActiveCenterRange;
			}
			return _QuestBuffActiveCenterRangeCache;
		}
		set
		{
			GetOrCreatePoco().QuestBuffActiveCenterRange = value;
			_QuestBuffActiveCenterRangeInited = false;
		}
	}

	public virtual List<int>? QuestBuffActiveRangeEntities
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.QuestBuffActiveRangeEntities;
			}
			return PocoInterface?.QuestBuffActiveRangeEntities;
		}
		set
		{
			GetOrCreatePoco().QuestBuffActiveRangeEntities = value;
		}
	}

	public virtual List<int>? QuestBuffActiveRangeAreaIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.QuestBuffActiveRangeAreaIds;
			}
			return PocoInterface?.QuestBuffActiveRangeAreaIds;
		}
		set
		{
			GetOrCreatePoco().QuestBuffActiveRangeAreaIds = value;
		}
	}

	private IQuestBuffActiveRange_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IQuestBuffActiveRange 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IQuestBuffActiveRange_SetValue());
	}

	public static IQuestBuffActiveRange Create(Aki.TDConfigMgr.Quest.Fb.IQuestBuffActiveRange? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IQuestBuffActiveRange
		{
			FbInstance = instance
		};
	}

	public static IQuestBuffActiveRange CreateFromSetValue(IQuestBuffActiveRange_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IQuestBuffActiveRange
		{
			PocoInterface = value
		};
	}

	public IQuestBuffActiveRange_SetValue ToSetValue()
	{
		return new IQuestBuffActiveRange_SetValue
		{
			QuestBuffActiveCenterRange = QuestBuffActiveCenterRange,
			QuestBuffActiveRangeEntities = QuestBuffActiveRangeEntities,
			QuestBuffActiveRangeAreaIds = QuestBuffActiveRangeAreaIds
		};
	}
}
