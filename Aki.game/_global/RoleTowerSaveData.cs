using System.Collections.Generic;

public class RoleTowerSaveData
{
	public int LevelId;

	public int MainRoleId;

	public bool IsMainTrial;

	public List<int> AssistRoleIds = new List<int>();

	public int TeamStar;

	public bool HasTeamStarInfo;

	public int CarryTokenId;

	public int EchoLevel;

	public int EchoExp;

	public bool HasEchoInfo;

	public int CurStageId;

	public int CurFloorId;

	public int CurWaveIndex;

	public long DungeonRemainTime;

	public Dictionary<int, int> FatigueMap = new Dictionary<int, int>();

	public Dictionary<int, int> InitialTokens = new Dictionary<int, int>();
}
