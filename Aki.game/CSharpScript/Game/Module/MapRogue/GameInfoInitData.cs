using System.Collections.Generic;

namespace CSharpScript.Game.Module.MapRogue;

public class GameInfoInitData : IGameInfoInitData
{
	public int InstanceId { get; set; }

	public int RandomSeed { get; set; }

	public int MoodMin { get; set; }

	public int MoodMax { get; set; }

	public int InitMood { get; set; }

	public List<MapGridData> MapGrids { get; set; }

	public int MapWidth { get; set; }

	public int MapHeight { get; set; }

	public int PlayerGridIndex { get; set; }

	public int TeamLv { get; set; }

	public bool InBattle { get; set; }

	public int CurrencyItemId { get; set; }

	public int MoodRuleId { get; set; }

	public int RoleMaxStar { get; set; }

	public int RoleLevel { get; set; }
}
