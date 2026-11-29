using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPhoneSystemInteractBase
{
	protected Aki.TDConfigMgr.Action.Fb.IPhoneSystemInteractBase? FbInstance;

	protected IPhoneSystemInteractBase_SetValue? PocoInterface;

	public virtual EPhoneSystemInteractType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPhoneSystemInteractType.SendPhoneMessage;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IPhoneSystemInteractBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPhoneSystemInteractBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPhoneSystemInteractBase_SetValue());
	}

	public static IPhoneSystemInteractBase Create(Aki.TDConfigMgr.Action.Fb.IPhoneSystemInteractBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPhoneSystemInteractBase
		{
			FbInstance = instance
		};
	}

	public static IPhoneSystemInteractBase CreateFromSetValue(IPhoneSystemInteractBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPhoneSystemInteractBase
		{
			PocoInterface = value
		};
	}

	public IPhoneSystemInteractBase_SetValue ToSetValue()
	{
		return new IPhoneSystemInteractBase_SetValue
		{
			Type = Type
		};
	}
}
