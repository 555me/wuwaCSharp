using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IArcadeGameplayTetrisBoardGame : IArcadeGameplayBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.IArcadeGameplayTetrisBoardGame? FbInstance;

	protected new IArcadeGameplayTetrisBoardGame_SetValue? PocoInterface;

	public override EArcadeGameplayType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EArcadeGameplayType.DropCatch;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int LevelId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LevelId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.LevelId;
		}
		set
		{
			GetOrCreatePoco().LevelId = value;
		}
	}

	private IArcadeGameplayTetrisBoardGame_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IArcadeGameplayTetrisBoardGame 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IArcadeGameplayTetrisBoardGame_SetValue());
	}

	public static IArcadeGameplayTetrisBoardGame Create(Aki.TDConfigMgr.Quest.Fb.IArcadeGameplayTetrisBoardGame? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IArcadeGameplayTetrisBoardGame
		{
			FbInstance = instance
		};
	}

	public static IArcadeGameplayTetrisBoardGame CreateFromSetValue(IArcadeGameplayTetrisBoardGame_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IArcadeGameplayTetrisBoardGame
		{
			PocoInterface = value
		};
	}

	public new IArcadeGameplayTetrisBoardGame_SetValue ToSetValue()
	{
		return new IArcadeGameplayTetrisBoardGame_SetValue
		{
			Type = Type,
			LevelId = LevelId
		};
	}
}
