using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IDynamicAttachTarget : IAttachTarget
{
	protected new Aki.TDConfigMgr.Component.Fb.IDynamicAttachTarget? FbInstance;

	protected new IDynamicAttachTarget_SetValue? PocoInterface;

	public override EAttachType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EAttachType.Actor;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IDynamicAttachTarget_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDynamicAttachTarget 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDynamicAttachTarget_SetValue());
	}

	public static IDynamicAttachTarget Create(Aki.TDConfigMgr.Component.Fb.IDynamicAttachTarget? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDynamicAttachTarget
		{
			FbInstance = instance
		};
	}

	public static IDynamicAttachTarget CreateFromSetValue(IDynamicAttachTarget_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDynamicAttachTarget
		{
			PocoInterface = value
		};
	}

	public new IDynamicAttachTarget_SetValue ToSetValue()
	{
		return new IDynamicAttachTarget_SetValue
		{
			Type = Type
		};
	}
}
