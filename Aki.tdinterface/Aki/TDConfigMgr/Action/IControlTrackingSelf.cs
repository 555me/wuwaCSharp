using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IControlTrackingSelf : IControlTrackingType
{
	protected new Aki.TDConfigMgr.Action.Fb.IControlTrackingSelf? FbInstance;

	protected new IControlTrackingSelf_SetValue? PocoInterface;

	public override EControlTrackingType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EControlTrackingType.Self;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IControlTrackingSelf_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IControlTrackingSelf 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IControlTrackingSelf_SetValue());
	}

	public static IControlTrackingSelf Create(Aki.TDConfigMgr.Action.Fb.IControlTrackingSelf? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IControlTrackingSelf
		{
			FbInstance = instance
		};
	}

	public static IControlTrackingSelf CreateFromSetValue(IControlTrackingSelf_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IControlTrackingSelf
		{
			PocoInterface = value
		};
	}

	public new IControlTrackingSelf_SetValue ToSetValue()
	{
		return new IControlTrackingSelf_SetValue
		{
			Type = Type
		};
	}
}
