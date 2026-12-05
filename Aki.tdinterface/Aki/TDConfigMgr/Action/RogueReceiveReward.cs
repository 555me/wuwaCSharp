using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class RogueReceiveReward : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.RogueReceiveReward? FbInstance;

	protected RogueReceiveReward_SetValue? PocoInterface;

	public virtual ERogueRewardReceiveType? RogueRewardReceiveType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RogueRewardReceiveType;
			}
			return PocoInterface?.RogueRewardReceiveType;
		}
		set
		{
			GetOrCreatePoco().RogueRewardReceiveType = value;
		}
	}

	private RogueReceiveReward_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("RogueReceiveReward 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new RogueReceiveReward_SetValue());
	}

	public static RogueReceiveReward Create(Aki.TDConfigMgr.Action.Fb.RogueReceiveReward? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new RogueReceiveReward
		{
			FbInstance = instance
		};
	}

	public static RogueReceiveReward CreateFromSetValue(RogueReceiveReward_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new RogueReceiveReward
		{
			PocoInterface = value
		};
	}

	public RogueReceiveReward_SetValue ToSetValue()
	{
		return new RogueReceiveReward_SetValue
		{
			RogueRewardReceiveType = RogueRewardReceiveType
		};
	}
}
