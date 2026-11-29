using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITalkItemStylePhoneSendError : ITalkItemStyle
{
	protected new Aki.TDConfigMgr.Action.Fb.ITalkItemStylePhoneSendError? FbInstance;

	protected new ITalkItemStylePhoneSendError_SetValue? PocoInterface;

	public override ETalkItemStyle Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETalkItemStyle.InnerVoice;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ITalkItemStylePhoneSendError_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITalkItemStylePhoneSendError 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITalkItemStylePhoneSendError_SetValue());
	}

	public static ITalkItemStylePhoneSendError Create(Aki.TDConfigMgr.Action.Fb.ITalkItemStylePhoneSendError? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITalkItemStylePhoneSendError
		{
			FbInstance = instance
		};
	}

	public static ITalkItemStylePhoneSendError CreateFromSetValue(ITalkItemStylePhoneSendError_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITalkItemStylePhoneSendError
		{
			PocoInterface = value
		};
	}

	public new ITalkItemStylePhoneSendError_SetValue ToSetValue()
	{
		return new ITalkItemStylePhoneSendError_SetValue
		{
			Type = Type
		};
	}
}
