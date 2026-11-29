using System.Collections.Generic;

namespace CSharpScript.Game.Module.GeneralLogicTree;

public class ParkourExtraInfo : GeneralLogicTreeNodeExtraInfo
{
	public Dictionary<int, int>? TotalScore;

	public ParkourExtraInfo()
	{
		Type = EExtraInfoType.Parkour;
	}
}
