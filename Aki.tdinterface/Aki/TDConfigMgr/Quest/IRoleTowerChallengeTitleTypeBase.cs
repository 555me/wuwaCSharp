using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IRoleTowerChallengeTitleTypeBase
{
	protected Aki.TDConfigMgr.Quest.Fb.IRoleTowerChallengeTitleTypeBase? FbInstance;

	protected IRoleTowerChallengeTitleTypeBase_SetValue? PocoInterface;

	public virtual ERoleTowerChallengeTitleType Type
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

	private IRoleTowerChallengeTitleTypeBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRoleTowerChallengeTitleTypeBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRoleTowerChallengeTitleTypeBase_SetValue());
	}

	public static IRoleTowerChallengeTitleTypeBase Create(Aki.TDConfigMgr.Quest.Fb.IRoleTowerChallengeTitleTypeBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRoleTowerChallengeTitleTypeBase
		{
			FbInstance = instance
		};
	}

	public static IRoleTowerChallengeTitleTypeBase CreateFromSetValue(IRoleTowerChallengeTitleTypeBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRoleTowerChallengeTitleTypeBase
		{
			PocoInterface = value
		};
	}

	public IRoleTowerChallengeTitleTypeBase_SetValue ToSetValue()
	{
		return new IRoleTowerChallengeTitleTypeBase_SetValue
		{
			Type = Type
		};
	}
}
