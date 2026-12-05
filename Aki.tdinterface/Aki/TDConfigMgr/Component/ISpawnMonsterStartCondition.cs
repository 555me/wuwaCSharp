using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ISpawnMonsterStartCondition
{
	protected Aki.TDConfigMgr.Component.Fb.ISpawnMonsterStartCondition? FbInstance;

	protected ISpawnMonsterStartCondition_SetValue? PocoInterface;

	public virtual ESpawnMonsterStartCondition Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESpawnMonsterStartCondition.Immediate;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ISpawnMonsterStartCondition_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISpawnMonsterStartCondition 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISpawnMonsterStartCondition_SetValue());
	}

	public static ISpawnMonsterStartCondition Create(Aki.TDConfigMgr.Component.Fb.ISpawnMonsterStartCondition? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISpawnMonsterStartCondition
		{
			FbInstance = instance
		};
	}

	public static ISpawnMonsterStartCondition CreateFromSetValue(ISpawnMonsterStartCondition_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISpawnMonsterStartCondition
		{
			PocoInterface = value
		};
	}

	public ISpawnMonsterStartCondition_SetValue ToSetValue()
	{
		return new ISpawnMonsterStartCondition_SetValue
		{
			Type = Type
		};
	}
}
