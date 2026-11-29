using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILimitPlayerUI : ILimitPlayerOption
{
	protected new Aki.TDConfigMgr.Action.Fb.ILimitPlayerUI? FbInstance;

	protected new ILimitPlayerUI_SetValue? PocoInterface;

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

	private ILimitPlayerUI_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILimitPlayerUI 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILimitPlayerUI_SetValue());
	}

	public static ILimitPlayerUI Create(Aki.TDConfigMgr.Action.Fb.ILimitPlayerUI? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILimitPlayerUI
		{
			FbInstance = instance
		};
	}

	public static ILimitPlayerUI CreateFromSetValue(ILimitPlayerUI_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILimitPlayerUI
		{
			PocoInterface = value
		};
	}

	public new ILimitPlayerUI_SetValue ToSetValue()
	{
		return new ILimitPlayerUI_SetValue
		{
			Type = Type
		};
	}
}
