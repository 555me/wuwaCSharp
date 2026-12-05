using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITalkItemPhoneMessageVoice : ITalkItemPhoneMessageBase
{
	protected new Aki.TDConfigMgr.Action.Fb.ITalkItemPhoneMessageVoice? FbInstance;

	protected new ITalkItemPhoneMessageVoice_SetValue? PocoInterface;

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

	public virtual EPhoneMessageVoicePushCondition? PushCondition
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PushCondition;
			}
			return PocoInterface?.PushCondition;
		}
		set
		{
			GetOrCreatePoco().PushCondition = value;
		}
	}

	public virtual bool? AutoPlay
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AutoPlay;
			}
			return PocoInterface?.AutoPlay;
		}
		set
		{
			GetOrCreatePoco().AutoPlay = value;
		}
	}

	private ITalkItemPhoneMessageVoice_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITalkItemPhoneMessageVoice 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITalkItemPhoneMessageVoice_SetValue());
	}

	public static ITalkItemPhoneMessageVoice Create(Aki.TDConfigMgr.Action.Fb.ITalkItemPhoneMessageVoice? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITalkItemPhoneMessageVoice
		{
			FbInstance = instance
		};
	}

	public static ITalkItemPhoneMessageVoice CreateFromSetValue(ITalkItemPhoneMessageVoice_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITalkItemPhoneMessageVoice
		{
			PocoInterface = value
		};
	}

	public new ITalkItemPhoneMessageVoice_SetValue ToSetValue()
	{
		return new ITalkItemPhoneMessageVoice_SetValue
		{
			Type = Type,
			PushCondition = PushCondition,
			AutoPlay = AutoPlay
		};
	}
}
