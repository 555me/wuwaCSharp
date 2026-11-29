using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IDynamicEntityRewardComponentT
{
	public bool Disabled { get; set; }

	public IDynamicTrafficRewardT RewardType { get; set; }

	public List<EClaimDynamicEntityRewardType> ClaimTypes { get; set; }

	public List<IActionInfoT> RewardActions { get; set; }

	public byte NullMask { get; set; }

	public IDynamicEntityRewardComponentT()
	{
		Disabled = false;
		RewardType = null;
		ClaimTypes = null;
		RewardActions = null;
		NullMask = 0;
	}
}
