using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IRoleTowerChallengeTitlePhantomExp : IRoleTowerChallengeTitleTypeBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.IRoleTowerChallengeTitlePhantomExp? FbInstance;

	protected new IRoleTowerChallengeTitlePhantomExp_SetValue? PocoInterface;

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

	private IRoleTowerChallengeTitlePhantomExp_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRoleTowerChallengeTitlePhantomExp 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRoleTowerChallengeTitlePhantomExp_SetValue());
	}

	public static IRoleTowerChallengeTitlePhantomExp Create(Aki.TDConfigMgr.Quest.Fb.IRoleTowerChallengeTitlePhantomExp? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRoleTowerChallengeTitlePhantomExp
		{
			FbInstance = instance
		};
	}

	public static IRoleTowerChallengeTitlePhantomExp CreateFromSetValue(IRoleTowerChallengeTitlePhantomExp_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRoleTowerChallengeTitlePhantomExp
		{
			PocoInterface = value
		};
	}

	public new IRoleTowerChallengeTitlePhantomExp_SetValue ToSetValue()
	{
		return new IRoleTowerChallengeTitlePhantomExp_SetValue
		{
			Type = Type
		};
	}
}
