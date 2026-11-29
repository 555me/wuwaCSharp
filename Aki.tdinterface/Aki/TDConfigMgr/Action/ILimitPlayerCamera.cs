using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILimitPlayerCamera : ILimitPlayerOption
{
	protected new Aki.TDConfigMgr.Action.Fb.ILimitPlayerCamera? FbInstance;

	protected new ILimitPlayerCamera_SetValue? PocoInterface;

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

	private ILimitPlayerCamera_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILimitPlayerCamera 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILimitPlayerCamera_SetValue());
	}

	public static ILimitPlayerCamera Create(Aki.TDConfigMgr.Action.Fb.ILimitPlayerCamera? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILimitPlayerCamera
		{
			FbInstance = instance
		};
	}

	public static ILimitPlayerCamera CreateFromSetValue(ILimitPlayerCamera_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILimitPlayerCamera
		{
			PocoInterface = value
		};
	}

	public new ILimitPlayerCamera_SetValue ToSetValue()
	{
		return new ILimitPlayerCamera_SetValue
		{
			Type = Type
		};
	}
}
