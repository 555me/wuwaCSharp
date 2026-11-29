using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IRollBlockLevelConfigT
{
	public int Difficulty { get; set; }

	public IRollBlockBoardConfigT GridConfig { get; set; }

	public int DefaultControlledBlockId { get; set; }

	public int HintStepThreshold { get; set; }

	public List<TRollBlockHintStepUnion> HintSteps { get; set; }

	public int RewardId { get; set; }

	public int SubCameraTag { get; set; }

	public byte NullMask { get; set; }

	public IRollBlockLevelConfigT()
	{
		Difficulty = 0;
		GridConfig = null;
		DefaultControlledBlockId = 0;
		HintStepThreshold = 0;
		HintSteps = null;
		RewardId = 0;
		SubCameraTag = 0;
		NullMask = 0;
	}
}
