using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IVariableRewardParamT
{
	public ELevelPlayRewardType Type { get; set; }

	public List<IVariableRewardConfigT> RewardConfig { get; set; }

	public IVariableRewardParamT()
	{
		Type = ELevelPlayRewardType.None;
		RewardConfig = null;
	}
}
