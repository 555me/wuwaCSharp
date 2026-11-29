using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IFlowOpenPhoneMessage : IPhoneSystemInteractBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IFlowOpenPhoneMessage? FbInstance;

	protected new IFlowOpenPhoneMessage_SetValue? PocoInterface;

	private IMessageBoard _PhoneBoardTypeCache;

	private bool _PhoneBoardTypeInited;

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

	public virtual IMessageBoard PhoneBoardType
	{
		get
		{
			if (_PhoneBoardTypeInited)
			{
				return _PhoneBoardTypeCache;
			}
			_PhoneBoardTypeInited = true;
			if (FbInstance != null)
			{
				_PhoneBoardTypeCache = IMessageBoard.Create(FbInstance.PhoneBoardType);
			}
			else
			{
				_PhoneBoardTypeCache = PocoInterface?.PhoneBoardType;
			}
			return _PhoneBoardTypeCache;
		}
		set
		{
			GetOrCreatePoco().PhoneBoardType = value;
			_PhoneBoardTypeInited = false;
		}
	}

	private IFlowOpenPhoneMessage_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFlowOpenPhoneMessage 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFlowOpenPhoneMessage_SetValue());
	}

	public static IFlowOpenPhoneMessage Create(Aki.TDConfigMgr.Action.Fb.IFlowOpenPhoneMessage? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFlowOpenPhoneMessage
		{
			FbInstance = instance
		};
	}

	public static IFlowOpenPhoneMessage CreateFromSetValue(IFlowOpenPhoneMessage_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFlowOpenPhoneMessage
		{
			PocoInterface = value
		};
	}

	public new IFlowOpenPhoneMessage_SetValue ToSetValue()
	{
		return new IFlowOpenPhoneMessage_SetValue
		{
			Type = Type,
			PhoneBoardType = PhoneBoardType
		};
	}
}
