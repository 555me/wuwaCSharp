using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IInteractRewardParamT
{
	public ELevelPlayRewardType Type { get; set; }

	public int RewardId { get; set; }

	public int FirstRewardId { get; set; }

	public int RewardEntityId { get; set; }

	public ILevelPlayInteractResetOptionT Reset { get; set; }

	public List<IActionInfoT> RewardCompleteActions { get; set; }

	public List<IActionInfoT> FirstCompleteActions { get; set; }

	public byte NullMask { get; set; }

	public IInteractRewardParamT()
	{
		Type = ELevelPlayRewardType.None;
		RewardId = 0;
		FirstRewardId = 0;
		RewardEntityId = 0;
		Reset = null;
		RewardCompleteActions = null;
		FirstCompleteActions = null;
		NullMask = 0;
	}
}
