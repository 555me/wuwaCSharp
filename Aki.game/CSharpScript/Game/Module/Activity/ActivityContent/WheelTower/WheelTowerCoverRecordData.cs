using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;

public class WheelTowerCoverRecordData : IWheelTowerCoverRecordData
{
	public int TotalScore { get; set; }

	public int TeamScore { get; set; }

	public List<int> TeamRoleIdList { get; set; } = new List<int>();

	public int BuffId { get; set; }

	public int BossRound { get; set; }

	public int BossWave { get; set; }

	public int NeedChallengeBossWaveNum { get; set; }

	public int AddTeamScore { get; set; }
}
