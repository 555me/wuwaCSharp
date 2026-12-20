using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap;

public static class WorldMapDefine
{
	public const string MULTI_MAP_SELECT_ICON_PATH = "SP_MarkMultiMapSelect";

	public const string BLOCK_MARK_ICON_PATH = "SP_MarkBlock";

	public const string SUB_ICON_PATH = "SP_MarkRecommend";

	public const string MULTI_MAP_ICON_PATH = "SP_MarkMultiMap";

	public const string TEMPORARY_TELEPORT_NORMAL_ICON_PATH = "SP_MarkTime";

	public const string MORALE_FLAG_BOX_ICON_PATH = "SP_MarkGift";

	public const string MARK_ITEM_VIEW_PATH = "UiItem_WorldMapMark_Prefab";

	public const int MARK_CLICK_RANGE = 50;

	public const int DEBUG_SPHERE_DEFAULT_RADIUS = 30;

	public const int DEBUG_SPHERE_DEFAULT_SEGMENTS = 30;

	public const int DEBUG_SPHERE_DEFAULT_DURATION = 3;

	public const float SCALE_STEP = 0.1f;

	public const float TRANSLUCENT_MARK_ALPHA = 0.5f;

	public const int HUANG_LONG_COUNTRY_ID = 1;

	[StaticVariableRuleIgnore]
	public static List<(int, Type)> SecondaryUiPanelComponentsRegisterInfoA;

	[StaticVariableRuleIgnore]
	public static List<(int, Type)> SecondaryUiPanelComponentsRegisterInfoB;

	[StaticVariableRuleIgnore]
	public static readonly string[] OnlinePlayerIconPathList;

	[StaticVariableRuleIgnore]
	public static readonly string[] OnlinePlayerIconPathList2;

	static WorldMapDefine()
	{
		int num = 57;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIText));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (16, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIText));
		num2++;
		span[num2] = (21, typeof(UUIItem));
		num2++;
		span[num2] = (22, typeof(UUIItem));
		num2++;
		span[num2] = (23, typeof(UUISprite));
		num2++;
		span[num2] = (24, typeof(UUISprite));
		num2++;
		span[num2] = (25, typeof(UUIItem));
		num2++;
		span[num2] = (26, typeof(UUIItem));
		num2++;
		span[num2] = (27, typeof(UUIItem));
		num2++;
		span[num2] = (28, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (29, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (30, typeof(UUIText));
		num2++;
		span[num2] = (31, typeof(UUIItem));
		num2++;
		span[num2] = (32, typeof(UUIItem));
		num2++;
		span[num2] = (33, typeof(UUIItem));
		num2++;
		span[num2] = (34, typeof(UUISprite));
		num2++;
		span[num2] = (35, typeof(UUIItem));
		num2++;
		span[num2] = (36, typeof(UUIText));
		num2++;
		span[num2] = (37, typeof(UUIItem));
		num2++;
		span[num2] = (38, typeof(UUIText));
		num2++;
		span[num2] = (39, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (40, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (41, typeof(UUIItem));
		num2++;
		span[num2] = (42, typeof(UUIText));
		num2++;
		span[num2] = (43, typeof(UUIItem));
		num2++;
		span[num2] = (44, typeof(UUIItem));
		num2++;
		span[num2] = (45, typeof(UUIItem));
		num2++;
		span[num2] = (46, typeof(UUIText));
		num2++;
		span[num2] = (47, typeof(UUIItem));
		num2++;
		span[num2] = (48, typeof(UUIItem));
		num2++;
		span[num2] = (49, typeof(UUIText));
		num2++;
		span[num2] = (50, typeof(UUIText));
		num2++;
		span[num2] = (51, typeof(UUIText));
		num2++;
		span[num2] = (53, typeof(UUIItem));
		num2++;
		span[num2] = (54, typeof(UUIItem));
		num2++;
		span[num2] = (55, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (56, typeof(UUIItem));
		num2++;
		span[num2] = (57, typeof(UUIItem));
		SecondaryUiPanelComponentsRegisterInfoA = list;
		num2 = 17;
		List<(int, Type)> list2 = new List<(int, Type)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		span = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span[num] = (0, typeof(UUISprite));
		num++;
		span[num] = (1, typeof(UUIText));
		num++;
		span[num] = (2, typeof(UUIText));
		num++;
		span[num] = (3, typeof(UUIText));
		num++;
		span[num] = (4, typeof(UUIItem));
		num++;
		span[num] = (5, typeof(UUIItem));
		num++;
		span[num] = (6, typeof(UUIItem));
		num++;
		span[num] = (7, typeof(UUIItem));
		num++;
		span[num] = (8, typeof(UUIItem));
		num++;
		span[num] = (9, typeof(UUISprite));
		num++;
		span[num] = (10, typeof(UUIButtonComponent));
		num++;
		span[num] = (11, typeof(UUISprite));
		num++;
		span[num] = (12, typeof(UUIButtonComponent));
		num++;
		span[num] = (13, typeof(UUIItem));
		num++;
		span[num] = (14, typeof(UUIItem));
		num++;
		span[num] = (15, typeof(UUIItem));
		num++;
		span[num] = (16, typeof(UUIItem));
		SecondaryUiPanelComponentsRegisterInfoB = list2;
		OnlinePlayerIconPathList = new string[3] { "SP_MapFollowing1", "SP_MapFollowing2", "SP_MapFollowing3" };
		OnlinePlayerIconPathList2 = new string[3] { "SP_IconMap_Mark_1P_UI", "SP_IconMap_Mark_2P_UI", "SP_IconMap_Mark_3P_UI" };
	}
}
