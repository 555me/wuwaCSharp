using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IClientEnableAllPlayerOperation : ClientSetPlayerOperationRestriction
{
	protected new Aki.TDConfigMgr.Action.Fb.IClientEnableAllPlayerOperation? FbInstance;

	protected new IClientEnableAllPlayerOperation_SetValue? PocoInterface;

	public override EPlayerOperationType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPlayerOperationType.EnableAll;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IClientEnableAllPlayerOperation_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IClientEnableAllPlayerOperation 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IClientEnableAllPlayerOperation_SetValue());
	}

	public static IClientEnableAllPlayerOperation Create(Aki.TDConfigMgr.Action.Fb.IClientEnableAllPlayerOperation? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IClientEnableAllPlayerOperation
		{
			FbInstance = instance
		};
	}

	public static IClientEnableAllPlayerOperation CreateFromSetValue(IClientEnableAllPlayerOperation_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IClientEnableAllPlayerOperation
		{
			PocoInterface = value
		};
	}

	public new IClientEnableAllPlayerOperation_SetValue ToSetValue()
	{
		return new IClientEnableAllPlayerOperation_SetValue
		{
			Type = Type
		};
	}
}
