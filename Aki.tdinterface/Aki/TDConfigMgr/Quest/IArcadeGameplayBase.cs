using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IArcadeGameplayBase
{
	protected Aki.TDConfigMgr.Quest.Fb.IArcadeGameplayBase? FbInstance;

	protected IArcadeGameplayBase_SetValue? PocoInterface;

	public virtual EArcadeGameplayType Type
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

	private IArcadeGameplayBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IArcadeGameplayBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IArcadeGameplayBase_SetValue());
	}

	public static IArcadeGameplayBase Create(Aki.TDConfigMgr.Quest.Fb.IArcadeGameplayBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IArcadeGameplayBase
		{
			FbInstance = instance
		};
	}

	public static IArcadeGameplayBase CreateFromSetValue(IArcadeGameplayBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IArcadeGameplayBase
		{
			PocoInterface = value
		};
	}

	public IArcadeGameplayBase_SetValue ToSetValue()
	{
		return new IArcadeGameplayBase_SetValue
		{
			Type = Type
		};
	}
}
