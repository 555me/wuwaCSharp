using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITrapDefensePlayerOperationType
{
	protected Aki.TDConfigMgr.Action.Fb.ITrapDefensePlayerOperationType? FbInstance;

	protected ITrapDefensePlayerOperationType_SetValue? PocoInterface;

	public virtual ETrapDefensePlayerOperationType Type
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

	private ITrapDefensePlayerOperationType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITrapDefensePlayerOperationType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITrapDefensePlayerOperationType_SetValue());
	}

	public static ITrapDefensePlayerOperationType Create(Aki.TDConfigMgr.Action.Fb.ITrapDefensePlayerOperationType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITrapDefensePlayerOperationType
		{
			FbInstance = instance
		};
	}

	public static ITrapDefensePlayerOperationType CreateFromSetValue(ITrapDefensePlayerOperationType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITrapDefensePlayerOperationType
		{
			PocoInterface = value
		};
	}

	public ITrapDefensePlayerOperationType_SetValue ToSetValue()
	{
		return new ITrapDefensePlayerOperationType_SetValue
		{
			Type = Type
		};
	}
}
