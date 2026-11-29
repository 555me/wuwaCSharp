using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILimitPlayerMouse : ILimitPlayerOption
{
	protected new Aki.TDConfigMgr.Action.Fb.ILimitPlayerMouse? FbInstance;

	protected new ILimitPlayerMouse_SetValue? PocoInterface;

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

	private ILimitPlayerMouse_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILimitPlayerMouse 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILimitPlayerMouse_SetValue());
	}

	public static ILimitPlayerMouse Create(Aki.TDConfigMgr.Action.Fb.ILimitPlayerMouse? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILimitPlayerMouse
		{
			FbInstance = instance
		};
	}

	public static ILimitPlayerMouse CreateFromSetValue(ILimitPlayerMouse_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILimitPlayerMouse
		{
			PocoInterface = value
		};
	}

	public new ILimitPlayerMouse_SetValue ToSetValue()
	{
		return new ILimitPlayerMouse_SetValue
		{
			Type = Type
		};
	}
}
