using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IHandBookGrantEmojiOption : IHandBookProgressOption
{
	protected new Aki.TDConfigMgr.Action.Fb.IHandBookGrantEmojiOption? FbInstance;

	protected new IHandBookGrantEmojiOption_SetValue? PocoInterface;

	public override EHandBookProgressType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EHandBookProgressType.GrantEmoji;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<int> EmojiIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EmojiIds;
			}
			return PocoInterface?.EmojiIds;
		}
		set
		{
			GetOrCreatePoco().EmojiIds = value;
		}
	}

	private IHandBookGrantEmojiOption_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IHandBookGrantEmojiOption 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IHandBookGrantEmojiOption_SetValue());
	}

	public static IHandBookGrantEmojiOption Create(Aki.TDConfigMgr.Action.Fb.IHandBookGrantEmojiOption? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHandBookGrantEmojiOption
		{
			FbInstance = instance
		};
	}

	public static IHandBookGrantEmojiOption CreateFromSetValue(IHandBookGrantEmojiOption_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHandBookGrantEmojiOption
		{
			PocoInterface = value
		};
	}

	public new IHandBookGrantEmojiOption_SetValue ToSetValue()
	{
		return new IHandBookGrantEmojiOption_SetValue
		{
			Type = Type,
			EmojiIds = EmojiIds
		};
	}
}
