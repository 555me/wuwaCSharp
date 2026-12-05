using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IRecallEntry
{
	protected Aki.TDConfigMgr.Quest.Fb.IRecallEntry? FbInstance;

	protected IRecallEntry_SetValue? PocoInterface;

	public virtual int RecallId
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

	public virtual List<int> IncludeGroups
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IncludeGroups;
			}
			return PocoInterface?.IncludeGroups;
		}
		set
		{
			GetOrCreatePoco().IncludeGroups = value;
		}
	}

	public virtual List<int> ExcludeGroups
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ExcludeGroups;
			}
			return PocoInterface?.ExcludeGroups;
		}
		set
		{
			GetOrCreatePoco().ExcludeGroups = value;
		}
	}

	private IRecallEntry_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRecallEntry 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRecallEntry_SetValue());
	}

	public static IRecallEntry Create(Aki.TDConfigMgr.Quest.Fb.IRecallEntry? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRecallEntry
		{
			FbInstance = instance
		};
	}

	public static IRecallEntry CreateFromSetValue(IRecallEntry_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRecallEntry
		{
			PocoInterface = value
		};
	}

	public IRecallEntry_SetValue ToSetValue()
	{
		return new IRecallEntry_SetValue
		{
			RecallId = RecallId,
			IncludeGroups = IncludeGroups,
			ExcludeGroups = ExcludeGroups
		};
	}
}
