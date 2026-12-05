using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITalkItemPhoneMessageAttachment : ITalkItemPhoneMessageBase
{
	protected new Aki.TDConfigMgr.Action.Fb.ITalkItemPhoneMessageAttachment? FbInstance;

	protected new ITalkItemPhoneMessageAttachment_SetValue? PocoInterface;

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

	public virtual int AttachmentId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AttachmentId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.AttachmentId;
		}
		set
		{
			GetOrCreatePoco().AttachmentId = value;
		}
	}

	private ITalkItemPhoneMessageAttachment_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITalkItemPhoneMessageAttachment 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITalkItemPhoneMessageAttachment_SetValue());
	}

	public static ITalkItemPhoneMessageAttachment Create(Aki.TDConfigMgr.Action.Fb.ITalkItemPhoneMessageAttachment? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITalkItemPhoneMessageAttachment
		{
			FbInstance = instance
		};
	}

	public static ITalkItemPhoneMessageAttachment CreateFromSetValue(ITalkItemPhoneMessageAttachment_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITalkItemPhoneMessageAttachment
		{
			PocoInterface = value
		};
	}

	public new ITalkItemPhoneMessageAttachment_SetValue ToSetValue()
	{
		return new ITalkItemPhoneMessageAttachment_SetValue
		{
			Type = Type,
			AttachmentId = AttachmentId
		};
	}
}
