using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IBindCrossSceneSyncKillMonster
{
	protected Aki.TDConfigMgr.Quest.Fb.IBindCrossSceneSyncKillMonster? FbInstance;

	protected IBindCrossSceneSyncKillMonster_SetValue? PocoInterface;

	public virtual List<int> EntityBundleIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityBundleIds;
			}
			return PocoInterface?.EntityBundleIds;
		}
		set
		{
			GetOrCreatePoco().EntityBundleIds = value;
		}
	}

	private IBindCrossSceneSyncKillMonster_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IBindCrossSceneSyncKillMonster 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IBindCrossSceneSyncKillMonster_SetValue());
	}

	public static IBindCrossSceneSyncKillMonster Create(Aki.TDConfigMgr.Quest.Fb.IBindCrossSceneSyncKillMonster? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IBindCrossSceneSyncKillMonster
		{
			FbInstance = instance
		};
	}

	public static IBindCrossSceneSyncKillMonster CreateFromSetValue(IBindCrossSceneSyncKillMonster_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IBindCrossSceneSyncKillMonster
		{
			PocoInterface = value
		};
	}

	public IBindCrossSceneSyncKillMonster_SetValue ToSetValue()
	{
		return new IBindCrossSceneSyncKillMonster_SetValue
		{
			EntityBundleIds = EntityBundleIds
		};
	}
}
