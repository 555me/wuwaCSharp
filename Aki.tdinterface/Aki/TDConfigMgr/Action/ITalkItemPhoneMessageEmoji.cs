using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITalkItemPhoneMessageEmoji : ITalkItemPhoneMessageBase
{
	protected new Aki.TDConfigMgr.Action.Fb.ITalkItemPhoneMessageEmoji? FbInstance;

	protected new ITalkItemPhoneMessageEmoji_SetValue? PocoInterface;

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

	public virtual int EmojiId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EmojiId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.EmojiId;
		}
		set
		{
			GetOrCreatePoco().EmojiId = value;
		}
	}

	private ITalkItemPhoneMessageEmoji_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITalkItemPhoneMessageEmoji 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITalkItemPhoneMessageEmoji_SetValue());
	}

	public static ITalkItemPhoneMessageEmoji Create(Aki.TDConfigMgr.Action.Fb.ITalkItemPhoneMessageEmoji? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITalkItemPhoneMessageEmoji
		{
			FbInstance = instance
		};
	}

	public static ITalkItemPhoneMessageEmoji CreateFromSetValue(ITalkItemPhoneMessageEmoji_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITalkItemPhoneMessageEmoji
		{
			PocoInterface = value
		};
	}

	public new ITalkItemPhoneMessageEmoji_SetValue ToSetValue()
	{
		return new ITalkItemPhoneMessageEmoji_SetValue
		{
			Type = Type,
			EmojiId = EmojiId
		};
	}
}
