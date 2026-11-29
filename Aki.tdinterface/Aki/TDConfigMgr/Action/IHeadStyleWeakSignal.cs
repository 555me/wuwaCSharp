using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IHeadStyleWeakSignal : IHeadStyle
{
	protected new Aki.TDConfigMgr.Action.Fb.IHeadStyleWeakSignal? FbInstance;

	protected new IHeadStyleWeakSignal_SetValue? PocoInterface;

	public override EHeadStyle Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EHeadStyle.Normal;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IHeadStyleWeakSignal_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IHeadStyleWeakSignal 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IHeadStyleWeakSignal_SetValue());
	}

	public static IHeadStyleWeakSignal Create(Aki.TDConfigMgr.Action.Fb.IHeadStyleWeakSignal? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHeadStyleWeakSignal
		{
			FbInstance = instance
		};
	}

	public static IHeadStyleWeakSignal CreateFromSetValue(IHeadStyleWeakSignal_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHeadStyleWeakSignal
		{
			PocoInterface = value
		};
	}

	public new IHeadStyleWeakSignal_SetValue ToSetValue()
	{
		return new IHeadStyleWeakSignal_SetValue
		{
			Type = Type
		};
	}
}
