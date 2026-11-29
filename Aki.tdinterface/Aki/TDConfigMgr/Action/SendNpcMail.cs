using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SendNpcMail : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SendNpcMail? FbInstance;

	protected SendNpcMail_SetValue? PocoInterface;

	public virtual int MailId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MailId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.MailId;
		}
		set
		{
			GetOrCreatePoco().MailId = value;
		}
	}

	private SendNpcMail_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SendNpcMail 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SendNpcMail_SetValue());
	}

	public static SendNpcMail Create(Aki.TDConfigMgr.Action.Fb.SendNpcMail? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SendNpcMail
		{
			FbInstance = instance
		};
	}

	public static SendNpcMail CreateFromSetValue(SendNpcMail_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SendNpcMail
		{
			PocoInterface = value
		};
	}

	public SendNpcMail_SetValue ToSetValue()
	{
		return new SendNpcMail_SetValue
		{
			MailId = MailId
		};
	}
}
