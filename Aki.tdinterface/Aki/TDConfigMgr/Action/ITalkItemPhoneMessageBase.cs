using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITalkItemPhoneMessageBase
{
	protected Aki.TDConfigMgr.Action.Fb.ITalkItemPhoneMessageBase? FbInstance;

	protected ITalkItemPhoneMessageBase_SetValue? PocoInterface;

	public virtual EPhoneMessageType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPhoneMessageType.Voice;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ITalkItemPhoneMessageBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITalkItemPhoneMessageBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITalkItemPhoneMessageBase_SetValue());
	}

	public static ITalkItemPhoneMessageBase Create(Aki.TDConfigMgr.Action.Fb.ITalkItemPhoneMessageBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITalkItemPhoneMessageBase
		{
			FbInstance = instance
		};
	}

	public static ITalkItemPhoneMessageBase CreateFromSetValue(ITalkItemPhoneMessageBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITalkItemPhoneMessageBase
		{
			PocoInterface = value
		};
	}

	public ITalkItemPhoneMessageBase_SetValue ToSetValue()
	{
		return new ITalkItemPhoneMessageBase_SetValue
		{
			Type = Type
		};
	}
}
