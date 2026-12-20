using System;

namespace CSharpScript.Game.Ui;

public class UiActorPoolConfig : IStaticVariableResetter
{
	public static IPrepareLoadStruct[]? PrepareConfigList;

	static UiActorPoolConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		PrepareConfigList = new IPrepareLoadStruct[24]
		{
			new PrepareLoadStruct
			{
				ResourceId = "UiItem_NPCIcon_Prefab",
				CacheCount = () => 30
			},
			new PrepareLoadStruct
			{
				ResourceId = "UiItem_Mark_Prefab",
				CacheCount = () => 2
			},
			new PrepareLoadStruct
			{
				ResourceId = "UiItem_MarkMapName_Prefab",
				CacheCount = () => 2
			},
			new PrepareLoadStruct
			{
				ResourceId = "UiItem_MarkArea_Prefab",
				CacheCount = () => 2
			},
			new PrepareLoadStruct
			{
				ResourceId = "UiItem_ProbeArea",
				CacheCount = () => 2
			},
			new PrepareLoadStruct
			{
				ResourceId = "UiItem_MarkChoose_Prefab",
				CacheCount = () => 2
			},
			new PrepareLoadStruct
			{
				ResourceId = "UiItem_MarkOut_Prefab",
				CacheCount = () => 2
			},
			new PrepareLoadStruct
			{
				ResourceId = "UiItem_MarkTrackNia_Prefab",
				CacheCount = () => 2
			},
			new PrepareLoadStruct
			{
				ResourceId = "UiItem_Map_Prefab",
				CacheCount = () => 0
			},
			new PrepareLoadStruct
			{
				ResourceId = "UiItem_MiniMap_Prefab",
				CacheCount = () => 1
			},
			new PrepareLoadStruct
			{
				ResourceId = "UiItem_WorldMapMark_Prefab",
				CacheCount = () => 20
			},
			new PrepareLoadStruct
			{
				ResourceId = "UiItem_MarkArrow_Prefab",
				CacheCount = () => 4
			},
			new PrepareLoadStruct
			{
				ResourceId = "UiItem_MarkChildNode_Prefab",
				CacheCount = () => 4
			},
			new PrepareLoadStruct
			{
				ResourceId = "UiView_InteractionHint_Prefab",
				CacheCount = () => 1
			},
			new PrepareLoadStruct
			{
				ResourceId = "UiView_Roulette_Prefab",
				CacheCount = () => 1
			},
			new PrepareLoadStruct
			{
				ResourceId = "UiItem_SuoDing",
				CacheCount = () => 1
			},
			new PrepareLoadStruct
			{
				ResourceId = "UiItem_PartState_Prefab",
				CacheCount = () => 1
			},
			new PrepareLoadStruct
			{
				ResourceId = "UiView_AcquireIntro_Prefab",
				CacheCount = () => 1
			},
			new PrepareLoadStruct
			{
				ResourceId = "UiItem_ItemListA",
				CacheCount = () => 3
			},
			new PrepareLoadStruct
			{
				ResourceId = "UiItem_ItemListB",
				CacheCount = () => 4
			},
			new PrepareLoadStruct
			{
				ResourceId = "UiView_NewItemTips_Prefab",
				CacheCount = () => 1
			},
			new PrepareLoadStruct
			{
				ResourceId = "UiView_BlackScreen_Prefab",
				CacheCount = () => 1
			},
			new PrepareLoadStruct
			{
				ResourceId = "UiView_BlackFadeScreen_Prefab",
				CacheCount = () => 1
			},
			new PrepareLoadStruct
			{
				ResourceId = "UiItem_InteractionSpot",
				CacheCount = () => 1
			}
		};
	}

	public static void ResetStaticDefaultValue()
	{
		PrepareConfigList = null;
	}
}
