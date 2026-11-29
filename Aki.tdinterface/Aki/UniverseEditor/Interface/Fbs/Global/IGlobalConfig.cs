using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Global;

public struct IGlobalConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string ActionConfigPath
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string ComponentConfigPath
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string EntityConfigPath
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string BlueprintConfigPath
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string LevelsConfigPath
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string SubWpMapConfigPath
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string LevelsDir
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string LevelsDataDir
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string TemplateDir
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string TemplateConfigPath
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string EntityDataConfigPath
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string TypeScriptRoot
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string CsvFileDir
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string FlowListDir
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string QuestListDir
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string QuestListExportDir
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string EntityStateConfigPath
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string EntityOwnerConfigPath
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string ChildEntityOwnerConfigPath
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string AlwaysLoadEntityConfigPath
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string LevelPlayListDir
	{
		get
		{
			int num = __p.__offset(44);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string LevelPlayListExportDir
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string DynamicLevelPlayListExportDir
	{
		get
		{
			int num = __p.__offset(48);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string TwoDimensionLevelListDir
	{
		get
		{
			int num = __p.__offset(50);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string DangoBrawlObjectTemplateDir
	{
		get
		{
			int num = __p.__offset(52);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string MarbleLevelConfigPath
	{
		get
		{
			int num = __p.__offset(54);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string DangoBrawlLevelConfigPath
	{
		get
		{
			int num = __p.__offset(56);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string DangoBrawlObjectTemplateConfigPath
	{
		get
		{
			int num = __p.__offset(58);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string FunctionalTestDir
	{
		get
		{
			int num = __p.__offset(60);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string FlowTemplateConfigPath
	{
		get
		{
			int num = __p.__offset(62);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string FlowTemplateCameraDir
	{
		get
		{
			int num = __p.__offset(64);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string FlowTemplateCameraConfigPath
	{
		get
		{
			int num = __p.__offset(66);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string FlowTemplateCameraConfgSourcePath
	{
		get
		{
			int num = __p.__offset(68);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string GlobalVarConfigPath
	{
		get
		{
			int num = __p.__offset(70);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string SystemVarConfigPath
	{
		get
		{
			int num = __p.__offset(72);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string VehicleRidingRolesConfigPath
	{
		get
		{
			int num = __p.__offset(74);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string OccupationConfigPath
	{
		get
		{
			int num = __p.__offset(76);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string OccupiedExportPath
	{
		get
		{
			int num = __p.__offset(78);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string InteractOptionConfigPath
	{
		get
		{
			int num = __p.__offset(80);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string AreaEntitiesPath
	{
		get
		{
			int num = __p.__offset(82);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string BtConfigPath
	{
		get
		{
			int num = __p.__offset(84);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string MontageConfigPath
	{
		get
		{
			int num = __p.__offset(86);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string AbpMontageConfigPath
	{
		get
		{
			int num = __p.__offset(88);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string AbpOverlayMontageConfigPath
	{
		get
		{
			int num = __p.__offset(90);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string AbpStateConfigPath
	{
		get
		{
			int num = __p.__offset(92);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string FaceExpressionConfigPath
	{
		get
		{
			int num = __p.__offset(94);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string AoiGroupPath
	{
		get
		{
			int num = __p.__offset(96);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string EntityPerformanceDataPath
	{
		get
		{
			int num = __p.__offset(98);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string ActorRefConfigPath
	{
		get
		{
			int num = __p.__offset(100);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string AoiDefineDataPath
	{
		get
		{
			int num = __p.__offset(102);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string PrefabDir
	{
		get
		{
			int num = __p.__offset(104);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string BundleDir
	{
		get
		{
			int num = __p.__offset(106);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string PrefabConfigPath
	{
		get
		{
			int num = __p.__offset(108);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string EditorStartConfig
	{
		get
		{
			int num = __p.__offset(110);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string BubbleConfigPath
	{
		get
		{
			int num = __p.__offset(112);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string LevelEntityVoxelPath
	{
		get
		{
			int num = __p.__offset(114);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string TidTextTempPath
	{
		get
		{
			int num = __p.__offset(116);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string AudioStatePath
	{
		get
		{
			int num = __p.__offset(118);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string PlotHandBookPath
	{
		get
		{
			int num = __p.__offset(120);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string PlotPositionPath
	{
		get
		{
			int num = __p.__offset(122);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string TextLibraryDir
	{
		get
		{
			int num = __p.__offset(124);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string EnrichmentArea
	{
		get
		{
			int num = __p.__offset(126);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string MarkedErrorCsvPath
	{
		get
		{
			int num = __p.__offset(128);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string BrokenRockConfig
	{
		get
		{
			int num = __p.__offset(130);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string GridItemShapeConfigPath
	{
		get
		{
			int num = __p.__offset(132);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string FishingRouletteConfig
	{
		get
		{
			int num = __p.__offset(134);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string AreaQuestTracking
	{
		get
		{
			int num = __p.__offset(136);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string OfflineComponentExportPath
	{
		get
		{
			int num = __p.__offset(138);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string SummonGongduolaConfigExportPath
	{
		get
		{
			int num = __p.__offset(140);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string HideGroupFixConfigPath
	{
		get
		{
			int num = __p.__offset(142);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string EntityFixProcessorPath
	{
		get
		{
			int num = __p.__offset(144);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string GravityAbnormalEntityListPath
	{
		get
		{
			int num = __p.__offset(146);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string ActorRefComponentsConfigPath
	{
		get
		{
			int num = __p.__offset(148);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string SeqRefComponentsConfigPath
	{
		get
		{
			int num = __p.__offset(150);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string QuestRefMp4Path
	{
		get
		{
			int num = __p.__offset(152);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string BehaviorTreeFragmentDir
	{
		get
		{
			int num = __p.__offset(154);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string CommonBtDir
	{
		get
		{
			int num = __p.__offset(156);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string CommonBtExportDir
	{
		get
		{
			int num = __p.__offset(158);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string LevelBuildingGrids
	{
		get
		{
			int num = __p.__offset(160);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string GlobalFixConfigPath
	{
		get
		{
			int num = __p.__offset(162);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string AreaFunctionConfigPath
	{
		get
		{
			int num = __p.__offset(164);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string DynamicSpawnMonsterRandomPoolConfigPath
	{
		get
		{
			int num = __p.__offset(166);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string EntityCustomPrimitiveData
	{
		get
		{
			int num = __p.__offset(168);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string AnimalStandbyTagPath
	{
		get
		{
			int num = __p.__offset(170);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string AnsPerformDataPath
	{
		get
		{
			int num = __p.__offset(172);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string RoadZonePath
	{
		get
		{
			int num = __p.__offset(174);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string UltraLeaveRadiusLevelPlayPath
	{
		get
		{
			int num = __p.__offset(176);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string AreaTeleportPath
	{
		get
		{
			int num = __p.__offset(178);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string SeqAreaPath
	{
		get
		{
			int num = __p.__offset(180);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string DungeonAreaOwnerDataPath
	{
		get
		{
			int num = __p.__offset(182);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string DungeonAreaReachableDataPath
	{
		get
		{
			int num = __p.__offset(184);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string TimeSchedulePath
	{
		get
		{
			int num = __p.__offset(186);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string AiBehaviorTreePath
	{
		get
		{
			int num = __p.__offset(188);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string RecallDataConfigPath
	{
		get
		{
			int num = __p.__offset(190);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string CombatOperationCaptureDir
	{
		get
		{
			int num = __p.__offset(192);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string RecallEntityConfigPath
	{
		get
		{
			int num = __p.__offset(194);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string DarkTideSpotPlanDir
	{
		get
		{
			int num = __p.__offset(196);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string DarkTideSpotPlanPath
	{
		get
		{
			int num = __p.__offset(198);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IGlobalConfig GetRootAsIGlobalConfig(ByteBuffer _bb)
	{
		return GetRootAsIGlobalConfig(_bb, default);
	}

	public static IGlobalConfig GetRootAsIGlobalConfig(ByteBuffer _bb, IGlobalConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGlobalConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetActionConfigPathBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetActionConfigPathArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public Span<byte> GetComponentConfigPathBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetComponentConfigPathArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public Span<byte> GetEntityConfigPathBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetEntityConfigPathArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public Span<byte> GetBlueprintConfigPathBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetBlueprintConfigPathArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public Span<byte> GetLevelsConfigPathBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetLevelsConfigPathArray()
	{
		return __p.__vector_as_array<byte>(12);
	}

	public Span<byte> GetSubWpMapConfigPathBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetSubWpMapConfigPathArray()
	{
		return __p.__vector_as_array<byte>(14);
	}

	public Span<byte> GetLevelsDirBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetLevelsDirArray()
	{
		return __p.__vector_as_array<byte>(16);
	}

	public Span<byte> GetLevelsDataDirBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetLevelsDataDirArray()
	{
		return __p.__vector_as_array<byte>(18);
	}

	public Span<byte> GetTemplateDirBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetTemplateDirArray()
	{
		return __p.__vector_as_array<byte>(20);
	}

	public Span<byte> GetTemplateConfigPathBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetTemplateConfigPathArray()
	{
		return __p.__vector_as_array<byte>(22);
	}

	public Span<byte> GetEntityDataConfigPathBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetEntityDataConfigPathArray()
	{
		return __p.__vector_as_array<byte>(24);
	}

	public Span<byte> GetTypeScriptRootBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetTypeScriptRootArray()
	{
		return __p.__vector_as_array<byte>(26);
	}

	public Span<byte> GetCsvFileDirBytes()
	{
		return __p.__vector_as_span<byte>(28, 1);
	}

	public byte[] GetCsvFileDirArray()
	{
		return __p.__vector_as_array<byte>(28);
	}

	public Span<byte> GetFlowListDirBytes()
	{
		return __p.__vector_as_span<byte>(30, 1);
	}

	public byte[] GetFlowListDirArray()
	{
		return __p.__vector_as_array<byte>(30);
	}

	public Span<byte> GetQuestListDirBytes()
	{
		return __p.__vector_as_span<byte>(32, 1);
	}

	public byte[] GetQuestListDirArray()
	{
		return __p.__vector_as_array<byte>(32);
	}

	public Span<byte> GetQuestListExportDirBytes()
	{
		return __p.__vector_as_span<byte>(34, 1);
	}

	public byte[] GetQuestListExportDirArray()
	{
		return __p.__vector_as_array<byte>(34);
	}

	public Span<byte> GetEntityStateConfigPathBytes()
	{
		return __p.__vector_as_span<byte>(36, 1);
	}

	public byte[] GetEntityStateConfigPathArray()
	{
		return __p.__vector_as_array<byte>(36);
	}

	public Span<byte> GetEntityOwnerConfigPathBytes()
	{
		return __p.__vector_as_span<byte>(38, 1);
	}

	public byte[] GetEntityOwnerConfigPathArray()
	{
		return __p.__vector_as_array<byte>(38);
	}

	public Span<byte> GetChildEntityOwnerConfigPathBytes()
	{
		return __p.__vector_as_span<byte>(40, 1);
	}

	public byte[] GetChildEntityOwnerConfigPathArray()
	{
		return __p.__vector_as_array<byte>(40);
	}

	public Span<byte> GetAlwaysLoadEntityConfigPathBytes()
	{
		return __p.__vector_as_span<byte>(42, 1);
	}

	public byte[] GetAlwaysLoadEntityConfigPathArray()
	{
		return __p.__vector_as_array<byte>(42);
	}

	public Span<byte> GetLevelPlayListDirBytes()
	{
		return __p.__vector_as_span<byte>(44, 1);
	}

	public byte[] GetLevelPlayListDirArray()
	{
		return __p.__vector_as_array<byte>(44);
	}

	public Span<byte> GetLevelPlayListExportDirBytes()
	{
		return __p.__vector_as_span<byte>(46, 1);
	}

	public byte[] GetLevelPlayListExportDirArray()
	{
		return __p.__vector_as_array<byte>(46);
	}

	public Span<byte> GetDynamicLevelPlayListExportDirBytes()
	{
		return __p.__vector_as_span<byte>(48, 1);
	}

	public byte[] GetDynamicLevelPlayListExportDirArray()
	{
		return __p.__vector_as_array<byte>(48);
	}

	public Span<byte> GetTwoDimensionLevelListDirBytes()
	{
		return __p.__vector_as_span<byte>(50, 1);
	}

	public byte[] GetTwoDimensionLevelListDirArray()
	{
		return __p.__vector_as_array<byte>(50);
	}

	public Span<byte> GetDangoBrawlObjectTemplateDirBytes()
	{
		return __p.__vector_as_span<byte>(52, 1);
	}

	public byte[] GetDangoBrawlObjectTemplateDirArray()
	{
		return __p.__vector_as_array<byte>(52);
	}

	public Span<byte> GetMarbleLevelConfigPathBytes()
	{
		return __p.__vector_as_span<byte>(54, 1);
	}

	public byte[] GetMarbleLevelConfigPathArray()
	{
		return __p.__vector_as_array<byte>(54);
	}

	public Span<byte> GetDangoBrawlLevelConfigPathBytes()
	{
		return __p.__vector_as_span<byte>(56, 1);
	}

	public byte[] GetDangoBrawlLevelConfigPathArray()
	{
		return __p.__vector_as_array<byte>(56);
	}

	public Span<byte> GetDangoBrawlObjectTemplateConfigPathBytes()
	{
		return __p.__vector_as_span<byte>(58, 1);
	}

	public byte[] GetDangoBrawlObjectTemplateConfigPathArray()
	{
		return __p.__vector_as_array<byte>(58);
	}

	public Span<byte> GetFunctionalTestDirBytes()
	{
		return __p.__vector_as_span<byte>(60, 1);
	}

	public byte[] GetFunctionalTestDirArray()
	{
		return __p.__vector_as_array<byte>(60);
	}

	public Span<byte> GetFlowTemplateConfigPathBytes()
	{
		return __p.__vector_as_span<byte>(62, 1);
	}

	public byte[] GetFlowTemplateConfigPathArray()
	{
		return __p.__vector_as_array<byte>(62);
	}

	public Span<byte> GetFlowTemplateCameraDirBytes()
	{
		return __p.__vector_as_span<byte>(64, 1);
	}

	public byte[] GetFlowTemplateCameraDirArray()
	{
		return __p.__vector_as_array<byte>(64);
	}

	public Span<byte> GetFlowTemplateCameraConfigPathBytes()
	{
		return __p.__vector_as_span<byte>(66, 1);
	}

	public byte[] GetFlowTemplateCameraConfigPathArray()
	{
		return __p.__vector_as_array<byte>(66);
	}

	public Span<byte> GetFlowTemplateCameraConfgSourcePathBytes()
	{
		return __p.__vector_as_span<byte>(68, 1);
	}

	public byte[] GetFlowTemplateCameraConfgSourcePathArray()
	{
		return __p.__vector_as_array<byte>(68);
	}

	public Span<byte> GetGlobalVarConfigPathBytes()
	{
		return __p.__vector_as_span<byte>(70, 1);
	}

	public byte[] GetGlobalVarConfigPathArray()
	{
		return __p.__vector_as_array<byte>(70);
	}

	public Span<byte> GetSystemVarConfigPathBytes()
	{
		return __p.__vector_as_span<byte>(72, 1);
	}

	public byte[] GetSystemVarConfigPathArray()
	{
		return __p.__vector_as_array<byte>(72);
	}

	public Span<byte> GetVehicleRidingRolesConfigPathBytes()
	{
		return __p.__vector_as_span<byte>(74, 1);
	}

	public byte[] GetVehicleRidingRolesConfigPathArray()
	{
		return __p.__vector_as_array<byte>(74);
	}

	public Span<byte> GetOccupationConfigPathBytes()
	{
		return __p.__vector_as_span<byte>(76, 1);
	}

	public byte[] GetOccupationConfigPathArray()
	{
		return __p.__vector_as_array<byte>(76);
	}

	public Span<byte> GetOccupiedExportPathBytes()
	{
		return __p.__vector_as_span<byte>(78, 1);
	}

	public byte[] GetOccupiedExportPathArray()
	{
		return __p.__vector_as_array<byte>(78);
	}

	public Span<byte> GetInteractOptionConfigPathBytes()
	{
		return __p.__vector_as_span<byte>(80, 1);
	}

	public byte[] GetInteractOptionConfigPathArray()
	{
		return __p.__vector_as_array<byte>(80);
	}

	public Span<byte> GetAreaEntitiesPathBytes()
	{
		return __p.__vector_as_span<byte>(82, 1);
	}

	public byte[] GetAreaEntitiesPathArray()
	{
		return __p.__vector_as_array<byte>(82);
	}

	public Span<byte> GetBtConfigPathBytes()
	{
		return __p.__vector_as_span<byte>(84, 1);
	}

	public byte[] GetBtConfigPathArray()
	{
		return __p.__vector_as_array<byte>(84);
	}

	public Span<byte> GetMontageConfigPathBytes()
	{
		return __p.__vector_as_span<byte>(86, 1);
	}

	public byte[] GetMontageConfigPathArray()
	{
		return __p.__vector_as_array<byte>(86);
	}

	public Span<byte> GetAbpMontageConfigPathBytes()
	{
		return __p.__vector_as_span<byte>(88, 1);
	}

	public byte[] GetAbpMontageConfigPathArray()
	{
		return __p.__vector_as_array<byte>(88);
	}

	public Span<byte> GetAbpOverlayMontageConfigPathBytes()
	{
		return __p.__vector_as_span<byte>(90, 1);
	}

	public byte[] GetAbpOverlayMontageConfigPathArray()
	{
		return __p.__vector_as_array<byte>(90);
	}

	public Span<byte> GetAbpStateConfigPathBytes()
	{
		return __p.__vector_as_span<byte>(92, 1);
	}

	public byte[] GetAbpStateConfigPathArray()
	{
		return __p.__vector_as_array<byte>(92);
	}

	public Span<byte> GetFaceExpressionConfigPathBytes()
	{
		return __p.__vector_as_span<byte>(94, 1);
	}

	public byte[] GetFaceExpressionConfigPathArray()
	{
		return __p.__vector_as_array<byte>(94);
	}

	public Span<byte> GetAoiGroupPathBytes()
	{
		return __p.__vector_as_span<byte>(96, 1);
	}

	public byte[] GetAoiGroupPathArray()
	{
		return __p.__vector_as_array<byte>(96);
	}

	public Span<byte> GetEntityPerformanceDataPathBytes()
	{
		return __p.__vector_as_span<byte>(98, 1);
	}

	public byte[] GetEntityPerformanceDataPathArray()
	{
		return __p.__vector_as_array<byte>(98);
	}

	public Span<byte> GetActorRefConfigPathBytes()
	{
		return __p.__vector_as_span<byte>(100, 1);
	}

	public byte[] GetActorRefConfigPathArray()
	{
		return __p.__vector_as_array<byte>(100);
	}

	public Span<byte> GetAoiDefineDataPathBytes()
	{
		return __p.__vector_as_span<byte>(102, 1);
	}

	public byte[] GetAoiDefineDataPathArray()
	{
		return __p.__vector_as_array<byte>(102);
	}

	public Span<byte> GetPrefabDirBytes()
	{
		return __p.__vector_as_span<byte>(104, 1);
	}

	public byte[] GetPrefabDirArray()
	{
		return __p.__vector_as_array<byte>(104);
	}

	public Span<byte> GetBundleDirBytes()
	{
		return __p.__vector_as_span<byte>(106, 1);
	}

	public byte[] GetBundleDirArray()
	{
		return __p.__vector_as_array<byte>(106);
	}

	public Span<byte> GetPrefabConfigPathBytes()
	{
		return __p.__vector_as_span<byte>(108, 1);
	}

	public byte[] GetPrefabConfigPathArray()
	{
		return __p.__vector_as_array<byte>(108);
	}

	public Span<byte> GetEditorStartConfigBytes()
	{
		return __p.__vector_as_span<byte>(110, 1);
	}

	public byte[] GetEditorStartConfigArray()
	{
		return __p.__vector_as_array<byte>(110);
	}

	public Span<byte> GetBubbleConfigPathBytes()
	{
		return __p.__vector_as_span<byte>(112, 1);
	}

	public byte[] GetBubbleConfigPathArray()
	{
		return __p.__vector_as_array<byte>(112);
	}

	public Span<byte> GetLevelEntityVoxelPathBytes()
	{
		return __p.__vector_as_span<byte>(114, 1);
	}

	public byte[] GetLevelEntityVoxelPathArray()
	{
		return __p.__vector_as_array<byte>(114);
	}

	public Span<byte> GetTidTextTempPathBytes()
	{
		return __p.__vector_as_span<byte>(116, 1);
	}

	public byte[] GetTidTextTempPathArray()
	{
		return __p.__vector_as_array<byte>(116);
	}

	public Span<byte> GetAudioStatePathBytes()
	{
		return __p.__vector_as_span<byte>(118, 1);
	}

	public byte[] GetAudioStatePathArray()
	{
		return __p.__vector_as_array<byte>(118);
	}

	public Span<byte> GetPlotHandBookPathBytes()
	{
		return __p.__vector_as_span<byte>(120, 1);
	}

	public byte[] GetPlotHandBookPathArray()
	{
		return __p.__vector_as_array<byte>(120);
	}

	public Span<byte> GetPlotPositionPathBytes()
	{
		return __p.__vector_as_span<byte>(122, 1);
	}

	public byte[] GetPlotPositionPathArray()
	{
		return __p.__vector_as_array<byte>(122);
	}

	public Span<byte> GetTextLibraryDirBytes()
	{
		return __p.__vector_as_span<byte>(124, 1);
	}

	public byte[] GetTextLibraryDirArray()
	{
		return __p.__vector_as_array<byte>(124);
	}

	public Span<byte> GetEnrichmentAreaBytes()
	{
		return __p.__vector_as_span<byte>(126, 1);
	}

	public byte[] GetEnrichmentAreaArray()
	{
		return __p.__vector_as_array<byte>(126);
	}

	public Span<byte> GetMarkedErrorCsvPathBytes()
	{
		return __p.__vector_as_span<byte>(128, 1);
	}

	public byte[] GetMarkedErrorCsvPathArray()
	{
		return __p.__vector_as_array<byte>(128);
	}

	public Span<byte> GetBrokenRockConfigBytes()
	{
		return __p.__vector_as_span<byte>(130, 1);
	}

	public byte[] GetBrokenRockConfigArray()
	{
		return __p.__vector_as_array<byte>(130);
	}

	public Span<byte> GetGridItemShapeConfigPathBytes()
	{
		return __p.__vector_as_span<byte>(132, 1);
	}

	public byte[] GetGridItemShapeConfigPathArray()
	{
		return __p.__vector_as_array<byte>(132);
	}

	public Span<byte> GetFishingRouletteConfigBytes()
	{
		return __p.__vector_as_span<byte>(134, 1);
	}

	public byte[] GetFishingRouletteConfigArray()
	{
		return __p.__vector_as_array<byte>(134);
	}

	public Span<byte> GetAreaQuestTrackingBytes()
	{
		return __p.__vector_as_span<byte>(136, 1);
	}

	public byte[] GetAreaQuestTrackingArray()
	{
		return __p.__vector_as_array<byte>(136);
	}

	public Span<byte> GetOfflineComponentExportPathBytes()
	{
		return __p.__vector_as_span<byte>(138, 1);
	}

	public byte[] GetOfflineComponentExportPathArray()
	{
		return __p.__vector_as_array<byte>(138);
	}

	public Span<byte> GetSummonGongduolaConfigExportPathBytes()
	{
		return __p.__vector_as_span<byte>(140, 1);
	}

	public byte[] GetSummonGongduolaConfigExportPathArray()
	{
		return __p.__vector_as_array<byte>(140);
	}

	public Span<byte> GetHideGroupFixConfigPathBytes()
	{
		return __p.__vector_as_span<byte>(142, 1);
	}

	public byte[] GetHideGroupFixConfigPathArray()
	{
		return __p.__vector_as_array<byte>(142);
	}

	public Span<byte> GetEntityFixProcessorPathBytes()
	{
		return __p.__vector_as_span<byte>(144, 1);
	}

	public byte[] GetEntityFixProcessorPathArray()
	{
		return __p.__vector_as_array<byte>(144);
	}

	public Span<byte> GetGravityAbnormalEntityListPathBytes()
	{
		return __p.__vector_as_span<byte>(146, 1);
	}

	public byte[] GetGravityAbnormalEntityListPathArray()
	{
		return __p.__vector_as_array<byte>(146);
	}

	public Span<byte> GetActorRefComponentsConfigPathBytes()
	{
		return __p.__vector_as_span<byte>(148, 1);
	}

	public byte[] GetActorRefComponentsConfigPathArray()
	{
		return __p.__vector_as_array<byte>(148);
	}

	public Span<byte> GetSeqRefComponentsConfigPathBytes()
	{
		return __p.__vector_as_span<byte>(150, 1);
	}

	public byte[] GetSeqRefComponentsConfigPathArray()
	{
		return __p.__vector_as_array<byte>(150);
	}

	public Span<byte> GetQuestRefMp4PathBytes()
	{
		return __p.__vector_as_span<byte>(152, 1);
	}

	public byte[] GetQuestRefMp4PathArray()
	{
		return __p.__vector_as_array<byte>(152);
	}

	public Span<byte> GetBehaviorTreeFragmentDirBytes()
	{
		return __p.__vector_as_span<byte>(154, 1);
	}

	public byte[] GetBehaviorTreeFragmentDirArray()
	{
		return __p.__vector_as_array<byte>(154);
	}

	public Span<byte> GetCommonBtDirBytes()
	{
		return __p.__vector_as_span<byte>(156, 1);
	}

	public byte[] GetCommonBtDirArray()
	{
		return __p.__vector_as_array<byte>(156);
	}

	public Span<byte> GetCommonBtExportDirBytes()
	{
		return __p.__vector_as_span<byte>(158, 1);
	}

	public byte[] GetCommonBtExportDirArray()
	{
		return __p.__vector_as_array<byte>(158);
	}

	public Span<byte> GetLevelBuildingGridsBytes()
	{
		return __p.__vector_as_span<byte>(160, 1);
	}

	public byte[] GetLevelBuildingGridsArray()
	{
		return __p.__vector_as_array<byte>(160);
	}

	public Span<byte> GetGlobalFixConfigPathBytes()
	{
		return __p.__vector_as_span<byte>(162, 1);
	}

	public byte[] GetGlobalFixConfigPathArray()
	{
		return __p.__vector_as_array<byte>(162);
	}

	public Span<byte> GetAreaFunctionConfigPathBytes()
	{
		return __p.__vector_as_span<byte>(164, 1);
	}

	public byte[] GetAreaFunctionConfigPathArray()
	{
		return __p.__vector_as_array<byte>(164);
	}

	public Span<byte> GetDynamicSpawnMonsterRandomPoolConfigPathBytes()
	{
		return __p.__vector_as_span<byte>(166, 1);
	}

	public byte[] GetDynamicSpawnMonsterRandomPoolConfigPathArray()
	{
		return __p.__vector_as_array<byte>(166);
	}

	public Span<byte> GetEntityCustomPrimitiveDataBytes()
	{
		return __p.__vector_as_span<byte>(168, 1);
	}

	public byte[] GetEntityCustomPrimitiveDataArray()
	{
		return __p.__vector_as_array<byte>(168);
	}

	public Span<byte> GetAnimalStandbyTagPathBytes()
	{
		return __p.__vector_as_span<byte>(170, 1);
	}

	public byte[] GetAnimalStandbyTagPathArray()
	{
		return __p.__vector_as_array<byte>(170);
	}

	public Span<byte> GetAnsPerformDataPathBytes()
	{
		return __p.__vector_as_span<byte>(172, 1);
	}

	public byte[] GetAnsPerformDataPathArray()
	{
		return __p.__vector_as_array<byte>(172);
	}

	public Span<byte> GetRoadZonePathBytes()
	{
		return __p.__vector_as_span<byte>(174, 1);
	}

	public byte[] GetRoadZonePathArray()
	{
		return __p.__vector_as_array<byte>(174);
	}

	public Span<byte> GetUltraLeaveRadiusLevelPlayPathBytes()
	{
		return __p.__vector_as_span<byte>(176, 1);
	}

	public byte[] GetUltraLeaveRadiusLevelPlayPathArray()
	{
		return __p.__vector_as_array<byte>(176);
	}

	public Span<byte> GetAreaTeleportPathBytes()
	{
		return __p.__vector_as_span<byte>(178, 1);
	}

	public byte[] GetAreaTeleportPathArray()
	{
		return __p.__vector_as_array<byte>(178);
	}

	public Span<byte> GetSeqAreaPathBytes()
	{
		return __p.__vector_as_span<byte>(180, 1);
	}

	public byte[] GetSeqAreaPathArray()
	{
		return __p.__vector_as_array<byte>(180);
	}

	public Span<byte> GetDungeonAreaOwnerDataPathBytes()
	{
		return __p.__vector_as_span<byte>(182, 1);
	}

	public byte[] GetDungeonAreaOwnerDataPathArray()
	{
		return __p.__vector_as_array<byte>(182);
	}

	public Span<byte> GetDungeonAreaReachableDataPathBytes()
	{
		return __p.__vector_as_span<byte>(184, 1);
	}

	public byte[] GetDungeonAreaReachableDataPathArray()
	{
		return __p.__vector_as_array<byte>(184);
	}

	public Span<byte> GetTimeSchedulePathBytes()
	{
		return __p.__vector_as_span<byte>(186, 1);
	}

	public byte[] GetTimeSchedulePathArray()
	{
		return __p.__vector_as_array<byte>(186);
	}

	public Span<byte> GetAiBehaviorTreePathBytes()
	{
		return __p.__vector_as_span<byte>(188, 1);
	}

	public byte[] GetAiBehaviorTreePathArray()
	{
		return __p.__vector_as_array<byte>(188);
	}

	public Span<byte> GetRecallDataConfigPathBytes()
	{
		return __p.__vector_as_span<byte>(190, 1);
	}

	public byte[] GetRecallDataConfigPathArray()
	{
		return __p.__vector_as_array<byte>(190);
	}

	public Span<byte> GetCombatOperationCaptureDirBytes()
	{
		return __p.__vector_as_span<byte>(192, 1);
	}

	public byte[] GetCombatOperationCaptureDirArray()
	{
		return __p.__vector_as_array<byte>(192);
	}

	public Span<byte> GetRecallEntityConfigPathBytes()
	{
		return __p.__vector_as_span<byte>(194, 1);
	}

	public byte[] GetRecallEntityConfigPathArray()
	{
		return __p.__vector_as_array<byte>(194);
	}

	public Span<byte> GetDarkTideSpotPlanDirBytes()
	{
		return __p.__vector_as_span<byte>(196, 1);
	}

	public byte[] GetDarkTideSpotPlanDirArray()
	{
		return __p.__vector_as_array<byte>(196);
	}

	public Span<byte> GetDarkTideSpotPlanPathBytes()
	{
		return __p.__vector_as_span<byte>(198, 1);
	}

	public byte[] GetDarkTideSpotPlanPathArray()
	{
		return __p.__vector_as_array<byte>(198);
	}

	public static Offset<IGlobalConfig> CreateIGlobalConfig(FlatBufferBuilder builder, StringOffset ActionConfigPathOffset = default(StringOffset), StringOffset ComponentConfigPathOffset = default(StringOffset), StringOffset EntityConfigPathOffset = default(StringOffset), StringOffset BlueprintConfigPathOffset = default(StringOffset), StringOffset LevelsConfigPathOffset = default(StringOffset), StringOffset SubWpMapConfigPathOffset = default(StringOffset), StringOffset LevelsDirOffset = default(StringOffset), StringOffset LevelsDataDirOffset = default(StringOffset), StringOffset TemplateDirOffset = default(StringOffset), StringOffset TemplateConfigPathOffset = default(StringOffset), StringOffset EntityDataConfigPathOffset = default(StringOffset), StringOffset TypeScriptRootOffset = default(StringOffset), StringOffset CsvFileDirOffset = default(StringOffset), StringOffset FlowListDirOffset = default(StringOffset), StringOffset QuestListDirOffset = default(StringOffset), StringOffset QuestListExportDirOffset = default(StringOffset), StringOffset EntityStateConfigPathOffset = default(StringOffset), StringOffset EntityOwnerConfigPathOffset = default(StringOffset), StringOffset ChildEntityOwnerConfigPathOffset = default(StringOffset), StringOffset AlwaysLoadEntityConfigPathOffset = default(StringOffset), StringOffset LevelPlayListDirOffset = default(StringOffset), StringOffset LevelPlayListExportDirOffset = default(StringOffset), StringOffset DynamicLevelPlayListExportDirOffset = default(StringOffset), StringOffset TwoDimensionLevelListDirOffset = default(StringOffset), StringOffset DangoBrawlObjectTemplateDirOffset = default(StringOffset), StringOffset MarbleLevelConfigPathOffset = default(StringOffset), StringOffset DangoBrawlLevelConfigPathOffset = default(StringOffset), StringOffset DangoBrawlObjectTemplateConfigPathOffset = default(StringOffset), StringOffset FunctionalTestDirOffset = default(StringOffset), StringOffset FlowTemplateConfigPathOffset = default(StringOffset), StringOffset FlowTemplateCameraDirOffset = default(StringOffset), StringOffset FlowTemplateCameraConfigPathOffset = default(StringOffset), StringOffset FlowTemplateCameraConfgSourcePathOffset = default(StringOffset), StringOffset GlobalVarConfigPathOffset = default(StringOffset), StringOffset SystemVarConfigPathOffset = default(StringOffset), StringOffset VehicleRidingRolesConfigPathOffset = default(StringOffset), StringOffset OccupationConfigPathOffset = default(StringOffset), StringOffset OccupiedExportPathOffset = default(StringOffset), StringOffset InteractOptionConfigPathOffset = default(StringOffset), StringOffset AreaEntitiesPathOffset = default(StringOffset), StringOffset BtConfigPathOffset = default(StringOffset), StringOffset MontageConfigPathOffset = default(StringOffset), StringOffset AbpMontageConfigPathOffset = default(StringOffset), StringOffset AbpOverlayMontageConfigPathOffset = default(StringOffset), StringOffset AbpStateConfigPathOffset = default(StringOffset), StringOffset FaceExpressionConfigPathOffset = default(StringOffset), StringOffset AoiGroupPathOffset = default(StringOffset), StringOffset EntityPerformanceDataPathOffset = default(StringOffset), StringOffset ActorRefConfigPathOffset = default(StringOffset), StringOffset AoiDefineDataPathOffset = default(StringOffset), StringOffset PrefabDirOffset = default(StringOffset), StringOffset BundleDirOffset = default(StringOffset), StringOffset PrefabConfigPathOffset = default(StringOffset), StringOffset EditorStartConfigOffset = default(StringOffset), StringOffset BubbleConfigPathOffset = default(StringOffset), StringOffset LevelEntityVoxelPathOffset = default(StringOffset), StringOffset TidTextTempPathOffset = default(StringOffset), StringOffset AudioStatePathOffset = default(StringOffset), StringOffset PlotHandBookPathOffset = default(StringOffset), StringOffset PlotPositionPathOffset = default(StringOffset), StringOffset TextLibraryDirOffset = default(StringOffset), StringOffset EnrichmentAreaOffset = default(StringOffset), StringOffset MarkedErrorCsvPathOffset = default(StringOffset), StringOffset BrokenRockConfigOffset = default(StringOffset), StringOffset GridItemShapeConfigPathOffset = default(StringOffset), StringOffset FishingRouletteConfigOffset = default(StringOffset), StringOffset AreaQuestTrackingOffset = default(StringOffset), StringOffset OfflineComponentExportPathOffset = default(StringOffset), StringOffset SummonGongduolaConfigExportPathOffset = default(StringOffset), StringOffset HideGroupFixConfigPathOffset = default(StringOffset), StringOffset EntityFixProcessorPathOffset = default(StringOffset), StringOffset GravityAbnormalEntityListPathOffset = default(StringOffset), StringOffset ActorRefComponentsConfigPathOffset = default(StringOffset), StringOffset SeqRefComponentsConfigPathOffset = default(StringOffset), StringOffset QuestRefMp4PathOffset = default(StringOffset), StringOffset BehaviorTreeFragmentDirOffset = default(StringOffset), StringOffset CommonBtDirOffset = default(StringOffset), StringOffset CommonBtExportDirOffset = default(StringOffset), StringOffset LevelBuildingGridsOffset = default(StringOffset), StringOffset GlobalFixConfigPathOffset = default(StringOffset), StringOffset AreaFunctionConfigPathOffset = default(StringOffset), StringOffset DynamicSpawnMonsterRandomPoolConfigPathOffset = default(StringOffset), StringOffset EntityCustomPrimitiveDataOffset = default(StringOffset), StringOffset AnimalStandbyTagPathOffset = default(StringOffset), StringOffset AnsPerformDataPathOffset = default(StringOffset), StringOffset RoadZonePathOffset = default(StringOffset), StringOffset UltraLeaveRadiusLevelPlayPathOffset = default(StringOffset), StringOffset AreaTeleportPathOffset = default(StringOffset), StringOffset SeqAreaPathOffset = default(StringOffset), StringOffset DungeonAreaOwnerDataPathOffset = default(StringOffset), StringOffset DungeonAreaReachableDataPathOffset = default(StringOffset), StringOffset TimeSchedulePathOffset = default(StringOffset), StringOffset AiBehaviorTreePathOffset = default(StringOffset), StringOffset RecallDataConfigPathOffset = default(StringOffset), StringOffset CombatOperationCaptureDirOffset = default(StringOffset), StringOffset RecallEntityConfigPathOffset = default(StringOffset), StringOffset DarkTideSpotPlanDirOffset = default(StringOffset), StringOffset DarkTideSpotPlanPathOffset = default(StringOffset))
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(98);
		AddDarkTideSpotPlanPath(builder, DarkTideSpotPlanPathOffset);
		AddDarkTideSpotPlanDir(builder, DarkTideSpotPlanDirOffset);
		AddRecallEntityConfigPath(builder, RecallEntityConfigPathOffset);
		AddCombatOperationCaptureDir(builder, CombatOperationCaptureDirOffset);
		AddRecallDataConfigPath(builder, RecallDataConfigPathOffset);
		AddAiBehaviorTreePath(builder, AiBehaviorTreePathOffset);
		AddTimeSchedulePath(builder, TimeSchedulePathOffset);
		AddDungeonAreaReachableDataPath(builder, DungeonAreaReachableDataPathOffset);
		AddDungeonAreaOwnerDataPath(builder, DungeonAreaOwnerDataPathOffset);
		AddSeqAreaPath(builder, SeqAreaPathOffset);
		AddAreaTeleportPath(builder, AreaTeleportPathOffset);
		AddUltraLeaveRadiusLevelPlayPath(builder, UltraLeaveRadiusLevelPlayPathOffset);
		AddRoadZonePath(builder, RoadZonePathOffset);
		AddAnsPerformDataPath(builder, AnsPerformDataPathOffset);
		AddAnimalStandbyTagPath(builder, AnimalStandbyTagPathOffset);
		AddEntityCustomPrimitiveData(builder, EntityCustomPrimitiveDataOffset);
		AddDynamicSpawnMonsterRandomPoolConfigPath(builder, DynamicSpawnMonsterRandomPoolConfigPathOffset);
		AddAreaFunctionConfigPath(builder, AreaFunctionConfigPathOffset);
		AddGlobalFixConfigPath(builder, GlobalFixConfigPathOffset);
		AddLevelBuildingGrids(builder, LevelBuildingGridsOffset);
		AddCommonBtExportDir(builder, CommonBtExportDirOffset);
		AddCommonBtDir(builder, CommonBtDirOffset);
		AddBehaviorTreeFragmentDir(builder, BehaviorTreeFragmentDirOffset);
		AddQuestRefMp4Path(builder, QuestRefMp4PathOffset);
		AddSeqRefComponentsConfigPath(builder, SeqRefComponentsConfigPathOffset);
		AddActorRefComponentsConfigPath(builder, ActorRefComponentsConfigPathOffset);
		AddGravityAbnormalEntityListPath(builder, GravityAbnormalEntityListPathOffset);
		AddEntityFixProcessorPath(builder, EntityFixProcessorPathOffset);
		AddHideGroupFixConfigPath(builder, HideGroupFixConfigPathOffset);
		AddSummonGongduolaConfigExportPath(builder, SummonGongduolaConfigExportPathOffset);
		AddOfflineComponentExportPath(builder, OfflineComponentExportPathOffset);
		AddAreaQuestTracking(builder, AreaQuestTrackingOffset);
		AddFishingRouletteConfig(builder, FishingRouletteConfigOffset);
		AddGridItemShapeConfigPath(builder, GridItemShapeConfigPathOffset);
		AddBrokenRockConfig(builder, BrokenRockConfigOffset);
		AddMarkedErrorCsvPath(builder, MarkedErrorCsvPathOffset);
		AddEnrichmentArea(builder, EnrichmentAreaOffset);
		AddTextLibraryDir(builder, TextLibraryDirOffset);
		AddPlotPositionPath(builder, PlotPositionPathOffset);
		AddPlotHandBookPath(builder, PlotHandBookPathOffset);
		AddAudioStatePath(builder, AudioStatePathOffset);
		AddTidTextTempPath(builder, TidTextTempPathOffset);
		AddLevelEntityVoxelPath(builder, LevelEntityVoxelPathOffset);
		AddBubbleConfigPath(builder, BubbleConfigPathOffset);
		AddEditorStartConfig(builder, EditorStartConfigOffset);
		AddPrefabConfigPath(builder, PrefabConfigPathOffset);
		AddBundleDir(builder, BundleDirOffset);
		AddPrefabDir(builder, PrefabDirOffset);
		AddAoiDefineDataPath(builder, AoiDefineDataPathOffset);
		AddActorRefConfigPath(builder, ActorRefConfigPathOffset);
		AddEntityPerformanceDataPath(builder, EntityPerformanceDataPathOffset);
		AddAoiGroupPath(builder, AoiGroupPathOffset);
		AddFaceExpressionConfigPath(builder, FaceExpressionConfigPathOffset);
		AddAbpStateConfigPath(builder, AbpStateConfigPathOffset);
		AddAbpOverlayMontageConfigPath(builder, AbpOverlayMontageConfigPathOffset);
		AddAbpMontageConfigPath(builder, AbpMontageConfigPathOffset);
		AddMontageConfigPath(builder, MontageConfigPathOffset);
		AddBtConfigPath(builder, BtConfigPathOffset);
		AddAreaEntitiesPath(builder, AreaEntitiesPathOffset);
		AddInteractOptionConfigPath(builder, InteractOptionConfigPathOffset);
		AddOccupiedExportPath(builder, OccupiedExportPathOffset);
		AddOccupationConfigPath(builder, OccupationConfigPathOffset);
		AddVehicleRidingRolesConfigPath(builder, VehicleRidingRolesConfigPathOffset);
		AddSystemVarConfigPath(builder, SystemVarConfigPathOffset);
		AddGlobalVarConfigPath(builder, GlobalVarConfigPathOffset);
		AddFlowTemplateCameraConfgSourcePath(builder, FlowTemplateCameraConfgSourcePathOffset);
		AddFlowTemplateCameraConfigPath(builder, FlowTemplateCameraConfigPathOffset);
		AddFlowTemplateCameraDir(builder, FlowTemplateCameraDirOffset);
		AddFlowTemplateConfigPath(builder, FlowTemplateConfigPathOffset);
		AddFunctionalTestDir(builder, FunctionalTestDirOffset);
		AddDangoBrawlObjectTemplateConfigPath(builder, DangoBrawlObjectTemplateConfigPathOffset);
		AddDangoBrawlLevelConfigPath(builder, DangoBrawlLevelConfigPathOffset);
		AddMarbleLevelConfigPath(builder, MarbleLevelConfigPathOffset);
		AddDangoBrawlObjectTemplateDir(builder, DangoBrawlObjectTemplateDirOffset);
		AddTwoDimensionLevelListDir(builder, TwoDimensionLevelListDirOffset);
		AddDynamicLevelPlayListExportDir(builder, DynamicLevelPlayListExportDirOffset);
		AddLevelPlayListExportDir(builder, LevelPlayListExportDirOffset);
		AddLevelPlayListDir(builder, LevelPlayListDirOffset);
		AddAlwaysLoadEntityConfigPath(builder, AlwaysLoadEntityConfigPathOffset);
		AddChildEntityOwnerConfigPath(builder, ChildEntityOwnerConfigPathOffset);
		AddEntityOwnerConfigPath(builder, EntityOwnerConfigPathOffset);
		AddEntityStateConfigPath(builder, EntityStateConfigPathOffset);
		AddQuestListExportDir(builder, QuestListExportDirOffset);
		AddQuestListDir(builder, QuestListDirOffset);
		AddFlowListDir(builder, FlowListDirOffset);
		AddCsvFileDir(builder, CsvFileDirOffset);
		AddTypeScriptRoot(builder, TypeScriptRootOffset);
		AddEntityDataConfigPath(builder, EntityDataConfigPathOffset);
		AddTemplateConfigPath(builder, TemplateConfigPathOffset);
		AddTemplateDir(builder, TemplateDirOffset);
		AddLevelsDataDir(builder, LevelsDataDirOffset);
		AddLevelsDir(builder, LevelsDirOffset);
		AddSubWpMapConfigPath(builder, SubWpMapConfigPathOffset);
		AddLevelsConfigPath(builder, LevelsConfigPathOffset);
		AddBlueprintConfigPath(builder, BlueprintConfigPathOffset);
		AddEntityConfigPath(builder, EntityConfigPathOffset);
		AddComponentConfigPath(builder, ComponentConfigPathOffset);
		AddActionConfigPath(builder, ActionConfigPathOffset);
		return EndIGlobalConfig(builder);
	}

	public static void StartIGlobalConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(98);
	}

	public static void AddActionConfigPath(FlatBufferBuilder builder, StringOffset actionConfigPathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, actionConfigPathOffset.Value, 0);
	}

	public static void AddComponentConfigPath(FlatBufferBuilder builder, StringOffset componentConfigPathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, componentConfigPathOffset.Value, 0);
	}

	public static void AddEntityConfigPath(FlatBufferBuilder builder, StringOffset entityConfigPathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, entityConfigPathOffset.Value, 0);
	}

	public static void AddBlueprintConfigPath(FlatBufferBuilder builder, StringOffset blueprintConfigPathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, blueprintConfigPathOffset.Value, 0);
	}

	public static void AddLevelsConfigPath(FlatBufferBuilder builder, StringOffset levelsConfigPathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, levelsConfigPathOffset.Value, 0);
	}

	public static void AddSubWpMapConfigPath(FlatBufferBuilder builder, StringOffset subWpMapConfigPathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, subWpMapConfigPathOffset.Value, 0);
	}

	public static void AddLevelsDir(FlatBufferBuilder builder, StringOffset levelsDirOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, levelsDirOffset.Value, 0);
	}

	public static void AddLevelsDataDir(FlatBufferBuilder builder, StringOffset levelsDataDirOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, levelsDataDirOffset.Value, 0);
	}

	public static void AddTemplateDir(FlatBufferBuilder builder, StringOffset templateDirOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(8, templateDirOffset.Value, 0);
	}

	public static void AddTemplateConfigPath(FlatBufferBuilder builder, StringOffset templateConfigPathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(9, templateConfigPathOffset.Value, 0);
	}

	public static void AddEntityDataConfigPath(FlatBufferBuilder builder, StringOffset entityDataConfigPathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(10, entityDataConfigPathOffset.Value, 0);
	}

	public static void AddTypeScriptRoot(FlatBufferBuilder builder, StringOffset typeScriptRootOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(11, typeScriptRootOffset.Value, 0);
	}

	public static void AddCsvFileDir(FlatBufferBuilder builder, StringOffset csvFileDirOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(12, csvFileDirOffset.Value, 0);
	}

	public static void AddFlowListDir(FlatBufferBuilder builder, StringOffset flowListDirOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(13, flowListDirOffset.Value, 0);
	}

	public static void AddQuestListDir(FlatBufferBuilder builder, StringOffset questListDirOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(14, questListDirOffset.Value, 0);
	}

	public static void AddQuestListExportDir(FlatBufferBuilder builder, StringOffset questListExportDirOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(15, questListExportDirOffset.Value, 0);
	}

	public static void AddEntityStateConfigPath(FlatBufferBuilder builder, StringOffset entityStateConfigPathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(16, entityStateConfigPathOffset.Value, 0);
	}

	public static void AddEntityOwnerConfigPath(FlatBufferBuilder builder, StringOffset entityOwnerConfigPathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(17, entityOwnerConfigPathOffset.Value, 0);
	}

	public static void AddChildEntityOwnerConfigPath(FlatBufferBuilder builder, StringOffset childEntityOwnerConfigPathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(18, childEntityOwnerConfigPathOffset.Value, 0);
	}

	public static void AddAlwaysLoadEntityConfigPath(FlatBufferBuilder builder, StringOffset alwaysLoadEntityConfigPathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(19, alwaysLoadEntityConfigPathOffset.Value, 0);
	}

	public static void AddLevelPlayListDir(FlatBufferBuilder builder, StringOffset levelPlayListDirOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(20, levelPlayListDirOffset.Value, 0);
	}

	public static void AddLevelPlayListExportDir(FlatBufferBuilder builder, StringOffset levelPlayListExportDirOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(21, levelPlayListExportDirOffset.Value, 0);
	}

	public static void AddDynamicLevelPlayListExportDir(FlatBufferBuilder builder, StringOffset dynamicLevelPlayListExportDirOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(22, dynamicLevelPlayListExportDirOffset.Value, 0);
	}

	public static void AddTwoDimensionLevelListDir(FlatBufferBuilder builder, StringOffset twoDimensionLevelListDirOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(23, twoDimensionLevelListDirOffset.Value, 0);
	}

	public static void AddDangoBrawlObjectTemplateDir(FlatBufferBuilder builder, StringOffset dangoBrawlObjectTemplateDirOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(24, dangoBrawlObjectTemplateDirOffset.Value, 0);
	}

	public static void AddMarbleLevelConfigPath(FlatBufferBuilder builder, StringOffset marbleLevelConfigPathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(25, marbleLevelConfigPathOffset.Value, 0);
	}

	public static void AddDangoBrawlLevelConfigPath(FlatBufferBuilder builder, StringOffset dangoBrawlLevelConfigPathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(26, dangoBrawlLevelConfigPathOffset.Value, 0);
	}

	public static void AddDangoBrawlObjectTemplateConfigPath(FlatBufferBuilder builder, StringOffset dangoBrawlObjectTemplateConfigPathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(27, dangoBrawlObjectTemplateConfigPathOffset.Value, 0);
	}

	public static void AddFunctionalTestDir(FlatBufferBuilder builder, StringOffset functionalTestDirOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(28, functionalTestDirOffset.Value, 0);
	}

	public static void AddFlowTemplateConfigPath(FlatBufferBuilder builder, StringOffset flowTemplateConfigPathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(29, flowTemplateConfigPathOffset.Value, 0);
	}

	public static void AddFlowTemplateCameraDir(FlatBufferBuilder builder, StringOffset flowTemplateCameraDirOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(30, flowTemplateCameraDirOffset.Value, 0);
	}

	public static void AddFlowTemplateCameraConfigPath(FlatBufferBuilder builder, StringOffset flowTemplateCameraConfigPathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(31, flowTemplateCameraConfigPathOffset.Value, 0);
	}

	public static void AddFlowTemplateCameraConfgSourcePath(FlatBufferBuilder builder, StringOffset flowTemplateCameraConfgSourcePathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(32, flowTemplateCameraConfgSourcePathOffset.Value, 0);
	}

	public static void AddGlobalVarConfigPath(FlatBufferBuilder builder, StringOffset globalVarConfigPathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(33, globalVarConfigPathOffset.Value, 0);
	}

	public static void AddSystemVarConfigPath(FlatBufferBuilder builder, StringOffset systemVarConfigPathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(34, systemVarConfigPathOffset.Value, 0);
	}

	public static void AddVehicleRidingRolesConfigPath(FlatBufferBuilder builder, StringOffset vehicleRidingRolesConfigPathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(35, vehicleRidingRolesConfigPathOffset.Value, 0);
	}

	public static void AddOccupationConfigPath(FlatBufferBuilder builder, StringOffset occupationConfigPathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(36, occupationConfigPathOffset.Value, 0);
	}

	public static void AddOccupiedExportPath(FlatBufferBuilder builder, StringOffset occupiedExportPathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(37, occupiedExportPathOffset.Value, 0);
	}

	public static void AddInteractOptionConfigPath(FlatBufferBuilder builder, StringOffset interactOptionConfigPathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(38, interactOptionConfigPathOffset.Value, 0);
	}

	public static void AddAreaEntitiesPath(FlatBufferBuilder builder, StringOffset areaEntitiesPathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(39, areaEntitiesPathOffset.Value, 0);
	}

	public static void AddBtConfigPath(FlatBufferBuilder builder, StringOffset btConfigPathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(40, btConfigPathOffset.Value, 0);
	}

	public static void AddMontageConfigPath(FlatBufferBuilder builder, StringOffset montageConfigPathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(41, montageConfigPathOffset.Value, 0);
	}

	public static void AddAbpMontageConfigPath(FlatBufferBuilder builder, StringOffset abpMontageConfigPathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(42, abpMontageConfigPathOffset.Value, 0);
	}

	public static void AddAbpOverlayMontageConfigPath(FlatBufferBuilder builder, StringOffset abpOverlayMontageConfigPathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(43, abpOverlayMontageConfigPathOffset.Value, 0);
	}

	public static void AddAbpStateConfigPath(FlatBufferBuilder builder, StringOffset abpStateConfigPathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(44, abpStateConfigPathOffset.Value, 0);
	}

	public static void AddFaceExpressionConfigPath(FlatBufferBuilder builder, StringOffset faceExpressionConfigPathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(45, faceExpressionConfigPathOffset.Value, 0);
	}

	public static void AddAoiGroupPath(FlatBufferBuilder builder, StringOffset aoiGroupPathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(46, aoiGroupPathOffset.Value, 0);
	}

	public static void AddEntityPerformanceDataPath(FlatBufferBuilder builder, StringOffset entityPerformanceDataPathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(47, entityPerformanceDataPathOffset.Value, 0);
	}

	public static void AddActorRefConfigPath(FlatBufferBuilder builder, StringOffset actorRefConfigPathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(48, actorRefConfigPathOffset.Value, 0);
	}

	public static void AddAoiDefineDataPath(FlatBufferBuilder builder, StringOffset aoiDefineDataPathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(49, aoiDefineDataPathOffset.Value, 0);
	}

	public static void AddPrefabDir(FlatBufferBuilder builder, StringOffset prefabDirOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(50, prefabDirOffset.Value, 0);
	}

	public static void AddBundleDir(FlatBufferBuilder builder, StringOffset bundleDirOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(51, bundleDirOffset.Value, 0);
	}

	public static void AddPrefabConfigPath(FlatBufferBuilder builder, StringOffset prefabConfigPathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(52, prefabConfigPathOffset.Value, 0);
	}

	public static void AddEditorStartConfig(FlatBufferBuilder builder, StringOffset editorStartConfigOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(53, editorStartConfigOffset.Value, 0);
	}

	public static void AddBubbleConfigPath(FlatBufferBuilder builder, StringOffset bubbleConfigPathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(54, bubbleConfigPathOffset.Value, 0);
	}

	public static void AddLevelEntityVoxelPath(FlatBufferBuilder builder, StringOffset levelEntityVoxelPathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(55, levelEntityVoxelPathOffset.Value, 0);
	}

	public static void AddTidTextTempPath(FlatBufferBuilder builder, StringOffset tidTextTempPathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(56, tidTextTempPathOffset.Value, 0);
	}

	public static void AddAudioStatePath(FlatBufferBuilder builder, StringOffset audioStatePathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(57, audioStatePathOffset.Value, 0);
	}

	public static void AddPlotHandBookPath(FlatBufferBuilder builder, StringOffset plotHandBookPathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(58, plotHandBookPathOffset.Value, 0);
	}

	public static void AddPlotPositionPath(FlatBufferBuilder builder, StringOffset plotPositionPathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(59, plotPositionPathOffset.Value, 0);
	}

	public static void AddTextLibraryDir(FlatBufferBuilder builder, StringOffset textLibraryDirOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(60, textLibraryDirOffset.Value, 0);
	}

	public static void AddEnrichmentArea(FlatBufferBuilder builder, StringOffset enrichmentAreaOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(61, enrichmentAreaOffset.Value, 0);
	}

	public static void AddMarkedErrorCsvPath(FlatBufferBuilder builder, StringOffset markedErrorCsvPathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(62, markedErrorCsvPathOffset.Value, 0);
	}

	public static void AddBrokenRockConfig(FlatBufferBuilder builder, StringOffset brokenRockConfigOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(63, brokenRockConfigOffset.Value, 0);
	}

	public static void AddGridItemShapeConfigPath(FlatBufferBuilder builder, StringOffset gridItemShapeConfigPathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(64, gridItemShapeConfigPathOffset.Value, 0);
	}

	public static void AddFishingRouletteConfig(FlatBufferBuilder builder, StringOffset fishingRouletteConfigOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(65, fishingRouletteConfigOffset.Value, 0);
	}

	public static void AddAreaQuestTracking(FlatBufferBuilder builder, StringOffset areaQuestTrackingOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(66, areaQuestTrackingOffset.Value, 0);
	}

	public static void AddOfflineComponentExportPath(FlatBufferBuilder builder, StringOffset offlineComponentExportPathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(67, offlineComponentExportPathOffset.Value, 0);
	}

	public static void AddSummonGongduolaConfigExportPath(FlatBufferBuilder builder, StringOffset summonGongduolaConfigExportPathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(68, summonGongduolaConfigExportPathOffset.Value, 0);
	}

	public static void AddHideGroupFixConfigPath(FlatBufferBuilder builder, StringOffset hideGroupFixConfigPathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(69, hideGroupFixConfigPathOffset.Value, 0);
	}

	public static void AddEntityFixProcessorPath(FlatBufferBuilder builder, StringOffset entityFixProcessorPathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(70, entityFixProcessorPathOffset.Value, 0);
	}

	public static void AddGravityAbnormalEntityListPath(FlatBufferBuilder builder, StringOffset gravityAbnormalEntityListPathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(71, gravityAbnormalEntityListPathOffset.Value, 0);
	}

	public static void AddActorRefComponentsConfigPath(FlatBufferBuilder builder, StringOffset actorRefComponentsConfigPathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(72, actorRefComponentsConfigPathOffset.Value, 0);
	}

	public static void AddSeqRefComponentsConfigPath(FlatBufferBuilder builder, StringOffset seqRefComponentsConfigPathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(73, seqRefComponentsConfigPathOffset.Value, 0);
	}

	public static void AddQuestRefMp4Path(FlatBufferBuilder builder, StringOffset questRefMp4PathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(74, questRefMp4PathOffset.Value, 0);
	}

	public static void AddBehaviorTreeFragmentDir(FlatBufferBuilder builder, StringOffset behaviorTreeFragmentDirOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(75, behaviorTreeFragmentDirOffset.Value, 0);
	}

	public static void AddCommonBtDir(FlatBufferBuilder builder, StringOffset commonBtDirOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(76, commonBtDirOffset.Value, 0);
	}

	public static void AddCommonBtExportDir(FlatBufferBuilder builder, StringOffset commonBtExportDirOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(77, commonBtExportDirOffset.Value, 0);
	}

	public static void AddLevelBuildingGrids(FlatBufferBuilder builder, StringOffset levelBuildingGridsOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(78, levelBuildingGridsOffset.Value, 0);
	}

	public static void AddGlobalFixConfigPath(FlatBufferBuilder builder, StringOffset globalFixConfigPathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(79, globalFixConfigPathOffset.Value, 0);
	}

	public static void AddAreaFunctionConfigPath(FlatBufferBuilder builder, StringOffset areaFunctionConfigPathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(80, areaFunctionConfigPathOffset.Value, 0);
	}

	public static void AddDynamicSpawnMonsterRandomPoolConfigPath(FlatBufferBuilder builder, StringOffset dynamicSpawnMonsterRandomPoolConfigPathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(81, dynamicSpawnMonsterRandomPoolConfigPathOffset.Value, 0);
	}

	public static void AddEntityCustomPrimitiveData(FlatBufferBuilder builder, StringOffset entityCustomPrimitiveDataOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(82, entityCustomPrimitiveDataOffset.Value, 0);
	}

	public static void AddAnimalStandbyTagPath(FlatBufferBuilder builder, StringOffset animalStandbyTagPathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(83, animalStandbyTagPathOffset.Value, 0);
	}

	public static void AddAnsPerformDataPath(FlatBufferBuilder builder, StringOffset ansPerformDataPathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(84, ansPerformDataPathOffset.Value, 0);
	}

	public static void AddRoadZonePath(FlatBufferBuilder builder, StringOffset roadZonePathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(85, roadZonePathOffset.Value, 0);
	}

	public static void AddUltraLeaveRadiusLevelPlayPath(FlatBufferBuilder builder, StringOffset ultraLeaveRadiusLevelPlayPathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(86, ultraLeaveRadiusLevelPlayPathOffset.Value, 0);
	}

	public static void AddAreaTeleportPath(FlatBufferBuilder builder, StringOffset areaTeleportPathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(87, areaTeleportPathOffset.Value, 0);
	}

	public static void AddSeqAreaPath(FlatBufferBuilder builder, StringOffset seqAreaPathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(88, seqAreaPathOffset.Value, 0);
	}

	public static void AddDungeonAreaOwnerDataPath(FlatBufferBuilder builder, StringOffset dungeonAreaOwnerDataPathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(89, dungeonAreaOwnerDataPathOffset.Value, 0);
	}

	public static void AddDungeonAreaReachableDataPath(FlatBufferBuilder builder, StringOffset dungeonAreaReachableDataPathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(90, dungeonAreaReachableDataPathOffset.Value, 0);
	}

	public static void AddTimeSchedulePath(FlatBufferBuilder builder, StringOffset timeSchedulePathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(91, timeSchedulePathOffset.Value, 0);
	}

	public static void AddAiBehaviorTreePath(FlatBufferBuilder builder, StringOffset aiBehaviorTreePathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(92, aiBehaviorTreePathOffset.Value, 0);
	}

	public static void AddRecallDataConfigPath(FlatBufferBuilder builder, StringOffset recallDataConfigPathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(93, recallDataConfigPathOffset.Value, 0);
	}

	public static void AddCombatOperationCaptureDir(FlatBufferBuilder builder, StringOffset combatOperationCaptureDirOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(94, combatOperationCaptureDirOffset.Value, 0);
	}

	public static void AddRecallEntityConfigPath(FlatBufferBuilder builder, StringOffset recallEntityConfigPathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(95, recallEntityConfigPathOffset.Value, 0);
	}

	public static void AddDarkTideSpotPlanDir(FlatBufferBuilder builder, StringOffset darkTideSpotPlanDirOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(96, darkTideSpotPlanDirOffset.Value, 0);
	}

	public static void AddDarkTideSpotPlanPath(FlatBufferBuilder builder, StringOffset darkTideSpotPlanPathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(97, darkTideSpotPlanPathOffset.Value, 0);
	}

	public static Offset<IGlobalConfig> EndIGlobalConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGlobalConfig>(builder.EndTable());
	}

	public IGlobalConfigT UnPack()
	{
		IGlobalConfigT globalConfigT = new IGlobalConfigT();
		UnPackTo(globalConfigT);
		return globalConfigT;
	}

	public void UnPackTo(IGlobalConfigT _o)
	{
		_o.ActionConfigPath = ActionConfigPath;
		_o.ComponentConfigPath = ComponentConfigPath;
		_o.EntityConfigPath = EntityConfigPath;
		_o.BlueprintConfigPath = BlueprintConfigPath;
		_o.LevelsConfigPath = LevelsConfigPath;
		_o.SubWpMapConfigPath = SubWpMapConfigPath;
		_o.LevelsDir = LevelsDir;
		_o.LevelsDataDir = LevelsDataDir;
		_o.TemplateDir = TemplateDir;
		_o.TemplateConfigPath = TemplateConfigPath;
		_o.EntityDataConfigPath = EntityDataConfigPath;
		_o.TypeScriptRoot = TypeScriptRoot;
		_o.CsvFileDir = CsvFileDir;
		_o.FlowListDir = FlowListDir;
		_o.QuestListDir = QuestListDir;
		_o.QuestListExportDir = QuestListExportDir;
		_o.EntityStateConfigPath = EntityStateConfigPath;
		_o.EntityOwnerConfigPath = EntityOwnerConfigPath;
		_o.ChildEntityOwnerConfigPath = ChildEntityOwnerConfigPath;
		_o.AlwaysLoadEntityConfigPath = AlwaysLoadEntityConfigPath;
		_o.LevelPlayListDir = LevelPlayListDir;
		_o.LevelPlayListExportDir = LevelPlayListExportDir;
		_o.DynamicLevelPlayListExportDir = DynamicLevelPlayListExportDir;
		_o.TwoDimensionLevelListDir = TwoDimensionLevelListDir;
		_o.DangoBrawlObjectTemplateDir = DangoBrawlObjectTemplateDir;
		_o.MarbleLevelConfigPath = MarbleLevelConfigPath;
		_o.DangoBrawlLevelConfigPath = DangoBrawlLevelConfigPath;
		_o.DangoBrawlObjectTemplateConfigPath = DangoBrawlObjectTemplateConfigPath;
		_o.FunctionalTestDir = FunctionalTestDir;
		_o.FlowTemplateConfigPath = FlowTemplateConfigPath;
		_o.FlowTemplateCameraDir = FlowTemplateCameraDir;
		_o.FlowTemplateCameraConfigPath = FlowTemplateCameraConfigPath;
		_o.FlowTemplateCameraConfgSourcePath = FlowTemplateCameraConfgSourcePath;
		_o.GlobalVarConfigPath = GlobalVarConfigPath;
		_o.SystemVarConfigPath = SystemVarConfigPath;
		_o.VehicleRidingRolesConfigPath = VehicleRidingRolesConfigPath;
		_o.OccupationConfigPath = OccupationConfigPath;
		_o.OccupiedExportPath = OccupiedExportPath;
		_o.InteractOptionConfigPath = InteractOptionConfigPath;
		_o.AreaEntitiesPath = AreaEntitiesPath;
		_o.BtConfigPath = BtConfigPath;
		_o.MontageConfigPath = MontageConfigPath;
		_o.AbpMontageConfigPath = AbpMontageConfigPath;
		_o.AbpOverlayMontageConfigPath = AbpOverlayMontageConfigPath;
		_o.AbpStateConfigPath = AbpStateConfigPath;
		_o.FaceExpressionConfigPath = FaceExpressionConfigPath;
		_o.AoiGroupPath = AoiGroupPath;
		_o.EntityPerformanceDataPath = EntityPerformanceDataPath;
		_o.ActorRefConfigPath = ActorRefConfigPath;
		_o.AoiDefineDataPath = AoiDefineDataPath;
		_o.PrefabDir = PrefabDir;
		_o.BundleDir = BundleDir;
		_o.PrefabConfigPath = PrefabConfigPath;
		_o.EditorStartConfig = EditorStartConfig;
		_o.BubbleConfigPath = BubbleConfigPath;
		_o.LevelEntityVoxelPath = LevelEntityVoxelPath;
		_o.TidTextTempPath = TidTextTempPath;
		_o.AudioStatePath = AudioStatePath;
		_o.PlotHandBookPath = PlotHandBookPath;
		_o.PlotPositionPath = PlotPositionPath;
		_o.TextLibraryDir = TextLibraryDir;
		_o.EnrichmentArea = EnrichmentArea;
		_o.MarkedErrorCsvPath = MarkedErrorCsvPath;
		_o.BrokenRockConfig = BrokenRockConfig;
		_o.GridItemShapeConfigPath = GridItemShapeConfigPath;
		_o.FishingRouletteConfig = FishingRouletteConfig;
		_o.AreaQuestTracking = AreaQuestTracking;
		_o.OfflineComponentExportPath = OfflineComponentExportPath;
		_o.SummonGongduolaConfigExportPath = SummonGongduolaConfigExportPath;
		_o.HideGroupFixConfigPath = HideGroupFixConfigPath;
		_o.EntityFixProcessorPath = EntityFixProcessorPath;
		_o.GravityAbnormalEntityListPath = GravityAbnormalEntityListPath;
		_o.ActorRefComponentsConfigPath = ActorRefComponentsConfigPath;
		_o.SeqRefComponentsConfigPath = SeqRefComponentsConfigPath;
		_o.QuestRefMp4Path = QuestRefMp4Path;
		_o.BehaviorTreeFragmentDir = BehaviorTreeFragmentDir;
		_o.CommonBtDir = CommonBtDir;
		_o.CommonBtExportDir = CommonBtExportDir;
		_o.LevelBuildingGrids = LevelBuildingGrids;
		_o.GlobalFixConfigPath = GlobalFixConfigPath;
		_o.AreaFunctionConfigPath = AreaFunctionConfigPath;
		_o.DynamicSpawnMonsterRandomPoolConfigPath = DynamicSpawnMonsterRandomPoolConfigPath;
		_o.EntityCustomPrimitiveData = EntityCustomPrimitiveData;
		_o.AnimalStandbyTagPath = AnimalStandbyTagPath;
		_o.AnsPerformDataPath = AnsPerformDataPath;
		_o.RoadZonePath = RoadZonePath;
		_o.UltraLeaveRadiusLevelPlayPath = UltraLeaveRadiusLevelPlayPath;
		_o.AreaTeleportPath = AreaTeleportPath;
		_o.SeqAreaPath = SeqAreaPath;
		_o.DungeonAreaOwnerDataPath = DungeonAreaOwnerDataPath;
		_o.DungeonAreaReachableDataPath = DungeonAreaReachableDataPath;
		_o.TimeSchedulePath = TimeSchedulePath;
		_o.AiBehaviorTreePath = AiBehaviorTreePath;
		_o.RecallDataConfigPath = RecallDataConfigPath;
		_o.CombatOperationCaptureDir = CombatOperationCaptureDir;
		_o.RecallEntityConfigPath = RecallEntityConfigPath;
		_o.DarkTideSpotPlanDir = DarkTideSpotPlanDir;
		_o.DarkTideSpotPlanPath = DarkTideSpotPlanPath;
	}

	public static Offset<IGlobalConfig> Pack(FlatBufferBuilder builder, IGlobalConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_0352: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0374: Unknown result type (might be due to invalid IL or missing references)
		//IL_037a: Unknown result type (might be due to invalid IL or missing references)
		//IL_036b: Unknown result type (might be due to invalid IL or missing references)
		//IL_037c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0396: Unknown result type (might be due to invalid IL or missing references)
		//IL_039c: Unknown result type (might be due to invalid IL or missing references)
		//IL_038d: Unknown result type (might be due to invalid IL or missing references)
		//IL_039e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03be: Unknown result type (might be due to invalid IL or missing references)
		//IL_03af: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0402: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0404: Unknown result type (might be due to invalid IL or missing references)
		//IL_041e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0424: Unknown result type (might be due to invalid IL or missing references)
		//IL_0415: Unknown result type (might be due to invalid IL or missing references)
		//IL_0426: Unknown result type (might be due to invalid IL or missing references)
		//IL_0440: Unknown result type (might be due to invalid IL or missing references)
		//IL_0446: Unknown result type (might be due to invalid IL or missing references)
		//IL_0437: Unknown result type (might be due to invalid IL or missing references)
		//IL_0448: Unknown result type (might be due to invalid IL or missing references)
		//IL_0462: Unknown result type (might be due to invalid IL or missing references)
		//IL_0468: Unknown result type (might be due to invalid IL or missing references)
		//IL_0459: Unknown result type (might be due to invalid IL or missing references)
		//IL_046a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0484: Unknown result type (might be due to invalid IL or missing references)
		//IL_048a: Unknown result type (might be due to invalid IL or missing references)
		//IL_047b: Unknown result type (might be due to invalid IL or missing references)
		//IL_048c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_049d: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_050c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0512: Unknown result type (might be due to invalid IL or missing references)
		//IL_0503: Unknown result type (might be due to invalid IL or missing references)
		//IL_0514: Unknown result type (might be due to invalid IL or missing references)
		//IL_052e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0534: Unknown result type (might be due to invalid IL or missing references)
		//IL_0525: Unknown result type (might be due to invalid IL or missing references)
		//IL_0536: Unknown result type (might be due to invalid IL or missing references)
		//IL_0550: Unknown result type (might be due to invalid IL or missing references)
		//IL_0556: Unknown result type (might be due to invalid IL or missing references)
		//IL_0547: Unknown result type (might be due to invalid IL or missing references)
		//IL_0558: Unknown result type (might be due to invalid IL or missing references)
		//IL_0572: Unknown result type (might be due to invalid IL or missing references)
		//IL_0578: Unknown result type (might be due to invalid IL or missing references)
		//IL_0569: Unknown result type (might be due to invalid IL or missing references)
		//IL_057a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0594: Unknown result type (might be due to invalid IL or missing references)
		//IL_059a: Unknown result type (might be due to invalid IL or missing references)
		//IL_058b: Unknown result type (might be due to invalid IL or missing references)
		//IL_059c: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_05be: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05de: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0600: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0602: Unknown result type (might be due to invalid IL or missing references)
		//IL_061c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0622: Unknown result type (might be due to invalid IL or missing references)
		//IL_0613: Unknown result type (might be due to invalid IL or missing references)
		//IL_0624: Unknown result type (might be due to invalid IL or missing references)
		//IL_063e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0644: Unknown result type (might be due to invalid IL or missing references)
		//IL_0635: Unknown result type (might be due to invalid IL or missing references)
		//IL_0646: Unknown result type (might be due to invalid IL or missing references)
		//IL_0660: Unknown result type (might be due to invalid IL or missing references)
		//IL_0666: Unknown result type (might be due to invalid IL or missing references)
		//IL_0657: Unknown result type (might be due to invalid IL or missing references)
		//IL_0668: Unknown result type (might be due to invalid IL or missing references)
		//IL_0682: Unknown result type (might be due to invalid IL or missing references)
		//IL_0688: Unknown result type (might be due to invalid IL or missing references)
		//IL_0679: Unknown result type (might be due to invalid IL or missing references)
		//IL_068a: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_069b: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_06df: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_070a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0710: Unknown result type (might be due to invalid IL or missing references)
		//IL_0701: Unknown result type (might be due to invalid IL or missing references)
		//IL_0712: Unknown result type (might be due to invalid IL or missing references)
		//IL_072c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0732: Unknown result type (might be due to invalid IL or missing references)
		//IL_0723: Unknown result type (might be due to invalid IL or missing references)
		//IL_0734: Unknown result type (might be due to invalid IL or missing references)
		//IL_074e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0754: Unknown result type (might be due to invalid IL or missing references)
		//IL_0745: Unknown result type (might be due to invalid IL or missing references)
		//IL_0756: Unknown result type (might be due to invalid IL or missing references)
		//IL_0770: Unknown result type (might be due to invalid IL or missing references)
		//IL_0776: Unknown result type (might be due to invalid IL or missing references)
		//IL_0767: Unknown result type (might be due to invalid IL or missing references)
		//IL_0778: Unknown result type (might be due to invalid IL or missing references)
		//IL_0792: Unknown result type (might be due to invalid IL or missing references)
		//IL_0798: Unknown result type (might be due to invalid IL or missing references)
		//IL_0789: Unknown result type (might be due to invalid IL or missing references)
		//IL_079a: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_07bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_07de: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0800: Unknown result type (might be due to invalid IL or missing references)
		//IL_081a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0820: Unknown result type (might be due to invalid IL or missing references)
		//IL_0811: Unknown result type (might be due to invalid IL or missing references)
		//IL_0822: Unknown result type (might be due to invalid IL or missing references)
		//IL_083c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0842: Unknown result type (might be due to invalid IL or missing references)
		//IL_0833: Unknown result type (might be due to invalid IL or missing references)
		//IL_0844: Unknown result type (might be due to invalid IL or missing references)
		//IL_085e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0864: Unknown result type (might be due to invalid IL or missing references)
		//IL_0855: Unknown result type (might be due to invalid IL or missing references)
		//IL_0866: Unknown result type (might be due to invalid IL or missing references)
		//IL_0880: Unknown result type (might be due to invalid IL or missing references)
		//IL_0886: Unknown result type (might be due to invalid IL or missing references)
		//IL_0877: Unknown result type (might be due to invalid IL or missing references)
		//IL_0888: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0899: Unknown result type (might be due to invalid IL or missing references)
		//IL_08aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_08cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_08dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0908: Unknown result type (might be due to invalid IL or missing references)
		//IL_090e: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0910: Unknown result type (might be due to invalid IL or missing references)
		//IL_092a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0930: Unknown result type (might be due to invalid IL or missing references)
		//IL_0921: Unknown result type (might be due to invalid IL or missing references)
		//IL_0932: Unknown result type (might be due to invalid IL or missing references)
		//IL_094c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0952: Unknown result type (might be due to invalid IL or missing references)
		//IL_0943: Unknown result type (might be due to invalid IL or missing references)
		//IL_0954: Unknown result type (might be due to invalid IL or missing references)
		//IL_096e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0974: Unknown result type (might be due to invalid IL or missing references)
		//IL_0965: Unknown result type (might be due to invalid IL or missing references)
		//IL_0976: Unknown result type (might be due to invalid IL or missing references)
		//IL_0990: Unknown result type (might be due to invalid IL or missing references)
		//IL_0996: Unknown result type (might be due to invalid IL or missing references)
		//IL_0987: Unknown result type (might be due to invalid IL or missing references)
		//IL_0998: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_09da: Unknown result type (might be due to invalid IL or missing references)
		//IL_09cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_09dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_09fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_09fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a18: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a20: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a40: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a31: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a42: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a62: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a53: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a64: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a84: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a75: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a86: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a97: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0adb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b06: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0afd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b28: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b30: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b50: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b41: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b52: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b72: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b63: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b74: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b8e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b94: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b85: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b96: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bda: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bfa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0beb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bfc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c16: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c38: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c2f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c40: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c60: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c51: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c62: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c82: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c73: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c84: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ca4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c95: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ca6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cb7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d04: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cfb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d10: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d11: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d12: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d13: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d15: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d17: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d19: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d1b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d1d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d21: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d23: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d25: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d27: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d29: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d2b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d2f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d31: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d33: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d35: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d37: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d39: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d3d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d41: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d43: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d45: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d47: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d49: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d4d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d4f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d51: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d53: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d55: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d57: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d59: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d5b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d5f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d61: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d63: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d65: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d67: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d69: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d71: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d73: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d75: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d77: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d79: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d7d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d7f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d81: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d83: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d85: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d87: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d89: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d8b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d91: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d93: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d95: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d97: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d99: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d9d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0daf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dbb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dbd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dbf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dc1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dc3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dc5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dc7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dc9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dcb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dcd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dcf: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset actionConfigPathOffset = ((_o.ActionConfigPath == null) ? default(StringOffset) : builder.CreateString(_o.ActionConfigPath));
		StringOffset componentConfigPathOffset = ((_o.ComponentConfigPath == null) ? default(StringOffset) : builder.CreateString(_o.ComponentConfigPath));
		StringOffset entityConfigPathOffset = ((_o.EntityConfigPath == null) ? default(StringOffset) : builder.CreateString(_o.EntityConfigPath));
		StringOffset blueprintConfigPathOffset = ((_o.BlueprintConfigPath == null) ? default(StringOffset) : builder.CreateString(_o.BlueprintConfigPath));
		StringOffset levelsConfigPathOffset = ((_o.LevelsConfigPath == null) ? default(StringOffset) : builder.CreateString(_o.LevelsConfigPath));
		StringOffset subWpMapConfigPathOffset = ((_o.SubWpMapConfigPath == null) ? default(StringOffset) : builder.CreateString(_o.SubWpMapConfigPath));
		StringOffset levelsDirOffset = ((_o.LevelsDir == null) ? default(StringOffset) : builder.CreateString(_o.LevelsDir));
		StringOffset levelsDataDirOffset = ((_o.LevelsDataDir == null) ? default(StringOffset) : builder.CreateString(_o.LevelsDataDir));
		StringOffset templateDirOffset = ((_o.TemplateDir == null) ? default(StringOffset) : builder.CreateString(_o.TemplateDir));
		StringOffset templateConfigPathOffset = ((_o.TemplateConfigPath == null) ? default(StringOffset) : builder.CreateString(_o.TemplateConfigPath));
		StringOffset entityDataConfigPathOffset = ((_o.EntityDataConfigPath == null) ? default(StringOffset) : builder.CreateString(_o.EntityDataConfigPath));
		StringOffset typeScriptRootOffset = ((_o.TypeScriptRoot == null) ? default(StringOffset) : builder.CreateString(_o.TypeScriptRoot));
		StringOffset csvFileDirOffset = ((_o.CsvFileDir == null) ? default(StringOffset) : builder.CreateString(_o.CsvFileDir));
		StringOffset flowListDirOffset = ((_o.FlowListDir == null) ? default(StringOffset) : builder.CreateString(_o.FlowListDir));
		StringOffset questListDirOffset = ((_o.QuestListDir == null) ? default(StringOffset) : builder.CreateString(_o.QuestListDir));
		StringOffset questListExportDirOffset = ((_o.QuestListExportDir == null) ? default(StringOffset) : builder.CreateString(_o.QuestListExportDir));
		StringOffset entityStateConfigPathOffset = ((_o.EntityStateConfigPath == null) ? default(StringOffset) : builder.CreateString(_o.EntityStateConfigPath));
		StringOffset entityOwnerConfigPathOffset = ((_o.EntityOwnerConfigPath == null) ? default(StringOffset) : builder.CreateString(_o.EntityOwnerConfigPath));
		StringOffset childEntityOwnerConfigPathOffset = ((_o.ChildEntityOwnerConfigPath == null) ? default(StringOffset) : builder.CreateString(_o.ChildEntityOwnerConfigPath));
		StringOffset alwaysLoadEntityConfigPathOffset = ((_o.AlwaysLoadEntityConfigPath == null) ? default(StringOffset) : builder.CreateString(_o.AlwaysLoadEntityConfigPath));
		StringOffset levelPlayListDirOffset = ((_o.LevelPlayListDir == null) ? default(StringOffset) : builder.CreateString(_o.LevelPlayListDir));
		StringOffset levelPlayListExportDirOffset = ((_o.LevelPlayListExportDir == null) ? default(StringOffset) : builder.CreateString(_o.LevelPlayListExportDir));
		StringOffset dynamicLevelPlayListExportDirOffset = ((_o.DynamicLevelPlayListExportDir == null) ? default(StringOffset) : builder.CreateString(_o.DynamicLevelPlayListExportDir));
		StringOffset twoDimensionLevelListDirOffset = ((_o.TwoDimensionLevelListDir == null) ? default(StringOffset) : builder.CreateString(_o.TwoDimensionLevelListDir));
		StringOffset dangoBrawlObjectTemplateDirOffset = ((_o.DangoBrawlObjectTemplateDir == null) ? default(StringOffset) : builder.CreateString(_o.DangoBrawlObjectTemplateDir));
		StringOffset marbleLevelConfigPathOffset = ((_o.MarbleLevelConfigPath == null) ? default(StringOffset) : builder.CreateString(_o.MarbleLevelConfigPath));
		StringOffset dangoBrawlLevelConfigPathOffset = ((_o.DangoBrawlLevelConfigPath == null) ? default(StringOffset) : builder.CreateString(_o.DangoBrawlLevelConfigPath));
		StringOffset dangoBrawlObjectTemplateConfigPathOffset = ((_o.DangoBrawlObjectTemplateConfigPath == null) ? default(StringOffset) : builder.CreateString(_o.DangoBrawlObjectTemplateConfigPath));
		StringOffset functionalTestDirOffset = ((_o.FunctionalTestDir == null) ? default(StringOffset) : builder.CreateString(_o.FunctionalTestDir));
		StringOffset flowTemplateConfigPathOffset = ((_o.FlowTemplateConfigPath == null) ? default(StringOffset) : builder.CreateString(_o.FlowTemplateConfigPath));
		StringOffset flowTemplateCameraDirOffset = ((_o.FlowTemplateCameraDir == null) ? default(StringOffset) : builder.CreateString(_o.FlowTemplateCameraDir));
		StringOffset flowTemplateCameraConfigPathOffset = ((_o.FlowTemplateCameraConfigPath == null) ? default(StringOffset) : builder.CreateString(_o.FlowTemplateCameraConfigPath));
		StringOffset flowTemplateCameraConfgSourcePathOffset = ((_o.FlowTemplateCameraConfgSourcePath == null) ? default(StringOffset) : builder.CreateString(_o.FlowTemplateCameraConfgSourcePath));
		StringOffset globalVarConfigPathOffset = ((_o.GlobalVarConfigPath == null) ? default(StringOffset) : builder.CreateString(_o.GlobalVarConfigPath));
		StringOffset systemVarConfigPathOffset = ((_o.SystemVarConfigPath == null) ? default(StringOffset) : builder.CreateString(_o.SystemVarConfigPath));
		StringOffset vehicleRidingRolesConfigPathOffset = ((_o.VehicleRidingRolesConfigPath == null) ? default(StringOffset) : builder.CreateString(_o.VehicleRidingRolesConfigPath));
		StringOffset occupationConfigPathOffset = ((_o.OccupationConfigPath == null) ? default(StringOffset) : builder.CreateString(_o.OccupationConfigPath));
		StringOffset occupiedExportPathOffset = ((_o.OccupiedExportPath == null) ? default(StringOffset) : builder.CreateString(_o.OccupiedExportPath));
		StringOffset interactOptionConfigPathOffset = ((_o.InteractOptionConfigPath == null) ? default(StringOffset) : builder.CreateString(_o.InteractOptionConfigPath));
		StringOffset areaEntitiesPathOffset = ((_o.AreaEntitiesPath == null) ? default(StringOffset) : builder.CreateString(_o.AreaEntitiesPath));
		StringOffset btConfigPathOffset = ((_o.BtConfigPath == null) ? default(StringOffset) : builder.CreateString(_o.BtConfigPath));
		StringOffset montageConfigPathOffset = ((_o.MontageConfigPath == null) ? default(StringOffset) : builder.CreateString(_o.MontageConfigPath));
		StringOffset abpMontageConfigPathOffset = ((_o.AbpMontageConfigPath == null) ? default(StringOffset) : builder.CreateString(_o.AbpMontageConfigPath));
		StringOffset abpOverlayMontageConfigPathOffset = ((_o.AbpOverlayMontageConfigPath == null) ? default(StringOffset) : builder.CreateString(_o.AbpOverlayMontageConfigPath));
		StringOffset abpStateConfigPathOffset = ((_o.AbpStateConfigPath == null) ? default(StringOffset) : builder.CreateString(_o.AbpStateConfigPath));
		StringOffset faceExpressionConfigPathOffset = ((_o.FaceExpressionConfigPath == null) ? default(StringOffset) : builder.CreateString(_o.FaceExpressionConfigPath));
		StringOffset aoiGroupPathOffset = ((_o.AoiGroupPath == null) ? default(StringOffset) : builder.CreateString(_o.AoiGroupPath));
		StringOffset entityPerformanceDataPathOffset = ((_o.EntityPerformanceDataPath == null) ? default(StringOffset) : builder.CreateString(_o.EntityPerformanceDataPath));
		StringOffset actorRefConfigPathOffset = ((_o.ActorRefConfigPath == null) ? default(StringOffset) : builder.CreateString(_o.ActorRefConfigPath));
		StringOffset aoiDefineDataPathOffset = ((_o.AoiDefineDataPath == null) ? default(StringOffset) : builder.CreateString(_o.AoiDefineDataPath));
		StringOffset prefabDirOffset = ((_o.PrefabDir == null) ? default(StringOffset) : builder.CreateString(_o.PrefabDir));
		StringOffset bundleDirOffset = ((_o.BundleDir == null) ? default(StringOffset) : builder.CreateString(_o.BundleDir));
		StringOffset prefabConfigPathOffset = ((_o.PrefabConfigPath == null) ? default(StringOffset) : builder.CreateString(_o.PrefabConfigPath));
		StringOffset editorStartConfigOffset = ((_o.EditorStartConfig == null) ? default(StringOffset) : builder.CreateString(_o.EditorStartConfig));
		StringOffset bubbleConfigPathOffset = ((_o.BubbleConfigPath == null) ? default(StringOffset) : builder.CreateString(_o.BubbleConfigPath));
		StringOffset levelEntityVoxelPathOffset = ((_o.LevelEntityVoxelPath == null) ? default(StringOffset) : builder.CreateString(_o.LevelEntityVoxelPath));
		StringOffset tidTextTempPathOffset = ((_o.TidTextTempPath == null) ? default(StringOffset) : builder.CreateString(_o.TidTextTempPath));
		StringOffset audioStatePathOffset = ((_o.AudioStatePath == null) ? default(StringOffset) : builder.CreateString(_o.AudioStatePath));
		StringOffset plotHandBookPathOffset = ((_o.PlotHandBookPath == null) ? default(StringOffset) : builder.CreateString(_o.PlotHandBookPath));
		StringOffset plotPositionPathOffset = ((_o.PlotPositionPath == null) ? default(StringOffset) : builder.CreateString(_o.PlotPositionPath));
		StringOffset textLibraryDirOffset = ((_o.TextLibraryDir == null) ? default(StringOffset) : builder.CreateString(_o.TextLibraryDir));
		StringOffset enrichmentAreaOffset = ((_o.EnrichmentArea == null) ? default(StringOffset) : builder.CreateString(_o.EnrichmentArea));
		StringOffset markedErrorCsvPathOffset = ((_o.MarkedErrorCsvPath == null) ? default(StringOffset) : builder.CreateString(_o.MarkedErrorCsvPath));
		StringOffset brokenRockConfigOffset = ((_o.BrokenRockConfig == null) ? default(StringOffset) : builder.CreateString(_o.BrokenRockConfig));
		StringOffset gridItemShapeConfigPathOffset = ((_o.GridItemShapeConfigPath == null) ? default(StringOffset) : builder.CreateString(_o.GridItemShapeConfigPath));
		StringOffset fishingRouletteConfigOffset = ((_o.FishingRouletteConfig == null) ? default(StringOffset) : builder.CreateString(_o.FishingRouletteConfig));
		StringOffset areaQuestTrackingOffset = ((_o.AreaQuestTracking == null) ? default(StringOffset) : builder.CreateString(_o.AreaQuestTracking));
		StringOffset offlineComponentExportPathOffset = ((_o.OfflineComponentExportPath == null) ? default(StringOffset) : builder.CreateString(_o.OfflineComponentExportPath));
		StringOffset summonGongduolaConfigExportPathOffset = ((_o.SummonGongduolaConfigExportPath == null) ? default(StringOffset) : builder.CreateString(_o.SummonGongduolaConfigExportPath));
		StringOffset hideGroupFixConfigPathOffset = ((_o.HideGroupFixConfigPath == null) ? default(StringOffset) : builder.CreateString(_o.HideGroupFixConfigPath));
		StringOffset entityFixProcessorPathOffset = ((_o.EntityFixProcessorPath == null) ? default(StringOffset) : builder.CreateString(_o.EntityFixProcessorPath));
		StringOffset gravityAbnormalEntityListPathOffset = ((_o.GravityAbnormalEntityListPath == null) ? default(StringOffset) : builder.CreateString(_o.GravityAbnormalEntityListPath));
		StringOffset actorRefComponentsConfigPathOffset = ((_o.ActorRefComponentsConfigPath == null) ? default(StringOffset) : builder.CreateString(_o.ActorRefComponentsConfigPath));
		StringOffset seqRefComponentsConfigPathOffset = ((_o.SeqRefComponentsConfigPath == null) ? default(StringOffset) : builder.CreateString(_o.SeqRefComponentsConfigPath));
		StringOffset questRefMp4PathOffset = ((_o.QuestRefMp4Path == null) ? default(StringOffset) : builder.CreateString(_o.QuestRefMp4Path));
		StringOffset behaviorTreeFragmentDirOffset = ((_o.BehaviorTreeFragmentDir == null) ? default(StringOffset) : builder.CreateString(_o.BehaviorTreeFragmentDir));
		StringOffset commonBtDirOffset = ((_o.CommonBtDir == null) ? default(StringOffset) : builder.CreateString(_o.CommonBtDir));
		StringOffset commonBtExportDirOffset = ((_o.CommonBtExportDir == null) ? default(StringOffset) : builder.CreateString(_o.CommonBtExportDir));
		StringOffset levelBuildingGridsOffset = ((_o.LevelBuildingGrids == null) ? default(StringOffset) : builder.CreateString(_o.LevelBuildingGrids));
		StringOffset globalFixConfigPathOffset = ((_o.GlobalFixConfigPath == null) ? default(StringOffset) : builder.CreateString(_o.GlobalFixConfigPath));
		StringOffset areaFunctionConfigPathOffset = ((_o.AreaFunctionConfigPath == null) ? default(StringOffset) : builder.CreateString(_o.AreaFunctionConfigPath));
		StringOffset dynamicSpawnMonsterRandomPoolConfigPathOffset = ((_o.DynamicSpawnMonsterRandomPoolConfigPath == null) ? default(StringOffset) : builder.CreateString(_o.DynamicSpawnMonsterRandomPoolConfigPath));
		StringOffset entityCustomPrimitiveDataOffset = ((_o.EntityCustomPrimitiveData == null) ? default(StringOffset) : builder.CreateString(_o.EntityCustomPrimitiveData));
		StringOffset animalStandbyTagPathOffset = ((_o.AnimalStandbyTagPath == null) ? default(StringOffset) : builder.CreateString(_o.AnimalStandbyTagPath));
		StringOffset ansPerformDataPathOffset = ((_o.AnsPerformDataPath == null) ? default(StringOffset) : builder.CreateString(_o.AnsPerformDataPath));
		StringOffset roadZonePathOffset = ((_o.RoadZonePath == null) ? default(StringOffset) : builder.CreateString(_o.RoadZonePath));
		StringOffset ultraLeaveRadiusLevelPlayPathOffset = ((_o.UltraLeaveRadiusLevelPlayPath == null) ? default(StringOffset) : builder.CreateString(_o.UltraLeaveRadiusLevelPlayPath));
		StringOffset areaTeleportPathOffset = ((_o.AreaTeleportPath == null) ? default(StringOffset) : builder.CreateString(_o.AreaTeleportPath));
		StringOffset seqAreaPathOffset = ((_o.SeqAreaPath == null) ? default(StringOffset) : builder.CreateString(_o.SeqAreaPath));
		StringOffset dungeonAreaOwnerDataPathOffset = ((_o.DungeonAreaOwnerDataPath == null) ? default(StringOffset) : builder.CreateString(_o.DungeonAreaOwnerDataPath));
		StringOffset dungeonAreaReachableDataPathOffset = ((_o.DungeonAreaReachableDataPath == null) ? default(StringOffset) : builder.CreateString(_o.DungeonAreaReachableDataPath));
		StringOffset timeSchedulePathOffset = ((_o.TimeSchedulePath == null) ? default(StringOffset) : builder.CreateString(_o.TimeSchedulePath));
		StringOffset aiBehaviorTreePathOffset = ((_o.AiBehaviorTreePath == null) ? default(StringOffset) : builder.CreateString(_o.AiBehaviorTreePath));
		StringOffset recallDataConfigPathOffset = ((_o.RecallDataConfigPath == null) ? default(StringOffset) : builder.CreateString(_o.RecallDataConfigPath));
		StringOffset combatOperationCaptureDirOffset = ((_o.CombatOperationCaptureDir == null) ? default(StringOffset) : builder.CreateString(_o.CombatOperationCaptureDir));
		StringOffset recallEntityConfigPathOffset = ((_o.RecallEntityConfigPath == null) ? default(StringOffset) : builder.CreateString(_o.RecallEntityConfigPath));
		StringOffset darkTideSpotPlanDirOffset = ((_o.DarkTideSpotPlanDir == null) ? default(StringOffset) : builder.CreateString(_o.DarkTideSpotPlanDir));
		StringOffset darkTideSpotPlanPathOffset = ((_o.DarkTideSpotPlanPath == null) ? default(StringOffset) : builder.CreateString(_o.DarkTideSpotPlanPath));
		return CreateIGlobalConfig(builder, actionConfigPathOffset, componentConfigPathOffset, entityConfigPathOffset, blueprintConfigPathOffset, levelsConfigPathOffset, subWpMapConfigPathOffset, levelsDirOffset, levelsDataDirOffset, templateDirOffset, templateConfigPathOffset, entityDataConfigPathOffset, typeScriptRootOffset, csvFileDirOffset, flowListDirOffset, questListDirOffset, questListExportDirOffset, entityStateConfigPathOffset, entityOwnerConfigPathOffset, childEntityOwnerConfigPathOffset, alwaysLoadEntityConfigPathOffset, levelPlayListDirOffset, levelPlayListExportDirOffset, dynamicLevelPlayListExportDirOffset, twoDimensionLevelListDirOffset, dangoBrawlObjectTemplateDirOffset, marbleLevelConfigPathOffset, dangoBrawlLevelConfigPathOffset, dangoBrawlObjectTemplateConfigPathOffset, functionalTestDirOffset, flowTemplateConfigPathOffset, flowTemplateCameraDirOffset, flowTemplateCameraConfigPathOffset, flowTemplateCameraConfgSourcePathOffset, globalVarConfigPathOffset, systemVarConfigPathOffset, vehicleRidingRolesConfigPathOffset, occupationConfigPathOffset, occupiedExportPathOffset, interactOptionConfigPathOffset, areaEntitiesPathOffset, btConfigPathOffset, montageConfigPathOffset, abpMontageConfigPathOffset, abpOverlayMontageConfigPathOffset, abpStateConfigPathOffset, faceExpressionConfigPathOffset, aoiGroupPathOffset, entityPerformanceDataPathOffset, actorRefConfigPathOffset, aoiDefineDataPathOffset, prefabDirOffset, bundleDirOffset, prefabConfigPathOffset, editorStartConfigOffset, bubbleConfigPathOffset, levelEntityVoxelPathOffset, tidTextTempPathOffset, audioStatePathOffset, plotHandBookPathOffset, plotPositionPathOffset, textLibraryDirOffset, enrichmentAreaOffset, markedErrorCsvPathOffset, brokenRockConfigOffset, gridItemShapeConfigPathOffset, fishingRouletteConfigOffset, areaQuestTrackingOffset, offlineComponentExportPathOffset, summonGongduolaConfigExportPathOffset, hideGroupFixConfigPathOffset, entityFixProcessorPathOffset, gravityAbnormalEntityListPathOffset, actorRefComponentsConfigPathOffset, seqRefComponentsConfigPathOffset, questRefMp4PathOffset, behaviorTreeFragmentDirOffset, commonBtDirOffset, commonBtExportDirOffset, levelBuildingGridsOffset, globalFixConfigPathOffset, areaFunctionConfigPathOffset, dynamicSpawnMonsterRandomPoolConfigPathOffset, entityCustomPrimitiveDataOffset, animalStandbyTagPathOffset, ansPerformDataPathOffset, roadZonePathOffset, ultraLeaveRadiusLevelPlayPathOffset, areaTeleportPathOffset, seqAreaPathOffset, dungeonAreaOwnerDataPathOffset, dungeonAreaReachableDataPathOffset, timeSchedulePathOffset, aiBehaviorTreePathOffset, recallDataConfigPathOffset, combatOperationCaptureDirOffset, recallEntityConfigPathOffset, darkTideSpotPlanDirOffset, darkTideSpotPlanPathOffset);
	}
}
