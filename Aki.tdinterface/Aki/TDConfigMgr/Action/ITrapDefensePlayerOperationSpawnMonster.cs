using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITrapDefensePlayerOperationSpawnMonster : ITrapDefensePlayerOperationType
{
	protected new Aki.TDConfigMgr.Action.Fb.ITrapDefensePlayerOperationSpawnMonster? FbInstance;

	protected new ITrapDefensePlayerOperationSpawnMonster_SetValue? PocoInterface;

	public override ETrapDefensePlayerOperationType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETrapDefensePlayerOperationType.SpawnMonster;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ITrapDefensePlayerOperationSpawnMonster_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITrapDefensePlayerOperationSpawnMonster 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITrapDefensePlayerOperationSpawnMonster_SetValue());
	}

	public static ITrapDefensePlayerOperationSpawnMonster Create(Aki.TDConfigMgr.Action.Fb.ITrapDefensePlayerOperationSpawnMonster? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITrapDefensePlayerOperationSpawnMonster
		{
			FbInstance = instance
		};
	}

	public static ITrapDefensePlayerOperationSpawnMonster CreateFromSetValue(ITrapDefensePlayerOperationSpawnMonster_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITrapDefensePlayerOperationSpawnMonster
		{
			PocoInterface = value
		};
	}

	public new ITrapDefensePlayerOperationSpawnMonster_SetValue ToSetValue()
	{
		return new ITrapDefensePlayerOperationSpawnMonster_SetValue
		{
			Type = Type
		};
	}
}
