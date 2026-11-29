using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IAttachTarget
{
	protected Aki.TDConfigMgr.Component.Fb.IAttachTarget? FbInstance;

	protected IAttachTarget_SetValue? PocoInterface;

	public virtual EAttachType Type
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

	private IAttachTarget_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAttachTarget 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAttachTarget_SetValue());
	}

	public static IAttachTarget Create(Aki.TDConfigMgr.Component.Fb.IAttachTarget? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAttachTarget
		{
			FbInstance = instance
		};
	}

	public static IAttachTarget CreateFromSetValue(IAttachTarget_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAttachTarget
		{
			PocoInterface = value
		};
	}

	public IAttachTarget_SetValue ToSetValue()
	{
		return new IAttachTarget_SetValue
		{
			Type = Type
		};
	}
}
