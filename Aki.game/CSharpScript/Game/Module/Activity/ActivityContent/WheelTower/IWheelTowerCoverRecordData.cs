using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;

public interface IWheelTowerCoverRecordData
{
	int TotalScore { get; set; }

	int TeamScore { get; set; }

	List<int> TeamRoleIdList { get; set; }

	int BuffId { get; set; }

	int BossRound { get; set; }

	int BossWave { get; set; }

	int NeedChallengeBossWaveNum { get; set; }

	int AddTeamScore { get; set; }
}
