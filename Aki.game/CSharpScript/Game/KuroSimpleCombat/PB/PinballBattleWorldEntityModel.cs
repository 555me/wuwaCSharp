using System.Collections.Generic;

namespace CSharpScript.Game.KuroSimpleCombat.PB;

internal class PinballBattleWorldEntityModel
{
	public int Uid;

	public int CombatId;

	public int PropertyId;

	public string? AssetPath;

	public int? SplineId;

	public Dictionary<int, int>? BuffIdLayers;

	public Dictionary<int, int>? AttributeMap;
}
