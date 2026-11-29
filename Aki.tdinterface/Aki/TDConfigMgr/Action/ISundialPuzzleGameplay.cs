using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISundialPuzzleGameplay : IUiGame
{
	protected new Aki.TDConfigMgr.Action.Fb.ISundialPuzzleGameplay? FbInstance;

	protected new ISundialPuzzleGameplay_SetValue? PocoInterface;

	public override ESimpleGameplayType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESimpleGameplayType.Cipher;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ISundialPuzzleGameplay_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISundialPuzzleGameplay 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISundialPuzzleGameplay_SetValue());
	}

	public static ISundialPuzzleGameplay Create(Aki.TDConfigMgr.Action.Fb.ISundialPuzzleGameplay? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISundialPuzzleGameplay
		{
			FbInstance = instance
		};
	}

	public static ISundialPuzzleGameplay CreateFromSetValue(ISundialPuzzleGameplay_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISundialPuzzleGameplay
		{
			PocoInterface = value
		};
	}

	public new ISundialPuzzleGameplay_SetValue ToSetValue()
	{
		return new ISundialPuzzleGameplay_SetValue
		{
			Type = Type
		};
	}
}
