using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class PhoneSystemInteract : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.PhoneSystemInteract? FbInstance;

	protected PhoneSystemInteract_SetValue? PocoInterface;

	public virtual IPhoneSystemInteractBase InteractType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.InteractType;
			}
			return PocoInterface?.InteractType;
		}
		set
		{
			GetOrCreatePoco().InteractType = value;
		}
	}

	private PhoneSystemInteract_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("PhoneSystemInteract 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new PhoneSystemInteract_SetValue());
	}

	public static PhoneSystemInteract Create(Aki.TDConfigMgr.Action.Fb.PhoneSystemInteract? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new PhoneSystemInteract
		{
			FbInstance = instance
		};
	}

	public static PhoneSystemInteract CreateFromSetValue(PhoneSystemInteract_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new PhoneSystemInteract
		{
			PocoInterface = value
		};
	}

	public PhoneSystemInteract_SetValue ToSetValue()
	{
		return new PhoneSystemInteract_SetValue
		{
			InteractType = InteractType
		};
	}
}
