using System;
using System.Collections.Generic;

public interface IRacingBetsDangoSkillViewParam
{
	List<RacingBetsDungeonDangoInfo> DangoList { get; set; }

	Action? CloseCallback { get; set; }
}
