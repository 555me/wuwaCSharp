using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IRewardComponentT
{
	public bool Disabled { get; set; }

	public int RewardId { get; set; }

	public ERewardType RewardType { get; set; }

	public EDropEvent DropOnEvent { get; set; }

	public IRewardRefreshConfigT RefreshConfig { get; set; }

	public List<int> RewardIdList { get; set; }

	public byte NullMask { get; set; }

	public IRewardComponentT()
	{
		Disabled = false;
		RewardId = 0;
		RewardType = ERewardType.Nearby;
		DropOnEvent = EDropEvent.All;
		RefreshConfig = null;
		RewardIdList = null;
		NullMask = 0;
	}
}
