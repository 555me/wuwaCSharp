using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITrapDefensePlayerOperationRecycleTrap : ITrapDefensePlayerOperationType
{
	protected new Aki.TDConfigMgr.Action.Fb.ITrapDefensePlayerOperationRecycleTrap? FbInstance;

	protected new ITrapDefensePlayerOperationRecycleTrap_SetValue? PocoInterface;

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

	private ITrapDefensePlayerOperationRecycleTrap_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITrapDefensePlayerOperationRecycleTrap 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITrapDefensePlayerOperationRecycleTrap_SetValue());
	}

	public static ITrapDefensePlayerOperationRecycleTrap Create(Aki.TDConfigMgr.Action.Fb.ITrapDefensePlayerOperationRecycleTrap? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITrapDefensePlayerOperationRecycleTrap
		{
			FbInstance = instance
		};
	}

	public static ITrapDefensePlayerOperationRecycleTrap CreateFromSetValue(ITrapDefensePlayerOperationRecycleTrap_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITrapDefensePlayerOperationRecycleTrap
		{
			PocoInterface = value
		};
	}

	public new ITrapDefensePlayerOperationRecycleTrap_SetValue ToSetValue()
	{
		return new ITrapDefensePlayerOperationRecycleTrap_SetValue
		{
			Type = Type
		};
	}
}
