using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IMonsterMergedHpBarSettings
{
	protected Aki.TDConfigMgr.Quest.Fb.IMonsterMergedHpBarSettings? FbInstance;

	protected IMonsterMergedHpBarSettings_SetValue? PocoInterface;

	public virtual List<long>? DisplayBuffIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DisplayBuffIds;
			}
			return PocoInterface?.DisplayBuffIds;
		}
		set
		{
			GetOrCreatePoco().DisplayBuffIds = value;
		}
	}

	private IMonsterMergedHpBarSettings_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMonsterMergedHpBarSettings 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMonsterMergedHpBarSettings_SetValue());
	}

	public static IMonsterMergedHpBarSettings Create(Aki.TDConfigMgr.Quest.Fb.IMonsterMergedHpBarSettings? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMonsterMergedHpBarSettings
		{
			FbInstance = instance
		};
	}

	public static IMonsterMergedHpBarSettings CreateFromSetValue(IMonsterMergedHpBarSettings_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMonsterMergedHpBarSettings
		{
			PocoInterface = value
		};
	}

	public IMonsterMergedHpBarSettings_SetValue ToSetValue()
	{
		return new IMonsterMergedHpBarSettings_SetValue
		{
			DisplayBuffIds = DisplayBuffIds
		};
	}
}
