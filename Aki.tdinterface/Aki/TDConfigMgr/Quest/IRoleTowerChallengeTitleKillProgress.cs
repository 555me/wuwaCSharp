using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IRoleTowerChallengeTitleKillProgress : IRoleTowerChallengeTitleTypeBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.IRoleTowerChallengeTitleKillProgress? FbInstance;

	protected new IRoleTowerChallengeTitleKillProgress_SetValue? PocoInterface;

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

	private IRoleTowerChallengeTitleKillProgress_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRoleTowerChallengeTitleKillProgress 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRoleTowerChallengeTitleKillProgress_SetValue());
	}

	public static IRoleTowerChallengeTitleKillProgress Create(Aki.TDConfigMgr.Quest.Fb.IRoleTowerChallengeTitleKillProgress? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRoleTowerChallengeTitleKillProgress
		{
			FbInstance = instance
		};
	}

	public static IRoleTowerChallengeTitleKillProgress CreateFromSetValue(IRoleTowerChallengeTitleKillProgress_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRoleTowerChallengeTitleKillProgress
		{
			PocoInterface = value
		};
	}

	public new IRoleTowerChallengeTitleKillProgress_SetValue ToSetValue()
	{
		return new IRoleTowerChallengeTitleKillProgress_SetValue
		{
			Type = Type
		};
	}
}
