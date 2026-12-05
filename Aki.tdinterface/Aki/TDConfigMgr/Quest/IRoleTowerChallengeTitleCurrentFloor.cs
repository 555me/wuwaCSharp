using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IRoleTowerChallengeTitleCurrentFloor : IRoleTowerChallengeTitleTypeBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.IRoleTowerChallengeTitleCurrentFloor? FbInstance;

	protected new IRoleTowerChallengeTitleCurrentFloor_SetValue? PocoInterface;

	public override ERoleTowerChallengeTitleType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ERoleTowerChallengeTitleType.KillProgress;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IRoleTowerChallengeTitleCurrentFloor_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRoleTowerChallengeTitleCurrentFloor 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRoleTowerChallengeTitleCurrentFloor_SetValue());
	}

	public static IRoleTowerChallengeTitleCurrentFloor Create(Aki.TDConfigMgr.Quest.Fb.IRoleTowerChallengeTitleCurrentFloor? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRoleTowerChallengeTitleCurrentFloor
		{
			FbInstance = instance
		};
	}

	public static IRoleTowerChallengeTitleCurrentFloor CreateFromSetValue(IRoleTowerChallengeTitleCurrentFloor_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRoleTowerChallengeTitleCurrentFloor
		{
			PocoInterface = value
		};
	}

	public new IRoleTowerChallengeTitleCurrentFloor_SetValue ToSetValue()
	{
		return new IRoleTowerChallengeTitleCurrentFloor_SetValue
		{
			Type = Type
		};
	}
}
