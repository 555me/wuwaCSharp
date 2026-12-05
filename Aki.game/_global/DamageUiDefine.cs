using System.Collections.Generic;
using CSharpScript.Game.Module.AdventureGuide;
using CSharpScript.Game.Ui;

public class DamageUiDefine
{
	public readonly struct DamageParentSlot(ELayerType layer, int index)
	{
		public readonly ELayerType Layer = layer;

		public readonly int Index = index;
	}

	public const string DEFAULT_DAMAGE_DYNAMIC_BATCH = "UiItem_DamageView_Num_Prefab";

	public const string DEFAULT_DAMAGE_VIEW = "UiItem_DamageView_Sim_Prefab";

	[StaticVariableRuleIgnore]
	public static readonly DamageParentSlot DefaultDamageParent = new DamageParentSlot(ELayerType.HUD, 0);

	[StaticVariableRuleIgnore]
	public static readonly Dictionary<EDungeonSubType, DamageParentSlot> inst2DamageParent = new Dictionary<EDungeonSubType, DamageParentSlot> { 
	{
		EDungeonSubType.DangoBrawl,
		new DamageParentSlot(ELayerType.BattleFloat, 0)
	} };

	[StaticVariableRuleIgnore]
	public static readonly Dictionary<EDungeonSubType, string> inst2DamageDynamicBatch = new Dictionary<EDungeonSubType, string>
	{
		{
			EDungeonSubType.PinballBattle,
			"UiItem_DamageViewCatapultStory_Num_Prefab"
		},
		{
			EDungeonSubType.Kurotato,
			"UiItem_DamageView_Num_Potato_Prefab"
		},
		{
			EDungeonSubType.DangoBrawl,
			"UiItem_DamageViewDangoBrawl"
		}
	};

	[StaticVariableRuleIgnore]
	public static readonly Dictionary<EDungeonSubType, string> inst2DamageView = new Dictionary<EDungeonSubType, string> { 
	{
		EDungeonSubType.PinballBattle,
		"UiItem_DamageView_Sim_Prefab"
	} };
}
