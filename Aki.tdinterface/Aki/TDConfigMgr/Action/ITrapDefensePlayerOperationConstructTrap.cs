using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITrapDefensePlayerOperationConstructTrap : ITrapDefensePlayerOperationType
{
	protected new Aki.TDConfigMgr.Action.Fb.ITrapDefensePlayerOperationConstructTrap? FbInstance;

	protected new ITrapDefensePlayerOperationConstructTrap_SetValue? PocoInterface;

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

	private ITrapDefensePlayerOperationConstructTrap_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITrapDefensePlayerOperationConstructTrap 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITrapDefensePlayerOperationConstructTrap_SetValue());
	}

	public static ITrapDefensePlayerOperationConstructTrap Create(Aki.TDConfigMgr.Action.Fb.ITrapDefensePlayerOperationConstructTrap? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITrapDefensePlayerOperationConstructTrap
		{
			FbInstance = instance
		};
	}

	public static ITrapDefensePlayerOperationConstructTrap CreateFromSetValue(ITrapDefensePlayerOperationConstructTrap_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITrapDefensePlayerOperationConstructTrap
		{
			PocoInterface = value
		};
	}

	public new ITrapDefensePlayerOperationConstructTrap_SetValue ToSetValue()
	{
		return new ITrapDefensePlayerOperationConstructTrap_SetValue
		{
			Type = Type
		};
	}
}
