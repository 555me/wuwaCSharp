using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IOpenPhoneMessageBoard : IPhoneSystemInteractBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IOpenPhoneMessageBoard? FbInstance;

	protected new IOpenPhoneMessageBoard_SetValue? PocoInterface;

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

	private IOpenPhoneMessageBoard_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IOpenPhoneMessageBoard 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IOpenPhoneMessageBoard_SetValue());
	}

	public static IOpenPhoneMessageBoard Create(Aki.TDConfigMgr.Action.Fb.IOpenPhoneMessageBoard? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IOpenPhoneMessageBoard
		{
			FbInstance = instance
		};
	}

	public static IOpenPhoneMessageBoard CreateFromSetValue(IOpenPhoneMessageBoard_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IOpenPhoneMessageBoard
		{
			PocoInterface = value
		};
	}

	public new IOpenPhoneMessageBoard_SetValue ToSetValue()
	{
		return new IOpenPhoneMessageBoard_SetValue
		{
			Type = Type,
			PhoneBoardType = PhoneBoardType
		};
	}
}
