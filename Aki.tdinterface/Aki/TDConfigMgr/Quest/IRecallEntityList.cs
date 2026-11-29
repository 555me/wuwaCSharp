using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IRecallEntityList
{
	protected Aki.TDConfigMgr.Quest.Fb.IRecallEntityList? FbInstance;

	protected IRecallEntityList_SetValue? PocoInterface;

	public virtual int LevelId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LevelId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.LevelId;
		}
		set
		{
			GetOrCreatePoco().LevelId = value;
		}
	}

	public virtual List<int> EntityList
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityList;
			}
			return PocoInterface?.EntityList;
		}
		set
		{
			GetOrCreatePoco().EntityList = value;
		}
	}

	private IRecallEntityList_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRecallEntityList 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRecallEntityList_SetValue());
	}

	public static IRecallEntityList Create(Aki.TDConfigMgr.Quest.Fb.IRecallEntityList? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRecallEntityList
		{
			FbInstance = instance
		};
	}

	public static IRecallEntityList CreateFromSetValue(IRecallEntityList_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRecallEntityList
		{
			PocoInterface = value
		};
	}

	public IRecallEntityList_SetValue ToSetValue()
	{
		return new IRecallEntityList_SetValue
		{
			LevelId = LevelId,
			EntityList = EntityList
		};
	}
}
