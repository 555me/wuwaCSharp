using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IDollGrabInfiniteScoreReward
{
	protected Aki.TDConfigMgr.Component.Fb.IDollGrabInfiniteScoreReward? FbInstance;

	protected IDollGrabInfiniteScoreReward_SetValue? PocoInterface;

	public virtual int TargetScore
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TargetScore;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.TargetScore;
		}
		set
		{
			GetOrCreatePoco().TargetScore = value;
		}
	}

	public virtual int RewardId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RewardId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.RewardId;
		}
		set
		{
			GetOrCreatePoco().RewardId = value;
		}
	}

	private IDollGrabInfiniteScoreReward_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDollGrabInfiniteScoreReward 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDollGrabInfiniteScoreReward_SetValue());
	}

	public static IDollGrabInfiniteScoreReward Create(Aki.TDConfigMgr.Component.Fb.IDollGrabInfiniteScoreReward? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDollGrabInfiniteScoreReward
		{
			FbInstance = instance
		};
	}

	public static IDollGrabInfiniteScoreReward CreateFromSetValue(IDollGrabInfiniteScoreReward_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDollGrabInfiniteScoreReward
		{
			PocoInterface = value
		};
	}

	public IDollGrabInfiniteScoreReward_SetValue ToSetValue()
	{
		return new IDollGrabInfiniteScoreReward_SetValue
		{
			TargetScore = TargetScore,
			RewardId = RewardId
		};
	}
}
