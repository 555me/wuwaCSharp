using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IRenderFlag
{
	protected Aki.TDConfigMgr.Component.Fb.IRenderFlag? FbInstance;

	protected IRenderFlag_SetValue? PocoInterface;

	public virtual ERenderFlagType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ERenderFlagType.Fog;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual bool Enable
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Enable;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.Enable;
		}
		set
		{
			GetOrCreatePoco().Enable = value;
		}
	}

	private IRenderFlag_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRenderFlag 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRenderFlag_SetValue());
	}

	public static IRenderFlag Create(Aki.TDConfigMgr.Component.Fb.IRenderFlag? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRenderFlag
		{
			FbInstance = instance
		};
	}

	public static IRenderFlag CreateFromSetValue(IRenderFlag_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRenderFlag
		{
			PocoInterface = value
		};
	}

	public IRenderFlag_SetValue ToSetValue()
	{
		return new IRenderFlag_SetValue
		{
			Type = Type,
			Enable = Enable
		};
	}
}
