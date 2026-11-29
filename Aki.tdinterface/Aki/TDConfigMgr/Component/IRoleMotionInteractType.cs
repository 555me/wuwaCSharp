using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IRoleMotionInteractType
{
	protected Aki.TDConfigMgr.Component.Fb.IRoleMotionInteractType? FbInstance;

	protected IRoleMotionInteractType_SetValue? PocoInterface;

	public virtual ERoleMotionInteractType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ERoleMotionInteractType.PetalGrab;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IRoleMotionInteractType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRoleMotionInteractType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRoleMotionInteractType_SetValue());
	}

	public static IRoleMotionInteractType Create(Aki.TDConfigMgr.Component.Fb.IRoleMotionInteractType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRoleMotionInteractType
		{
			FbInstance = instance
		};
	}

	public static IRoleMotionInteractType CreateFromSetValue(IRoleMotionInteractType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRoleMotionInteractType
		{
			PocoInterface = value
		};
	}

	public IRoleMotionInteractType_SetValue ToSetValue()
	{
		return new IRoleMotionInteractType_SetValue
		{
			Type = Type
		};
	}
}
