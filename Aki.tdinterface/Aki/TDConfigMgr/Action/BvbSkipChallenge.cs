using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class BvbSkipChallenge : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.BvbSkipChallenge? FbInstance;

	protected BvbSkipChallenge_SetValue? PocoInterface;

	public virtual int ChallengeId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ChallengeId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.ChallengeId;
		}
		set
		{
			GetOrCreatePoco().ChallengeId = value;
		}
	}

	private BvbSkipChallenge_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("BvbSkipChallenge 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new BvbSkipChallenge_SetValue());
	}

	public static BvbSkipChallenge Create(Aki.TDConfigMgr.Action.Fb.BvbSkipChallenge? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new BvbSkipChallenge
		{
			FbInstance = instance
		};
	}

	public static BvbSkipChallenge CreateFromSetValue(BvbSkipChallenge_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new BvbSkipChallenge
		{
			PocoInterface = value
		};
	}

	public BvbSkipChallenge_SetValue ToSetValue()
	{
		return new BvbSkipChallenge_SetValue
		{
			ChallengeId = ChallengeId
		};
	}
}
