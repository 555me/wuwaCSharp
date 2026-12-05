using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IBvbEndTurn : IBvbPlayerOperationType
{
	protected new Aki.TDConfigMgr.Action.Fb.IBvbEndTurn? FbInstance;

	protected new IBvbEndTurn_SetValue? PocoInterface;

	public override EBvbPlayerOperationType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EBvbPlayerOperationType.BvbDeploy;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IBvbEndTurn_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IBvbEndTurn 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IBvbEndTurn_SetValue());
	}

	public static IBvbEndTurn Create(Aki.TDConfigMgr.Action.Fb.IBvbEndTurn? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IBvbEndTurn
		{
			FbInstance = instance
		};
	}

	public static IBvbEndTurn CreateFromSetValue(IBvbEndTurn_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IBvbEndTurn
		{
			PocoInterface = value
		};
	}

	public new IBvbEndTurn_SetValue ToSetValue()
	{
		return new IBvbEndTurn_SetValue
		{
			Type = Type
		};
	}
}
