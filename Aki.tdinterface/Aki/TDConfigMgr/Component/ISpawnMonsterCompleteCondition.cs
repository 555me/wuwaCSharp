using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ISpawnMonsterCompleteCondition
{
	protected Aki.TDConfigMgr.Component.Fb.ISpawnMonsterCompleteCondition? FbInstance;

	protected ISpawnMonsterCompleteCondition_SetValue? PocoInterface;

	public virtual ESpawnMonsterCompleteCondition Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESpawnMonsterCompleteCondition.AllKill;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ISpawnMonsterCompleteCondition_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISpawnMonsterCompleteCondition 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISpawnMonsterCompleteCondition_SetValue());
	}

	public static ISpawnMonsterCompleteCondition Create(Aki.TDConfigMgr.Component.Fb.ISpawnMonsterCompleteCondition? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISpawnMonsterCompleteCondition
		{
			FbInstance = instance
		};
	}

	public static ISpawnMonsterCompleteCondition CreateFromSetValue(ISpawnMonsterCompleteCondition_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISpawnMonsterCompleteCondition
		{
			PocoInterface = value
		};
	}

	public ISpawnMonsterCompleteCondition_SetValue ToSetValue()
	{
		return new ISpawnMonsterCompleteCondition_SetValue
		{
			Type = Type
		};
	}
}
