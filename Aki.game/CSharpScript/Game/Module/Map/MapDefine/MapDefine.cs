using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Map.MapDefine;

[StaticVariableRuleIgnore]
public static class MapDefine
{
	public const float FLOAT_0_01 = 0.01f;

	public static readonly Vector world2UiUnit = Vector.Create(0.009999999776482582, -0.009999999776482582, 0.009999999776482582);

	public static readonly Vector2D worldToScreenScale = Vector2D.Create(0.009999999776482582, -0.009999999776482582);

	public const int DETAIL_TILE_REALSIZE = 850;

	public const int MINI_MAP_RADIUS = 200;

	public const int MINI_MAP_UPDATE_GAP = 20;

	public const int MINI_MAP_DEFAULT_SCALE = 150;

	public const int UNIT = 100;

	public const int MARK_SCOPE = 50;

	public const int MARK_HASH_XY_PANDING = 100000;

	public const float MARK_WORLD_TO_HASH_SCALE = 0.01f;

	public const int BIG_WORLD_MAP_ID = 8;

	public const int HHA_BIG_WORLD_MAP_ID = 900;

	public const int BOX_MAP_ID = 912;

	public const int DETAIL_TILE_SPACE = 850;

	public const int DEFAULT_MAP_BORDER_ID = 1;

	public const float WORLD_MAP_MAX_SCALE = 2.5f;

	public const int HONAMI_MAP_ID = 907;

	public const int FISHING_SHIP_MARK_ID = 8;

	public static readonly HashSet<EMarkType> HasSingleComponentMarkType = new HashSet<EMarkType>
	{
		EMarkType.TreasureBoxDetector,
		EMarkType.Quest,
		EMarkType.EnrichmentArea
	};

	public static readonly HashSet<EMarkType> CanDisableGameplayFinishMarkType = new HashSet<EMarkType> { EMarkType.CommonGamePlay };

	public static readonly HashSet<EMarkType> ServerMarkIgnoreReadConfigSet = new HashSet<EMarkType>
	{
		EMarkType.Quest,
		EMarkType.Custom,
		EMarkType.EnrichmentArea,
		EMarkType.EnrichmentCollectProduct
	};

	public static readonly HashSet<EMarkType> MapLoadDirectlyConfigMarkSet = new HashSet<EMarkType> { EMarkType.FloatLightForest };

	public static readonly List<TreasureChestStatType> TreasureChestStatTypeDisplayOrder;

	public static readonly Dictionary<TreasureChestStatType, string> TreasureChestTitleTextId;

	public static readonly Dictionary<TreasureChestStatType, string> TreasureChestIconResourceId;

	public static readonly HashSet<ENUMS> AddMarkFilterInTeamModeSet;

	static MapDefine()
	{
		int num = 2;
		List<TreasureChestStatType> list = new List<TreasureChestStatType>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<TreasureChestStatType> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (TreasureChestStatType)1;
		num2++;
		span[num2] = (TreasureChestStatType)0;
		TreasureChestStatTypeDisplayOrder = list;
		TreasureChestTitleTextId = new Dictionary<TreasureChestStatType, string>
		{
			{
				(TreasureChestStatType)0,
				"DungeonRewardBox_Text"
			},
			{
				(TreasureChestStatType)1,
				"DungeonRewardHsinToken_Text"
			}
		};
		TreasureChestIconResourceId = new Dictionary<TreasureChestStatType, string>
		{
			{
				(TreasureChestStatType)0,
				"SP_IconMapBox"
			},
			{
				(TreasureChestStatType)1,
				"SP_IconMapFlower"
			}
		};
		AddMarkFilterInTeamModeSet = new HashSet<ENUMS>
		{
			(ENUMS)7,
			(ENUMS)5,
			(ENUMS)11,
			(ENUMS)8
		};
	}
}
