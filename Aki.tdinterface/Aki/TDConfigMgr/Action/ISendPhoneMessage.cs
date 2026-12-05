using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISendPhoneMessage : IPhoneSystemInteractBase
{
	protected new Aki.TDConfigMgr.Action.Fb.ISendPhoneMessage? FbInstance;

	protected new ISendPhoneMessage_SetValue? PocoInterface;

	private IPhoneRecordActionConfig _PhoneRecordActionConfigCache;

	private bool _PhoneRecordActionConfigInited;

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

	public virtual IPhoneRecordActionConfig PhoneRecordActionConfig
	{
		get
		{
			if (_PhoneRecordActionConfigInited)
			{
				return _PhoneRecordActionConfigCache;
			}
			_PhoneRecordActionConfigInited = true;
			if (FbInstance != null)
			{
				_PhoneRecordActionConfigCache = IPhoneRecordActionConfig.Create(FbInstance.PhoneRecordActionConfig);
			}
			else
			{
				_PhoneRecordActionConfigCache = PocoInterface?.PhoneRecordActionConfig;
			}
			return _PhoneRecordActionConfigCache;
		}
		set
		{
			GetOrCreatePoco().PhoneRecordActionConfig = value;
			_PhoneRecordActionConfigInited = false;
		}
	}

	private ISendPhoneMessage_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISendPhoneMessage 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISendPhoneMessage_SetValue());
	}

	public static ISendPhoneMessage Create(Aki.TDConfigMgr.Action.Fb.ISendPhoneMessage? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISendPhoneMessage
		{
			FbInstance = instance
		};
	}

	public static ISendPhoneMessage CreateFromSetValue(ISendPhoneMessage_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISendPhoneMessage
		{
			PocoInterface = value
		};
	}

	public new ISendPhoneMessage_SetValue ToSetValue()
	{
		return new ISendPhoneMessage_SetValue
		{
			Type = Type,
			PhoneRecordActionConfig = PhoneRecordActionConfig
		};
	}
}
