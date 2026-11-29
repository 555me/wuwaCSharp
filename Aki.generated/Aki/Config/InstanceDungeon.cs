using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Linq;
using Google.FlatBuffers;

namespace Aki.Config;

public struct InstanceDungeon : IFlatbufferObject
{
	private Table __p;

	private FrozenDictionary<int, int>? RecommendLevelCache;

	private FrozenDictionary<int, int>? RenderSettingsCache;

	private FrozenDictionary<int, string>? SubTitleCache;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Id
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int MapConfigId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string MapName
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

	public int InstType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int InstSubType
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int WorldDungeonSubType
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public InstOnlineType OnlineType
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return InstOnlineType.Single;
			}
			return (InstOnlineType)__p.bb.GetSbyte(num + __p.bb_pos);
		}
	}

	public bool EnableMulti
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int CustomTypesLength
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int EntityLevelIdsLength
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int MiniMapId
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int SubLevelsLength
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int FightFormationId
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 2;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int RoleTypeListLength
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int TrialRoleInfoLength
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int TrialRoleFormation
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ReviveId
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int BornPositionLength
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int BornRotationLength
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int RecoverWorldLocationLength
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ExitDungeonConfirmIdLength
	{
		get
		{
			int num = __p.__offset(44);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int EntranceEntitiesLength
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ExitEntitiesLength
	{
		get
		{
			int num = __p.__offset(48);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string DungeonDesc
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

	public int Title
	{
		get
		{
			int num = __p.__offset(52);
			if (num == 0)
			{
				return 999;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string BannerPath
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

	public int MonsterPreviewLength
	{
		get
		{
			int num = __p.__offset(56);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string MonsterTips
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

	public int FirstRewardId
	{
		get
		{
			int num = __p.__offset(60);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int RewardId
	{
		get
		{
			int num = __p.__offset(62);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int RepeatRewardId
	{
		get
		{
			int num = __p.__offset(64);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ExchangeRewardId
	{
		get
		{
			int num = __p.__offset(66);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int DropVisionLimit
	{
		get
		{
			int num = __p.__offset(68);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int SharedTreasureGroupLength
	{
		get
		{
			int num = __p.__offset(70);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int EnterControlId
	{
		get
		{
			int num = __p.__offset(72);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int EnterConditionLength
	{
		get
		{
			int num = __p.__offset(74);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string EnterConditionText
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

	public string DifficultyIcon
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

	public int EntityLevel
	{
		get
		{
			int num = __p.__offset(80);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int CurveId
	{
		get
		{
			int num = __p.__offset(82);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int RecommendLevelLength
	{
		get
		{
			int num = __p.__offset(84);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int RecommendRoleLength
	{
		get
		{
			int num = __p.__offset(86);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int RecommendRoleBottomLength
	{
		get
		{
			int num = __p.__offset(88);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int RecommendElementLength
	{
		get
		{
			int num = __p.__offset(90);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ShareAttri
	{
		get
		{
			int num = __p.__offset(92);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int FightInfoDtTypeLength
	{
		get
		{
			int num = __p.__offset(94);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int SaveDays
	{
		get
		{
			int num = __p.__offset(96);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int LimitViewNameLength
	{
		get
		{
			int num = __p.__offset(98);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int FuncLimitLength
	{
		get
		{
			int num = __p.__offset(100);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int CanUseItem
	{
		get
		{
			int num = __p.__offset(102);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int GameplayMode
	{
		get
		{
			int num = __p.__offset(104);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int GuideType
	{
		get
		{
			int num = __p.__offset(106);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int GuideValue
	{
		get
		{
			int num = __p.__offset(108);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int SettleButtonType
	{
		get
		{
			int num = __p.__offset(110);
			if (num == 0)
			{
				return 1;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int SubTitleLength
	{
		get
		{
			int num = __p.__offset(112);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ViewMapId
	{
		get
		{
			int num = __p.__offset(114);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int RenderSettingsLength
	{
		get
		{
			int num = __p.__offset(116);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool IsFogFullUnlock
	{
		get
		{
			int num = __p.__offset(118);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int MapMarkFilterRule
	{
		get
		{
			int num = __p.__offset(120);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int MapShowMode
	{
		get
		{
			int num = __p.__offset(122);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int DungeonMapTrackSwitch
	{
		get
		{
			int num = __p.__offset(124);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int RelatedQuestId
	{
		get
		{
			int num = __p.__offset(126);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int SubPackageId
	{
		get
		{
			int num = __p.__offset(128);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int SubPackageIdListLength
	{
		get
		{
			int num = __p.__offset(130);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool IsExitOnlineTeam
	{
		get
		{
			int num = __p.__offset(132);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int EnterBuff
	{
		get
		{
			int num = __p.__offset(134);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int TreasureChestStatTypesLength
	{
		get
		{
			int num = __p.__offset(136);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string SubInstanceTitle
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

	public int AutoLeaveTime
	{
		get
		{
			int num = __p.__offset(140);
			if (num == 0)
			{
				return 300;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int LimitTime
	{
		get
		{
			int num = __p.__offset(142);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int LeaveWaitTime
	{
		get
		{
			int num = __p.__offset(144);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string FailTips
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

	public bool VerifyCreatureGen
	{
		get
		{
			int num = __p.__offset(148);
			if (num == 0)
			{
				return true;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int DifficultyLevelLength
	{
		get
		{
			int num = __p.__offset(150);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int DifficultyDescLength
	{
		get
		{
			int num = __p.__offset(152);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int DropLength
	{
		get
		{
			int num = __p.__offset(154);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int EnterCount
	{
		get
		{
			int num = __p.__offset(156);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int EnterConditionGroup
	{
		get
		{
			int num = __p.__offset(158);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string IconTagPath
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

	public bool CanRechallenge
	{
		get
		{
			int num = __p.__offset(162);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static InstanceDungeon GetRootAsInstanceDungeon(ByteBuffer _bb)
	{
		return GetRootAsInstanceDungeon(_bb, default);
	}

	public static InstanceDungeon GetRootAsInstanceDungeon(ByteBuffer _bb, InstanceDungeon obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public InstanceDungeon __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetMapNameBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetMapNameArray()
	{
		return __p.__vector_as_array<byte>(8) ?? Array.Empty<byte>();
	}

	public int CustomTypes(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetCustomTypesBytes()
	{
		return __p.__vector_as_span<int>(20, 4);
	}

	public int[] GetCustomTypesArray()
	{
		return __p.__vector_as_array<int>(20) ?? Array.Empty<int>();
	}

	public int EntityLevelIds(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetEntityLevelIdsBytes()
	{
		return __p.__vector_as_span<int>(22, 4);
	}

	public int[] GetEntityLevelIdsArray()
	{
		return __p.__vector_as_array<int>(22) ?? Array.Empty<int>();
	}

	public string SubLevels(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public int RoleTypeList(int j)
	{
		int num = __p.__offset(30);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRoleTypeListBytes()
	{
		return __p.__vector_as_span<int>(30, 4);
	}

	public int[] GetRoleTypeListArray()
	{
		return __p.__vector_as_array<int>(30) ?? Array.Empty<int>();
	}

	public int TrialRoleInfo(int j)
	{
		int num = __p.__offset(32);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetTrialRoleInfoBytes()
	{
		return __p.__vector_as_span<int>(32, 4);
	}

	public int[] GetTrialRoleInfoArray()
	{
		return __p.__vector_as_array<int>(32) ?? Array.Empty<int>();
	}

	public int BornPosition(int j)
	{
		int num = __p.__offset(38);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetBornPositionBytes()
	{
		return __p.__vector_as_span<int>(38, 4);
	}

	public int[] GetBornPositionArray()
	{
		return __p.__vector_as_array<int>(38) ?? Array.Empty<int>();
	}

	public int BornRotation(int j)
	{
		int num = __p.__offset(40);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetBornRotationBytes()
	{
		return __p.__vector_as_span<int>(40, 4);
	}

	public int[] GetBornRotationArray()
	{
		return __p.__vector_as_array<int>(40) ?? Array.Empty<int>();
	}

	public int RecoverWorldLocation(int j)
	{
		int num = __p.__offset(42);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRecoverWorldLocationBytes()
	{
		return __p.__vector_as_span<int>(42, 4);
	}

	public int[] GetRecoverWorldLocationArray()
	{
		return __p.__vector_as_array<int>(42) ?? Array.Empty<int>();
	}

	public int ExitDungeonConfirmId(int j)
	{
		int num = __p.__offset(44);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetExitDungeonConfirmIdBytes()
	{
		return __p.__vector_as_span<int>(44, 4);
	}

	public int[] GetExitDungeonConfirmIdArray()
	{
		return __p.__vector_as_array<int>(44) ?? Array.Empty<int>();
	}

	public DungeonEntrance? EntranceEntities(int j)
	{
		int num = __p.__offset(46);
		if (num == 0)
		{
			return null;
		}
		return default(DungeonEntrance).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int ExitEntities(int j)
	{
		int num = __p.__offset(48);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetExitEntitiesBytes()
	{
		return __p.__vector_as_span<int>(48, 4);
	}

	public int[] GetExitEntitiesArray()
	{
		return __p.__vector_as_array<int>(48) ?? Array.Empty<int>();
	}

	public Span<byte> GetDungeonDescBytes()
	{
		return __p.__vector_as_span<byte>(50, 1);
	}

	public byte[] GetDungeonDescArray()
	{
		return __p.__vector_as_array<byte>(50) ?? Array.Empty<byte>();
	}

	public Span<byte> GetBannerPathBytes()
	{
		return __p.__vector_as_span<byte>(54, 1);
	}

	public byte[] GetBannerPathArray()
	{
		return __p.__vector_as_array<byte>(54) ?? Array.Empty<byte>();
	}

	public int MonsterPreview(int j)
	{
		int num = __p.__offset(56);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetMonsterPreviewBytes()
	{
		return __p.__vector_as_span<int>(56, 4);
	}

	public int[] GetMonsterPreviewArray()
	{
		return __p.__vector_as_array<int>(56) ?? Array.Empty<int>();
	}

	public Span<byte> GetMonsterTipsBytes()
	{
		return __p.__vector_as_span<byte>(58, 1);
	}

	public byte[] GetMonsterTipsArray()
	{
		return __p.__vector_as_array<byte>(58) ?? Array.Empty<byte>();
	}

	public int SharedTreasureGroup(int j)
	{
		int num = __p.__offset(70);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetSharedTreasureGroupBytes()
	{
		return __p.__vector_as_span<int>(70, 4);
	}

	public int[] GetSharedTreasureGroupArray()
	{
		return __p.__vector_as_array<int>(70) ?? Array.Empty<int>();
	}

	public int EnterCondition(int j)
	{
		int num = __p.__offset(74);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetEnterConditionBytes()
	{
		return __p.__vector_as_span<int>(74, 4);
	}

	public int[] GetEnterConditionArray()
	{
		return __p.__vector_as_array<int>(74) ?? Array.Empty<int>();
	}

	public Span<byte> GetEnterConditionTextBytes()
	{
		return __p.__vector_as_span<byte>(76, 1);
	}

	public byte[] GetEnterConditionTextArray()
	{
		return __p.__vector_as_array<byte>(76) ?? Array.Empty<byte>();
	}

	public Span<byte> GetDifficultyIconBytes()
	{
		return __p.__vector_as_span<byte>(78, 1);
	}

	public byte[] GetDifficultyIconArray()
	{
		return __p.__vector_as_array<byte>(78) ?? Array.Empty<byte>();
	}

	public DicIntInt? RecommendLevel(int j)
	{
		int num = __p.__offset(84);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int RecommendRole(int j)
	{
		int num = __p.__offset(86);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRecommendRoleBytes()
	{
		return __p.__vector_as_span<int>(86, 4);
	}

	public int[] GetRecommendRoleArray()
	{
		return __p.__vector_as_array<int>(86) ?? Array.Empty<int>();
	}

	public int RecommendRoleBottom(int j)
	{
		int num = __p.__offset(88);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRecommendRoleBottomBytes()
	{
		return __p.__vector_as_span<int>(88, 4);
	}

	public int[] GetRecommendRoleBottomArray()
	{
		return __p.__vector_as_array<int>(88) ?? Array.Empty<int>();
	}

	public int RecommendElement(int j)
	{
		int num = __p.__offset(90);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRecommendElementBytes()
	{
		return __p.__vector_as_span<int>(90, 4);
	}

	public int[] GetRecommendElementArray()
	{
		return __p.__vector_as_array<int>(90) ?? Array.Empty<int>();
	}

	public int FightInfoDtType(int j)
	{
		int num = __p.__offset(94);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetFightInfoDtTypeBytes()
	{
		return __p.__vector_as_span<int>(94, 4);
	}

	public int[] GetFightInfoDtTypeArray()
	{
		return __p.__vector_as_array<int>(94) ?? Array.Empty<int>();
	}

	public string LimitViewName(int j)
	{
		int num = __p.__offset(98);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public int FuncLimit(int j)
	{
		int num = __p.__offset(100);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetFuncLimitBytes()
	{
		return __p.__vector_as_span<int>(100, 4);
	}

	public int[] GetFuncLimitArray()
	{
		return __p.__vector_as_array<int>(100) ?? Array.Empty<int>();
	}

	public DicIntString? SubTitle(int j)
	{
		int num = __p.__offset(112);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntString).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public DicIntInt? RenderSettings(int j)
	{
		int num = __p.__offset(116);
		if (num == 0)
		{
			return null;
		}
		return default(DicIntInt).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int SubPackageIdList(int j)
	{
		int num = __p.__offset(130);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetSubPackageIdListBytes()
	{
		return __p.__vector_as_span<int>(130, 4);
	}

	public int[] GetSubPackageIdListArray()
	{
		return __p.__vector_as_array<int>(130) ?? Array.Empty<int>();
	}

	public int TreasureChestStatTypes(int j)
	{
		int num = __p.__offset(136);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetTreasureChestStatTypesBytes()
	{
		return __p.__vector_as_span<int>(136, 4);
	}

	public int[] GetTreasureChestStatTypesArray()
	{
		return __p.__vector_as_array<int>(136) ?? Array.Empty<int>();
	}

	public Span<byte> GetSubInstanceTitleBytes()
	{
		return __p.__vector_as_span<byte>(138, 1);
	}

	public byte[] GetSubInstanceTitleArray()
	{
		return __p.__vector_as_array<byte>(138) ?? Array.Empty<byte>();
	}

	public Span<byte> GetFailTipsBytes()
	{
		return __p.__vector_as_span<byte>(146, 1);
	}

	public byte[] GetFailTipsArray()
	{
		return __p.__vector_as_array<byte>(146) ?? Array.Empty<byte>();
	}

	public int DifficultyLevel(int j)
	{
		int num = __p.__offset(150);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetDifficultyLevelBytes()
	{
		return __p.__vector_as_span<int>(150, 4);
	}

	public int[] GetDifficultyLevelArray()
	{
		return __p.__vector_as_array<int>(150) ?? Array.Empty<int>();
	}

	public string DifficultyDesc(int j)
	{
		int num = __p.__offset(152);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public int Drop(int j)
	{
		int num = __p.__offset(154);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetDropBytes()
	{
		return __p.__vector_as_span<int>(154, 4);
	}

	public int[] GetDropArray()
	{
		return __p.__vector_as_array<int>(154) ?? Array.Empty<int>();
	}

	public Span<byte> GetIconTagPathBytes()
	{
		return __p.__vector_as_span<byte>(160, 1);
	}

	public byte[] GetIconTagPathArray()
	{
		return __p.__vector_as_array<byte>(160) ?? Array.Empty<byte>();
	}

	public int[] BornPosition()
	{
		return GetBornPositionArray();
	}

	public IEnumerable<int> BornPositionIter()
	{
		int length = BornPositionLength;
		for (int i = 0; i < length; i++)
		{
			yield return BornPosition(i);
		}
	}

	public int[] BornRotation()
	{
		return GetBornRotationArray();
	}

	public IEnumerable<int> BornRotationIter()
	{
		int length = BornRotationLength;
		for (int i = 0; i < length; i++)
		{
			yield return BornRotation(i);
		}
	}

	public int[] CustomTypes()
	{
		return GetCustomTypesArray();
	}

	public IEnumerable<int> CustomTypesIter()
	{
		int length = CustomTypesLength;
		for (int i = 0; i < length; i++)
		{
			yield return CustomTypes(i);
		}
	}

	public string[] DifficultyDesc()
	{
		return DifficultyDescIter().ToArray();
	}

	public IEnumerable<string> DifficultyDescIter()
	{
		int length = DifficultyDescLength;
		for (int i = 0; i < length; i++)
		{
			string text = DifficultyDesc(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] DifficultyLevel()
	{
		return GetDifficultyLevelArray();
	}

	public IEnumerable<int> DifficultyLevelIter()
	{
		int length = DifficultyLevelLength;
		for (int i = 0; i < length; i++)
		{
			yield return DifficultyLevel(i);
		}
	}

	public int[] Drop()
	{
		return GetDropArray();
	}

	public IEnumerable<int> DropIter()
	{
		int length = DropLength;
		for (int i = 0; i < length; i++)
		{
			yield return Drop(i);
		}
	}

	public int[] EnterCondition()
	{
		return GetEnterConditionArray();
	}

	public IEnumerable<int> EnterConditionIter()
	{
		int length = EnterConditionLength;
		for (int i = 0; i < length; i++)
		{
			yield return EnterCondition(i);
		}
	}

	public int[] EntityLevelIds()
	{
		return GetEntityLevelIdsArray();
	}

	public IEnumerable<int> EntityLevelIdsIter()
	{
		int length = EntityLevelIdsLength;
		for (int i = 0; i < length; i++)
		{
			yield return EntityLevelIds(i);
		}
	}

	public DungeonEntrance[] EntranceEntities()
	{
		return EntranceEntitiesIter().ToArray();
	}

	public IEnumerable<DungeonEntrance> EntranceEntitiesIter()
	{
		int length = EntranceEntitiesLength;
		for (int i = 0; i < length; i++)
		{
			DungeonEntrance? dungeonEntrance = EntranceEntities(i);
			if (dungeonEntrance.HasValue)
			{
				yield return dungeonEntrance.Value;
			}
		}
	}

	public int[] ExitDungeonConfirmId()
	{
		return GetExitDungeonConfirmIdArray();
	}

	public IEnumerable<int> ExitDungeonConfirmIdIter()
	{
		int length = ExitDungeonConfirmIdLength;
		for (int i = 0; i < length; i++)
		{
			yield return ExitDungeonConfirmId(i);
		}
	}

	public int[] ExitEntities()
	{
		return GetExitEntitiesArray();
	}

	public IEnumerable<int> ExitEntitiesIter()
	{
		int length = ExitEntitiesLength;
		for (int i = 0; i < length; i++)
		{
			yield return ExitEntities(i);
		}
	}

	public int[] FightInfoDtType()
	{
		return GetFightInfoDtTypeArray();
	}

	public IEnumerable<int> FightInfoDtTypeIter()
	{
		int length = FightInfoDtTypeLength;
		for (int i = 0; i < length; i++)
		{
			yield return FightInfoDtType(i);
		}
	}

	public int[] FuncLimit()
	{
		return GetFuncLimitArray();
	}

	public IEnumerable<int> FuncLimitIter()
	{
		int length = FuncLimitLength;
		for (int i = 0; i < length; i++)
		{
			yield return FuncLimit(i);
		}
	}

	public string[] LimitViewName()
	{
		return LimitViewNameIter().ToArray();
	}

	public IEnumerable<string> LimitViewNameIter()
	{
		int length = LimitViewNameLength;
		for (int i = 0; i < length; i++)
		{
			string text = LimitViewName(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] MonsterPreview()
	{
		return GetMonsterPreviewArray();
	}

	public IEnumerable<int> MonsterPreviewIter()
	{
		int length = MonsterPreviewLength;
		for (int i = 0; i < length; i++)
		{
			yield return MonsterPreview(i);
		}
	}

	public int[] RecommendElement()
	{
		return GetRecommendElementArray();
	}

	public IEnumerable<int> RecommendElementIter()
	{
		int length = RecommendElementLength;
		for (int i = 0; i < length; i++)
		{
			yield return RecommendElement(i);
		}
	}

	public Dictionary<int, int> RecommendLevel()
	{
		return RecommendLevelIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> RecommendLevelIter()
	{
		int length = RecommendLevelLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = RecommendLevel(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int[] RecommendRole()
	{
		return GetRecommendRoleArray();
	}

	public IEnumerable<int> RecommendRoleIter()
	{
		int length = RecommendRoleLength;
		for (int i = 0; i < length; i++)
		{
			yield return RecommendRole(i);
		}
	}

	public int[] RecommendRoleBottom()
	{
		return GetRecommendRoleBottomArray();
	}

	public IEnumerable<int> RecommendRoleBottomIter()
	{
		int length = RecommendRoleBottomLength;
		for (int i = 0; i < length; i++)
		{
			yield return RecommendRoleBottom(i);
		}
	}

	public int[] RecoverWorldLocation()
	{
		return GetRecoverWorldLocationArray();
	}

	public IEnumerable<int> RecoverWorldLocationIter()
	{
		int length = RecoverWorldLocationLength;
		for (int i = 0; i < length; i++)
		{
			yield return RecoverWorldLocation(i);
		}
	}

	public Dictionary<int, int> RenderSettings()
	{
		return RenderSettingsIter().ToDictionary((DicIntInt element) => element.Key, (DicIntInt element) => element.Value);
	}

	public IEnumerable<DicIntInt> RenderSettingsIter()
	{
		int length = RenderSettingsLength;
		for (int i = 0; i < length; i++)
		{
			DicIntInt? dicIntInt = RenderSettings(i);
			if (dicIntInt.HasValue)
			{
				yield return dicIntInt.Value;
			}
		}
	}

	public int[] RoleTypeList()
	{
		return GetRoleTypeListArray();
	}

	public IEnumerable<int> RoleTypeListIter()
	{
		int length = RoleTypeListLength;
		for (int i = 0; i < length; i++)
		{
			yield return RoleTypeList(i);
		}
	}

	public int[] SharedTreasureGroup()
	{
		return GetSharedTreasureGroupArray();
	}

	public IEnumerable<int> SharedTreasureGroupIter()
	{
		int length = SharedTreasureGroupLength;
		for (int i = 0; i < length; i++)
		{
			yield return SharedTreasureGroup(i);
		}
	}

	public string[] SubLevels()
	{
		return SubLevelsIter().ToArray();
	}

	public IEnumerable<string> SubLevelsIter()
	{
		int length = SubLevelsLength;
		for (int i = 0; i < length; i++)
		{
			string text = SubLevels(i);
			if (text != null)
			{
				yield return text;
			}
		}
	}

	public int[] SubPackageIdList()
	{
		return GetSubPackageIdListArray();
	}

	public IEnumerable<int> SubPackageIdListIter()
	{
		int length = SubPackageIdListLength;
		for (int i = 0; i < length; i++)
		{
			yield return SubPackageIdList(i);
		}
	}

	public Dictionary<int, string> SubTitle()
	{
		return SubTitleIter().ToDictionary((DicIntString element) => element.Key, (DicIntString element) => element.Value);
	}

	public IEnumerable<DicIntString> SubTitleIter()
	{
		int length = SubTitleLength;
		for (int i = 0; i < length; i++)
		{
			DicIntString? dicIntString = SubTitle(i);
			if (dicIntString.HasValue)
			{
				yield return dicIntString.Value;
			}
		}
	}

	public int[] TreasureChestStatTypes()
	{
		return GetTreasureChestStatTypesArray();
	}

	public IEnumerable<int> TreasureChestStatTypesIter()
	{
		int length = TreasureChestStatTypesLength;
		for (int i = 0; i < length; i++)
		{
			yield return TreasureChestStatTypes(i);
		}
	}

	public int[] TrialRoleInfo()
	{
		return GetTrialRoleInfoArray();
	}

	public IEnumerable<int> TrialRoleInfoIter()
	{
		int length = TrialRoleInfoLength;
		for (int i = 0; i < length; i++)
		{
			yield return TrialRoleInfo(i);
		}
	}

	public int? GetRecommendLevel(int key)
	{
		EnsureRecommendLevelCacheIfNeeded();
		if (!RecommendLevelCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public int? GetRenderSettings(int key)
	{
		EnsureRenderSettingsCacheIfNeeded();
		if (!RenderSettingsCache.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public string? GetSubTitle(int key)
	{
		EnsureSubTitleCacheIfNeeded();
		if (!SubTitleCache.TryGetValue(key, out string value))
		{
			return null;
		}
		return value;
	}

	private void EnsureRecommendLevelCacheIfNeeded()
	{
		if (RecommendLevelCache == null)
		{
			RecommendLevelCache = RecommendLevelIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureRenderSettingsCacheIfNeeded()
	{
		if (RenderSettingsCache == null)
		{
			RenderSettingsCache = RenderSettingsIter().ToFrozenDictionary((DicIntInt kvp) => kvp.Key, (DicIntInt kvp) => kvp.Value);
		}
	}

	private void EnsureSubTitleCacheIfNeeded()
	{
		if (SubTitleCache == null)
		{
			SubTitleCache = SubTitleIter().ToFrozenDictionary((DicIntString kvp) => kvp.Key, (DicIntString kvp) => kvp.Value);
		}
	}

	public FrozenDictionary<int, int> GetRecommendLevelFrozenDict()
	{
		EnsureRecommendLevelCacheIfNeeded();
		return RecommendLevelCache;
	}

	public FrozenDictionary<int, int> GetRenderSettingsFrozenDict()
	{
		EnsureRenderSettingsCacheIfNeeded();
		return RenderSettingsCache;
	}

	public FrozenDictionary<int, string> GetSubTitleFrozenDict()
	{
		EnsureSubTitleCacheIfNeeded();
		return SubTitleCache;
	}
}
