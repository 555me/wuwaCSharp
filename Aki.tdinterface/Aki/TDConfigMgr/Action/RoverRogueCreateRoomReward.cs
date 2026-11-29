using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class RoverRogueCreateRoomReward : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.RoverRogueCreateRoomReward? FbInstance;

	protected RoverRogueCreateRoomReward_SetValue? PocoInterface;

	public virtual int RewardType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RewardType;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.RewardType;
		}
		set
		{
			GetOrCreatePoco().RewardType = value;
		}
	}

	private RoverRogueCreateRoomReward_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("RoverRogueCreateRoomReward 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new RoverRogueCreateRoomReward_SetValue());
	}

	public static RoverRogueCreateRoomReward Create(Aki.TDConfigMgr.Action.Fb.RoverRogueCreateRoomReward? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new RoverRogueCreateRoomReward
		{
			FbInstance = instance
		};
	}

	public static RoverRogueCreateRoomReward CreateFromSetValue(RoverRogueCreateRoomReward_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new RoverRogueCreateRoomReward
		{
			PocoInterface = value
		};
	}

	public RoverRogueCreateRoomReward_SetValue ToSetValue()
	{
		return new RoverRogueCreateRoomReward_SetValue
		{
			RewardType = RewardType
		};
	}
}
