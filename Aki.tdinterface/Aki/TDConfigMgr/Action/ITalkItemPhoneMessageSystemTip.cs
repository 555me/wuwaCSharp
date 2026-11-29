using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITalkItemPhoneMessageSystemTip : ITalkItemPhoneMessageBase
{
	protected new Aki.TDConfigMgr.Action.Fb.ITalkItemPhoneMessageSystemTip? FbInstance;

	protected new ITalkItemPhoneMessageSystemTip_SetValue? PocoInterface;

	public override EPhoneMessageType Type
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

	private ITalkItemPhoneMessageSystemTip_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITalkItemPhoneMessageSystemTip 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITalkItemPhoneMessageSystemTip_SetValue());
	}

	public static ITalkItemPhoneMessageSystemTip Create(Aki.TDConfigMgr.Action.Fb.ITalkItemPhoneMessageSystemTip? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITalkItemPhoneMessageSystemTip
		{
			FbInstance = instance
		};
	}

	public static ITalkItemPhoneMessageSystemTip CreateFromSetValue(ITalkItemPhoneMessageSystemTip_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITalkItemPhoneMessageSystemTip
		{
			PocoInterface = value
		};
	}

	public new ITalkItemPhoneMessageSystemTip_SetValue ToSetValue()
	{
		return new ITalkItemPhoneMessageSystemTip_SetValue
		{
			Type = Type
		};
	}
}
