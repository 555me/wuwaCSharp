using System.Collections.Generic;

namespace CSharpScript.Game.Module.MapRogue;

public interface IGameInfoInitData
{
	int InstanceId { get; set; }

	int RandomSeed { get; set; }

	int MoodMin { get; set; }

	int MoodMax { get; set; }

	int InitMood { get; set; }

	List<MapGridData> MapGrids { get; set; }

	int MapWidth { get; set; }

	int MapHeight { get; set; }

	int PlayerGridIndex { get; set; }

	int TeamLv { get; set; }

	bool InBattle { get; set; }

	int CurrencyItemId { get; set; }

	int MoodRuleId { get; set; }

	int RoleMaxStar { get; set; }

	int RoleLevel { get; set; }
}
