using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class HonamiStoryReceiveCorruptedChestReward : ActionParams
{
	private IHonamiStoryReceiveCorruptedChestReward Instance;

	public virtual int Cost => Instance.Cost;

	public virtual int? CostGroup
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.CostGroup;
		}
	}

	public virtual string? ChangeSelfEntityStateAfterReceived => Instance.ChangeSelfEntityStateAfterReceived;

	public static HonamiStoryReceiveCorruptedChestReward Create(IHonamiStoryReceiveCorruptedChestReward? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new HonamiStoryReceiveCorruptedChestReward
		{
			Instance = instance.Value
		};
	}
}
