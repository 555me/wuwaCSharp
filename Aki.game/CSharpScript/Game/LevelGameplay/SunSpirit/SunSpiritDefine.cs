using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.SunSpirit;

public static class SunSpiritDefine
{
	[StaticVariableRuleIgnore]
	public static readonly Dictionary<ESunSpiritStateType, string> sunSpiritStateTypeToString = new Dictionary<ESunSpiritStateType, string>
	{
		[ESunSpiritStateType.None] = "None",
		[ESunSpiritStateType.FlyingToGear] = "FlyingToGear",
		[ESunSpiritStateType.FlyingToPlayer] = "FlyingToPlayer",
		[ESunSpiritStateType.OccupiedByGear] = "OccupiedByGear",
		[ESunSpiritStateType.OccupiedByPlayer] = "OccupiedByPlayer"
	};
}
