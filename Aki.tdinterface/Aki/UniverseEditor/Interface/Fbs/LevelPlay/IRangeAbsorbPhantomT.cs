using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IRangeAbsorbPhantomT
{
	public int PlayerActiveFuncRangeEntity { get; set; }

	public int AutoAbsorbRangeEntity { get; set; }

	public List<int> IntervalKillNumber { get; set; }

	public float DelayTime { get; set; }

	public byte NullMask { get; set; }

	public IRangeAbsorbPhantomT()
	{
		PlayerActiveFuncRangeEntity = 0;
		AutoAbsorbRangeEntity = 0;
		IntervalKillNumber = null;
		DelayTime = 0f;
		NullMask = 0;
	}
}
