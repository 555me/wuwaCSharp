using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class HonamiStoryReceiveCorruptedChestReward : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.HonamiStoryReceiveCorruptedChestReward? FbInstance;

	protected HonamiStoryReceiveCorruptedChestReward_SetValue? PocoInterface;

	public virtual int Cost
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Cost;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Cost;
		}
		set
		{
			GetOrCreatePoco().Cost = value;
		}
	}

	public virtual int? CostGroup
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CostGroup;
			}
			return PocoInterface?.CostGroup;
		}
		set
		{
			GetOrCreatePoco().CostGroup = value;
		}
	}

	public virtual string? ChangeSelfEntityStateAfterReceived
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ChangeSelfEntityStateAfterReceived;
			}
			return PocoInterface?.ChangeSelfEntityStateAfterReceived;
		}
		set
		{
			GetOrCreatePoco().ChangeSelfEntityStateAfterReceived = value;
		}
	}

	private HonamiStoryReceiveCorruptedChestReward_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("HonamiStoryReceiveCorruptedChestReward 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new HonamiStoryReceiveCorruptedChestReward_SetValue());
	}

	public static HonamiStoryReceiveCorruptedChestReward Create(Aki.TDConfigMgr.Action.Fb.HonamiStoryReceiveCorruptedChestReward? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new HonamiStoryReceiveCorruptedChestReward
		{
			FbInstance = instance
		};
	}

	public static HonamiStoryReceiveCorruptedChestReward CreateFromSetValue(HonamiStoryReceiveCorruptedChestReward_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new HonamiStoryReceiveCorruptedChestReward
		{
			PocoInterface = value
		};
	}

	public HonamiStoryReceiveCorruptedChestReward_SetValue ToSetValue()
	{
		return new HonamiStoryReceiveCorruptedChestReward_SetValue
		{
			Cost = Cost,
			CostGroup = CostGroup,
			ChangeSelfEntityStateAfterReceived = ChangeSelfEntityStateAfterReceived
		};
	}
}
