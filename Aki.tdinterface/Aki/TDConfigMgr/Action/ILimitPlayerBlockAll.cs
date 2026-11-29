using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILimitPlayerBlockAll : ILimitPlayerOption
{
	protected new Aki.TDConfigMgr.Action.Fb.ILimitPlayerBlockAll? FbInstance;

	protected new ILimitPlayerBlockAll_SetValue? PocoInterface;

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

	private ILimitPlayerBlockAll_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILimitPlayerBlockAll 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILimitPlayerBlockAll_SetValue());
	}

	public static ILimitPlayerBlockAll Create(Aki.TDConfigMgr.Action.Fb.ILimitPlayerBlockAll? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILimitPlayerBlockAll
		{
			FbInstance = instance
		};
	}

	public static ILimitPlayerBlockAll CreateFromSetValue(ILimitPlayerBlockAll_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILimitPlayerBlockAll
		{
			PocoInterface = value
		};
	}

	public new ILimitPlayerBlockAll_SetValue ToSetValue()
	{
		return new ILimitPlayerBlockAll_SetValue
		{
			Type = Type
		};
	}
}
