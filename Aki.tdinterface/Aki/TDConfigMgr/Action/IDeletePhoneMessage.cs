using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IDeletePhoneMessage : IPhoneSystemInteractBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IDeletePhoneMessage? FbInstance;

	protected new IDeletePhoneMessage_SetValue? PocoInterface;

	public override EPhoneSystemInteractType Type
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

	public virtual int? PhoneMessageId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PhoneMessageId;
			}
			return PocoInterface?.PhoneMessageId;
		}
		set
		{
			GetOrCreatePoco().PhoneMessageId = value;
		}
	}

	private IDeletePhoneMessage_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDeletePhoneMessage 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDeletePhoneMessage_SetValue());
	}

	public static IDeletePhoneMessage Create(Aki.TDConfigMgr.Action.Fb.IDeletePhoneMessage? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDeletePhoneMessage
		{
			FbInstance = instance
		};
	}

	public static IDeletePhoneMessage CreateFromSetValue(IDeletePhoneMessage_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDeletePhoneMessage
		{
			PocoInterface = value
		};
	}

	public new IDeletePhoneMessage_SetValue ToSetValue()
	{
		return new IDeletePhoneMessage_SetValue
		{
			Type = Type,
			PhoneMessageId = PhoneMessageId
		};
	}
}
