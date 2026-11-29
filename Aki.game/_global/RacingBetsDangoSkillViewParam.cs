using System;
using System.Collections.Generic;

public class RacingBetsDangoSkillViewParam : IRacingBetsDangoSkillViewParam
{
	public List<RacingBetsDungeonDangoInfo> DangoList { get; set; }

	public Action? CloseCallback { get; set; }
}
