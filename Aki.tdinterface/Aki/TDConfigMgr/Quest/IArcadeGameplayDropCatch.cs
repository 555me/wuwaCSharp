using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IArcadeGameplayDropCatch : IArcadeGameplayBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.IArcadeGameplayDropCatch? FbInstance;

	protected new IArcadeGameplayDropCatch_SetValue? PocoInterface;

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

	private IArcadeGameplayDropCatch_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IArcadeGameplayDropCatch 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IArcadeGameplayDropCatch_SetValue());
	}

	public static IArcadeGameplayDropCatch Create(Aki.TDConfigMgr.Quest.Fb.IArcadeGameplayDropCatch? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IArcadeGameplayDropCatch
		{
			FbInstance = instance
		};
	}

	public static IArcadeGameplayDropCatch CreateFromSetValue(IArcadeGameplayDropCatch_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IArcadeGameplayDropCatch
		{
			PocoInterface = value
		};
	}

	public new IArcadeGameplayDropCatch_SetValue ToSetValue()
	{
		return new IArcadeGameplayDropCatch_SetValue
		{
			Type = Type,
			LevelId = LevelId
		};
	}
}
