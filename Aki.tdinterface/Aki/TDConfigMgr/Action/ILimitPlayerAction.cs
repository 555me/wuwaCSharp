using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILimitPlayerAction : ILimitPlayerOption
{
	protected new Aki.TDConfigMgr.Action.Fb.ILimitPlayerAction? FbInstance;

	protected new ILimitPlayerAction_SetValue? PocoInterface;

	public override ELimitPlayOperation Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ELimitPlayOperation.AllowCamera;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ILimitPlayerAction_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILimitPlayerAction 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILimitPlayerAction_SetValue());
	}

	public static ILimitPlayerAction Create(Aki.TDConfigMgr.Action.Fb.ILimitPlayerAction? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILimitPlayerAction
		{
			FbInstance = instance
		};
	}

	public static ILimitPlayerAction CreateFromSetValue(ILimitPlayerAction_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILimitPlayerAction
		{
			PocoInterface = value
		};
	}

	public new ILimitPlayerAction_SetValue ToSetValue()
	{
		return new ILimitPlayerAction_SetValue
		{
			Type = Type
		};
	}
}
