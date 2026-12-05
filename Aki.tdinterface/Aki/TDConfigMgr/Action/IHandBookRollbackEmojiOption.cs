using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IHandBookRollbackEmojiOption : IHandBookProgressOption
{
	protected new Aki.TDConfigMgr.Action.Fb.IHandBookRollbackEmojiOption? FbInstance;

	protected new IHandBookRollbackEmojiOption_SetValue? PocoInterface;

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

	private IHandBookRollbackEmojiOption_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IHandBookRollbackEmojiOption 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IHandBookRollbackEmojiOption_SetValue());
	}

	public static IHandBookRollbackEmojiOption Create(Aki.TDConfigMgr.Action.Fb.IHandBookRollbackEmojiOption? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHandBookRollbackEmojiOption
		{
			FbInstance = instance
		};
	}

	public static IHandBookRollbackEmojiOption CreateFromSetValue(IHandBookRollbackEmojiOption_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHandBookRollbackEmojiOption
		{
			PocoInterface = value
		};
	}

	public new IHandBookRollbackEmojiOption_SetValue ToSetValue()
	{
		return new IHandBookRollbackEmojiOption_SetValue
		{
			Type = Type,
			EmojiIds = EmojiIds
		};
	}
}
