using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPlayerAttachTarget : IAttachTarget
{
	protected new Aki.TDConfigMgr.Component.Fb.IPlayerAttachTarget? FbInstance;

	protected new IPlayerAttachTarget_SetValue? PocoInterface;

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

	private IPlayerAttachTarget_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPlayerAttachTarget 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPlayerAttachTarget_SetValue());
	}

	public static IPlayerAttachTarget Create(Aki.TDConfigMgr.Component.Fb.IPlayerAttachTarget? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPlayerAttachTarget
		{
			FbInstance = instance
		};
	}

	public static IPlayerAttachTarget CreateFromSetValue(IPlayerAttachTarget_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPlayerAttachTarget
		{
			PocoInterface = value
		};
	}

	public new IPlayerAttachTarget_SetValue ToSetValue()
	{
		return new IPlayerAttachTarget_SetValue
		{
			Type = Type
		};
	}
}
