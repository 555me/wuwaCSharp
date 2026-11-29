using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITalkOptionPhoneMessageEmoji : ITalkOptionParamType
{
	protected new Aki.TDConfigMgr.Action.Fb.ITalkOptionPhoneMessageEmoji? FbInstance;

	protected new ITalkOptionPhoneMessageEmoji_SetValue? PocoInterface;

	public override ETalkOptionParamType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETalkOptionParamType.QteSucceed;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int? EmojiId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EmojiId;
			}
			return PocoInterface?.EmojiId;
		}
		set
		{
			GetOrCreatePoco().EmojiId = value;
		}
	}

	private ITalkOptionPhoneMessageEmoji_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITalkOptionPhoneMessageEmoji 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITalkOptionPhoneMessageEmoji_SetValue());
	}

	public static ITalkOptionPhoneMessageEmoji Create(Aki.TDConfigMgr.Action.Fb.ITalkOptionPhoneMessageEmoji? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITalkOptionPhoneMessageEmoji
		{
			FbInstance = instance
		};
	}

	public static ITalkOptionPhoneMessageEmoji CreateFromSetValue(ITalkOptionPhoneMessageEmoji_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITalkOptionPhoneMessageEmoji
		{
			PocoInterface = value
		};
	}

	public new ITalkOptionPhoneMessageEmoji_SetValue ToSetValue()
	{
		return new ITalkOptionPhoneMessageEmoji_SetValue
		{
			Type = Type,
			EmojiId = EmojiId
		};
	}
}
