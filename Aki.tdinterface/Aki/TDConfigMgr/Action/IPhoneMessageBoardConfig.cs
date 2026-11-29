using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPhoneMessageBoardConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IPhoneMessageBoardConfig? FbInstance;

	protected IPhoneMessageBoardConfig_SetValue? PocoInterface;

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

	private IPhoneMessageBoardConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPhoneMessageBoardConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPhoneMessageBoardConfig_SetValue());
	}

	public static IPhoneMessageBoardConfig Create(Aki.TDConfigMgr.Action.Fb.IPhoneMessageBoardConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPhoneMessageBoardConfig
		{
			FbInstance = instance
		};
	}

	public static IPhoneMessageBoardConfig CreateFromSetValue(IPhoneMessageBoardConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPhoneMessageBoardConfig
		{
			PocoInterface = value
		};
	}

	public IPhoneMessageBoardConfig_SetValue ToSetValue()
	{
		return new IPhoneMessageBoardConfig_SetValue
		{
			PhoneMessageId = PhoneMessageId
		};
	}
}
