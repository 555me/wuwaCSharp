using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Common;
using Aki.UniverseEditor.Interface.Fbs.FixProcessor;
using Aki.UniverseEditor.Interface.Fbs.Quest;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct ILevelPlay : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string ObjType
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

	public int ChildrenLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ReferenceLength
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int WeakReferenceLength
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int Id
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

	public string Key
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

	public ELevelPlayType Type
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return ELevelPlayType.SilentArea;
			}
			return (ELevelPlayType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EDecisionBtType DecisionBtType
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return EDecisionBtType.Bvb;
			}
			return (EDecisionBtType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int PrefabId
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int BindSystemsLength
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

	public string TidName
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

	public int LevelId
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int PackId
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int InstanceId
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool IsOnlineStandalone
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int SpecifiedOnlineStandaloneParentUidsLength
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public ELevelPlayOnlineType OnlineType
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return ELevelPlayOnlineType.Local;
			}
			return (ELevelPlayOnlineType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string InternalDest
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

	public int LevelAdditiveId
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int LevelAiTeamLevelId
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public ILevelPlayZaxis? LevelPlayZaxis
	{
		get
		{
			int num = __p.__offset(44);
			if (num == 0)
			{
				return null;
			}
			return default(ILevelPlayZaxis).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int LevelPlayEntityId
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int EnterRadius
	{
		get
		{
			int num = __p.__offset(48);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int LeaveRadius
	{
		get
		{
			int num = __p.__offset(50);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool DelayRefresh
	{
		get
		{
			int num = __p.__offset(52);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool DelayDestroy
	{
		get
		{
			int num = __p.__offset(54);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool NotAllowHidedByGroup
	{
		get
		{
			int num = __p.__offset(56);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool AutoRestoreTreeAddedPlayerBuff
	{
		get
		{
			int num = __p.__offset(58);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int EnterInRangeActionsLength
	{
		get
		{
			int num = __p.__offset(60);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int LevelPlayCloseActionsLength
	{
		get
		{
			int num = __p.__offset(62);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public ILevelPlayMark? LevelPlayMark
	{
		get
		{
			int num = __p.__offset(64);
			if (num == 0)
			{
				return null;
			}
			return default(ILevelPlayMark).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ILevelPlayTrack? LevelPlayTrack
	{
		get
		{
			int num = __p.__offset(66);
			if (num == 0)
			{
				return null;
			}
			return default(ILevelPlayTrack).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TLevelPlayReward LevelPlayRewardConfigType
	{
		get
		{
			int num = __p.__offset(68);
			if (num == 0)
			{
				return TLevelPlayReward.NONE;
			}
			return (TLevelPlayReward)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TLevelPlayRefresh LevelPlayRefreshConfigType
	{
		get
		{
			int num = __p.__offset(72);
			if (num == 0)
			{
				return TLevelPlayRefresh.NONE;
			}
			return (TLevelPlayRefresh)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ILevelPlayOpenCondition? LevelPlayOpenCondition
	{
		get
		{
			int num = __p.__offset(76);
			if (num == 0)
			{
				return null;
			}
			return default(ILevelPlayOpenCondition).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ILevelPlayActive? LevelPlayActive
	{
		get
		{
			int num = __p.__offset(78);
			if (num == 0)
			{
				return null;
			}
			return default(ILevelPlayActive).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int LevelPlayOpenActionsLength
	{
		get
		{
			int num = __p.__offset(80);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int EscActionsAfterDungeonCompletionLength
	{
		get
		{
			int num = __p.__offset(82);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ExploratoryDegree
	{
		get
		{
			int num = __p.__offset(84);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public ILevelPlayExploratoryConfig? ExploratoryConfig
	{
		get
		{
			int num = __p.__offset(86);
			if (num == 0)
			{
				return null;
			}
			return default(ILevelPlayExploratoryConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int ReferenceAllEntityLength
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

	public IBehaviorTree? Tree
	{
		get
		{
			int num = __p.__offset(90);
			if (num == 0)
			{
				return null;
			}
			return default(IBehaviorTree).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ILevelPlayFixProcessor? FixProcessor
	{
		get
		{
			int num = __p.__offset(92);
			if (num == 0)
			{
				return null;
			}
			return default(ILevelPlayFixProcessor).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int CustomIcon
	{
		get
		{
			int num = __p.__offset(94);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int CustomTrackUiIcon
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

	public IRangeAbsorbPhantom? RangeAbsorbPhantom
	{
		get
		{
			int num = __p.__offset(98);
			if (num == 0)
			{
				return null;
			}
			return default(IRangeAbsorbPhantom).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IRewardConfig? RewardConfig
	{
		get
		{
			int num = __p.__offset(100);
			if (num == 0)
			{
				return null;
			}
			return default(IRewardConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool IsTrackOnlyWhenQuestBind
	{
		get
		{
			int num = __p.__offset(102);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public ILevelPlayRecallConfig? RecallConfig
	{
		get
		{
			int num = __p.__offset(104);
			if (num == 0)
			{
				return null;
			}
			return default(ILevelPlayRecallConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IEntityRefSearchProp? _EntityRefSearch
	{
		get
		{
			int num = __p.__offset(106);
			if (num == 0)
			{
				return null;
			}
			return default(IEntityRefSearchProp).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int _HighlightDataPathsLength
	{
		get
		{
			int num = __p.__offset(108);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string _FocusDataPath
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

	public uint NullMask
	{
		get
		{
			int num = __p.__offset(112);
			if (num == 0)
			{
				return 0u;
			}
			return __p.bb.GetUint(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ILevelPlay GetRootAsILevelPlay(ByteBuffer _bb)
	{
		return GetRootAsILevelPlay(_bb, default);
	}

	public static ILevelPlay GetRootAsILevelPlay(ByteBuffer _bb, ILevelPlay obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILevelPlay __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetObjTypeBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetObjTypeArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public string Children(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string Reference(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string WeakReference(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetKeyBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetKeyArray()
	{
		return __p.__vector_as_array<byte>(14);
	}

	public ESystemModuleName BindSystems(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return ESystemModuleName.Common;
		}
		return (ESystemModuleName)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<ESystemModuleName> GetBindSystemsBytes()
	{
		return __p.__vector_as_span<ESystemModuleName>(22, 1);
	}

	public ESystemModuleName[] GetBindSystemsArray()
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		ESystemModuleName[] array = new ESystemModuleName[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (ESystemModuleName)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public Span<byte> GetTidNameBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetTidNameArray()
	{
		return __p.__vector_as_array<byte>(24);
	}

	public string SpecifiedOnlineStandaloneParentUids(int j)
	{
		int num = __p.__offset(34);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetInternalDestBytes()
	{
		return __p.__vector_as_span<byte>(38, 1);
	}

	public byte[] GetInternalDestArray()
	{
		return __p.__vector_as_array<byte>(38);
	}

	public IActionInfo? EnterInRangeActions(int j)
	{
		int num = __p.__offset(60);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IActionInfo? LevelPlayCloseActions(int j)
	{
		int num = __p.__offset(62);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public TTable? LevelPlayRewardConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(70);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAutomaticRewardParam LevelPlayRewardConfigAsIAutomaticRewardParam()
	{
		return this.LevelPlayRewardConfig<IAutomaticRewardParam>().Value;
	}

	public IInteractRewardParam LevelPlayRewardConfigAsIInteractRewardParam()
	{
		return this.LevelPlayRewardConfig<IInteractRewardParam>().Value;
	}

	public INoneRewardParam LevelPlayRewardConfigAsINoneRewardParam()
	{
		return this.LevelPlayRewardConfig<INoneRewardParam>().Value;
	}

	public IVariableRewardParam LevelPlayRewardConfigAsIVariableRewardParam()
	{
		return this.LevelPlayRewardConfig<IVariableRewardParam>().Value;
	}

	public TTable? LevelPlayRefreshConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(74);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IChildDestroyOrAwardedRefresh LevelPlayRefreshConfigAsIChildDestroyOrAwardedRefresh()
	{
		return this.LevelPlayRefreshConfig<IChildDestroyOrAwardedRefresh>().Value;
	}

	public IChildDestroyRefresh LevelPlayRefreshConfigAsIChildDestroyRefresh()
	{
		return this.LevelPlayRefreshConfig<IChildDestroyRefresh>().Value;
	}

	public ICompletedRefresh LevelPlayRefreshConfigAsICompletedRefresh()
	{
		return this.LevelPlayRefreshConfig<ICompletedRefresh>().Value;
	}

	public ICustomOnlineRefresh LevelPlayRefreshConfigAsICustomOnlineRefresh()
	{
		return this.LevelPlayRefreshConfig<ICustomOnlineRefresh>().Value;
	}

	public ICustomRefresh LevelPlayRefreshConfigAsICustomRefresh()
	{
		return this.LevelPlayRefreshConfig<ICustomRefresh>().Value;
	}

	public IFixedDateTimeRefresh LevelPlayRefreshConfigAsIFixedDateTimeRefresh()
	{
		return this.LevelPlayRefreshConfig<IFixedDateTimeRefresh>().Value;
	}

	public INoneRefresh LevelPlayRefreshConfigAsINoneRefresh()
	{
		return this.LevelPlayRefreshConfig<INoneRefresh>().Value;
	}

	public IActionInfo? LevelPlayOpenActions(int j)
	{
		int num = __p.__offset(80);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IActionInfo? EscActionsAfterDungeonCompletion(int j)
	{
		int num = __p.__offset(82);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int ReferenceAllEntity(int j)
	{
		int num = __p.__offset(88);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetReferenceAllEntityBytes()
	{
		return __p.__vector_as_span<int>(88, 4);
	}

	public int[] GetReferenceAllEntityArray()
	{
		return __p.__vector_as_array<int>(88);
	}

	public string _HighlightDataPaths(int j)
	{
		int num = __p.__offset(108);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> Get_FocusDataPathBytes()
	{
		return __p.__vector_as_span<byte>(110, 1);
	}

	public byte[] Get_FocusDataPathArray()
	{
		return __p.__vector_as_array<byte>(110);
	}

	public static Offset<ILevelPlay> CreateILevelPlay(FlatBufferBuilder builder, StringOffset ObjTypeOffset = default(StringOffset), VectorOffset ChildrenOffset = default(VectorOffset), VectorOffset ReferenceOffset = default(VectorOffset), VectorOffset WeakReferenceOffset = default(VectorOffset), int Id = 0, StringOffset KeyOffset = default(StringOffset), ELevelPlayType Type = ELevelPlayType.SilentArea, EDecisionBtType DecisionBtType = EDecisionBtType.Bvb, int PrefabId = 0, VectorOffset BindSystemsOffset = default(VectorOffset), StringOffset TidNameOffset = default(StringOffset), int LevelId = 0, int PackId = 0, int InstanceId = 0, bool IsOnlineStandalone = false, VectorOffset SpecifiedOnlineStandaloneParentUidsOffset = default(VectorOffset), ELevelPlayOnlineType OnlineType = ELevelPlayOnlineType.Local, StringOffset InternalDestOffset = default(StringOffset), int LevelAdditiveId = 0, int LevelAiTeamLevelId = 0, Offset<ILevelPlayZaxis> LevelPlayZaxisOffset = default(Offset<ILevelPlayZaxis>), int LevelPlayEntityId = 0, int EnterRadius = 0, int LeaveRadius = 0, bool DelayRefresh = false, bool DelayDestroy = false, bool NotAllowHidedByGroup = false, bool AutoRestoreTreeAddedPlayerBuff = false, VectorOffset EnterInRangeActionsOffset = default(VectorOffset), VectorOffset LevelPlayCloseActionsOffset = default(VectorOffset), Offset<ILevelPlayMark> LevelPlayMarkOffset = default(Offset<ILevelPlayMark>), Offset<ILevelPlayTrack> LevelPlayTrackOffset = default(Offset<ILevelPlayTrack>), TLevelPlayReward LevelPlayRewardConfig_type = TLevelPlayReward.NONE, int LevelPlayRewardConfigOffset = 0, TLevelPlayRefresh LevelPlayRefreshConfig_type = TLevelPlayRefresh.NONE, int LevelPlayRefreshConfigOffset = 0, Offset<ILevelPlayOpenCondition> LevelPlayOpenConditionOffset = default(Offset<ILevelPlayOpenCondition>), Offset<ILevelPlayActive> LevelPlayActiveOffset = default(Offset<ILevelPlayActive>), VectorOffset LevelPlayOpenActionsOffset = default(VectorOffset), VectorOffset EscActionsAfterDungeonCompletionOffset = default(VectorOffset), int ExploratoryDegree = 0, Offset<ILevelPlayExploratoryConfig> ExploratoryConfigOffset = default(Offset<ILevelPlayExploratoryConfig>), VectorOffset ReferenceAllEntityOffset = default(VectorOffset), Offset<IBehaviorTree> TreeOffset = default(Offset<IBehaviorTree>), Offset<ILevelPlayFixProcessor> FixProcessorOffset = default(Offset<ILevelPlayFixProcessor>), int CustomIcon = 0, int CustomTrackUiIcon = 0, Offset<IRangeAbsorbPhantom> RangeAbsorbPhantomOffset = default(Offset<IRangeAbsorbPhantom>), Offset<IRewardConfig> RewardConfigOffset = default(Offset<IRewardConfig>), bool IsTrackOnlyWhenQuestBind = false, Offset<ILevelPlayRecallConfig> RecallConfigOffset = default(Offset<ILevelPlayRecallConfig>), Offset<IEntityRefSearchProp> _entityRefSearchOffset = default(Offset<IEntityRefSearchProp>), VectorOffset _highlightDataPathsOffset = default(VectorOffset), StringOffset _focusDataPathOffset = default(StringOffset), uint NullMask = 0u)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(55);
		AddNullMask(builder, NullMask);
		Add_FocusDataPath(builder, _focusDataPathOffset);
		Add_HighlightDataPaths(builder, _highlightDataPathsOffset);
		Add_EntityRefSearch(builder, _entityRefSearchOffset);
		AddRecallConfig(builder, RecallConfigOffset);
		AddRewardConfig(builder, RewardConfigOffset);
		AddRangeAbsorbPhantom(builder, RangeAbsorbPhantomOffset);
		AddCustomTrackUiIcon(builder, CustomTrackUiIcon);
		AddCustomIcon(builder, CustomIcon);
		AddFixProcessor(builder, FixProcessorOffset);
		AddTree(builder, TreeOffset);
		AddReferenceAllEntity(builder, ReferenceAllEntityOffset);
		AddExploratoryConfig(builder, ExploratoryConfigOffset);
		AddExploratoryDegree(builder, ExploratoryDegree);
		AddEscActionsAfterDungeonCompletion(builder, EscActionsAfterDungeonCompletionOffset);
		AddLevelPlayOpenActions(builder, LevelPlayOpenActionsOffset);
		AddLevelPlayActive(builder, LevelPlayActiveOffset);
		AddLevelPlayOpenCondition(builder, LevelPlayOpenConditionOffset);
		AddLevelPlayRefreshConfig(builder, LevelPlayRefreshConfigOffset);
		AddLevelPlayRewardConfig(builder, LevelPlayRewardConfigOffset);
		AddLevelPlayTrack(builder, LevelPlayTrackOffset);
		AddLevelPlayMark(builder, LevelPlayMarkOffset);
		AddLevelPlayCloseActions(builder, LevelPlayCloseActionsOffset);
		AddEnterInRangeActions(builder, EnterInRangeActionsOffset);
		AddLeaveRadius(builder, LeaveRadius);
		AddEnterRadius(builder, EnterRadius);
		AddLevelPlayEntityId(builder, LevelPlayEntityId);
		AddLevelPlayZaxis(builder, LevelPlayZaxisOffset);
		AddLevelAiTeamLevelId(builder, LevelAiTeamLevelId);
		AddLevelAdditiveId(builder, LevelAdditiveId);
		AddInternalDest(builder, InternalDestOffset);
		AddSpecifiedOnlineStandaloneParentUids(builder, SpecifiedOnlineStandaloneParentUidsOffset);
		AddInstanceId(builder, InstanceId);
		AddPackId(builder, PackId);
		AddLevelId(builder, LevelId);
		AddTidName(builder, TidNameOffset);
		AddBindSystems(builder, BindSystemsOffset);
		AddPrefabId(builder, PrefabId);
		AddKey(builder, KeyOffset);
		AddId(builder, Id);
		AddWeakReference(builder, WeakReferenceOffset);
		AddReference(builder, ReferenceOffset);
		AddChildren(builder, ChildrenOffset);
		AddObjType(builder, ObjTypeOffset);
		AddIsTrackOnlyWhenQuestBind(builder, IsTrackOnlyWhenQuestBind);
		AddLevelPlayRefreshConfigType(builder, LevelPlayRefreshConfig_type);
		AddLevelPlayRewardConfigType(builder, LevelPlayRewardConfig_type);
		AddAutoRestoreTreeAddedPlayerBuff(builder, AutoRestoreTreeAddedPlayerBuff);
		AddNotAllowHidedByGroup(builder, NotAllowHidedByGroup);
		AddDelayDestroy(builder, DelayDestroy);
		AddDelayRefresh(builder, DelayRefresh);
		AddOnlineType(builder, OnlineType);
		AddIsOnlineStandalone(builder, IsOnlineStandalone);
		AddDecisionBtType(builder, DecisionBtType);
		AddType(builder, Type);
		return EndILevelPlay(builder);
	}

	public static void StartILevelPlay(FlatBufferBuilder builder)
	{
		builder.StartTable(55);
	}

	public static void AddObjType(FlatBufferBuilder builder, StringOffset objTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, objTypeOffset.Value, 0);
	}

	public static void AddChildren(FlatBufferBuilder builder, VectorOffset childrenOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, childrenOffset.Value, 0);
	}

	public static VectorOffset CreateChildrenVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateChildrenVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateChildrenVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateChildrenVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartChildrenVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddReference(FlatBufferBuilder builder, VectorOffset referenceOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, referenceOffset.Value, 0);
	}

	public static VectorOffset CreateReferenceVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateReferenceVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateReferenceVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateReferenceVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartReferenceVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddWeakReference(FlatBufferBuilder builder, VectorOffset weakReferenceOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, weakReferenceOffset.Value, 0);
	}

	public static VectorOffset CreateWeakReferenceVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateWeakReferenceVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateWeakReferenceVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateWeakReferenceVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartWeakReferenceVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(4, id, 0);
	}

	public static void AddKey(FlatBufferBuilder builder, StringOffset keyOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, keyOffset.Value, 0);
	}

	public static void AddType(FlatBufferBuilder builder, ELevelPlayType type)
	{
		builder.AddByte(6, (byte)type, (byte)0);
	}

	public static void AddDecisionBtType(FlatBufferBuilder builder, EDecisionBtType decisionBtType)
	{
		builder.AddByte(7, (byte)decisionBtType, (byte)0);
	}

	public static void AddPrefabId(FlatBufferBuilder builder, int prefabId)
	{
		builder.AddInt(8, prefabId, 0);
	}

	public static void AddBindSystems(FlatBufferBuilder builder, VectorOffset bindSystemsOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(9, bindSystemsOffset.Value, 0);
	}

	public static VectorOffset CreateBindSystemsVector(FlatBufferBuilder builder, ESystemModuleName[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateBindSystemsVectorBlock(FlatBufferBuilder builder, ESystemModuleName[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<ESystemModuleName>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateBindSystemsVectorBlock(FlatBufferBuilder builder, ArraySegment<ESystemModuleName> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<ESystemModuleName>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateBindSystemsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<ESystemModuleName>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartBindSystemsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddTidName(FlatBufferBuilder builder, StringOffset tidNameOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(10, tidNameOffset.Value, 0);
	}

	public static void AddLevelId(FlatBufferBuilder builder, int levelId)
	{
		builder.AddInt(11, levelId, 0);
	}

	public static void AddPackId(FlatBufferBuilder builder, int packId)
	{
		builder.AddInt(12, packId, 0);
	}

	public static void AddInstanceId(FlatBufferBuilder builder, int instanceId)
	{
		builder.AddInt(13, instanceId, 0);
	}

	public static void AddIsOnlineStandalone(FlatBufferBuilder builder, bool isOnlineStandalone)
	{
		builder.AddBool(14, isOnlineStandalone, false);
	}

	public static void AddSpecifiedOnlineStandaloneParentUids(FlatBufferBuilder builder, VectorOffset specifiedOnlineStandaloneParentUidsOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(15, specifiedOnlineStandaloneParentUidsOffset.Value, 0);
	}

	public static VectorOffset CreateSpecifiedOnlineStandaloneParentUidsVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateSpecifiedOnlineStandaloneParentUidsVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSpecifiedOnlineStandaloneParentUidsVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSpecifiedOnlineStandaloneParentUidsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartSpecifiedOnlineStandaloneParentUidsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddOnlineType(FlatBufferBuilder builder, ELevelPlayOnlineType onlineType)
	{
		builder.AddByte(16, (byte)onlineType, (byte)0);
	}

	public static void AddInternalDest(FlatBufferBuilder builder, StringOffset internalDestOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(17, internalDestOffset.Value, 0);
	}

	public static void AddLevelAdditiveId(FlatBufferBuilder builder, int levelAdditiveId)
	{
		builder.AddInt(18, levelAdditiveId, 0);
	}

	public static void AddLevelAiTeamLevelId(FlatBufferBuilder builder, int levelAiTeamLevelId)
	{
		builder.AddInt(19, levelAiTeamLevelId, 0);
	}

	public static void AddLevelPlayZaxis(FlatBufferBuilder builder, Offset<ILevelPlayZaxis> levelPlayZaxisOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(20, levelPlayZaxisOffset.Value, 0);
	}

	public static void AddLevelPlayEntityId(FlatBufferBuilder builder, int levelPlayEntityId)
	{
		builder.AddInt(21, levelPlayEntityId, 0);
	}

	public static void AddEnterRadius(FlatBufferBuilder builder, int enterRadius)
	{
		builder.AddInt(22, enterRadius, 0);
	}

	public static void AddLeaveRadius(FlatBufferBuilder builder, int leaveRadius)
	{
		builder.AddInt(23, leaveRadius, 0);
	}

	public static void AddDelayRefresh(FlatBufferBuilder builder, bool delayRefresh)
	{
		builder.AddBool(24, delayRefresh, false);
	}

	public static void AddDelayDestroy(FlatBufferBuilder builder, bool delayDestroy)
	{
		builder.AddBool(25, delayDestroy, false);
	}

	public static void AddNotAllowHidedByGroup(FlatBufferBuilder builder, bool notAllowHidedByGroup)
	{
		builder.AddBool(26, notAllowHidedByGroup, false);
	}

	public static void AddAutoRestoreTreeAddedPlayerBuff(FlatBufferBuilder builder, bool autoRestoreTreeAddedPlayerBuff)
	{
		builder.AddBool(27, autoRestoreTreeAddedPlayerBuff, false);
	}

	public static void AddEnterInRangeActions(FlatBufferBuilder builder, VectorOffset enterInRangeActionsOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(28, enterInRangeActionsOffset.Value, 0);
	}

	public static VectorOffset CreateEnterInRangeActionsVector(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateEnterInRangeActionsVectorBlock(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEnterInRangeActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActionInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEnterInRangeActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActionInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartEnterInRangeActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddLevelPlayCloseActions(FlatBufferBuilder builder, VectorOffset levelPlayCloseActionsOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(29, levelPlayCloseActionsOffset.Value, 0);
	}

	public static VectorOffset CreateLevelPlayCloseActionsVector(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateLevelPlayCloseActionsVectorBlock(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLevelPlayCloseActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActionInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLevelPlayCloseActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActionInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartLevelPlayCloseActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddLevelPlayMark(FlatBufferBuilder builder, Offset<ILevelPlayMark> levelPlayMarkOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(30, levelPlayMarkOffset.Value, 0);
	}

	public static void AddLevelPlayTrack(FlatBufferBuilder builder, Offset<ILevelPlayTrack> levelPlayTrackOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(31, levelPlayTrackOffset.Value, 0);
	}

	public static void AddLevelPlayRewardConfigType(FlatBufferBuilder builder, TLevelPlayReward levelPlayRewardConfigType)
	{
		builder.AddByte(32, (byte)levelPlayRewardConfigType, (byte)0);
	}

	public static void AddLevelPlayRewardConfig(FlatBufferBuilder builder, int levelPlayRewardConfigOffset)
	{
		builder.AddOffset(33, levelPlayRewardConfigOffset, 0);
	}

	public static void AddLevelPlayRefreshConfigType(FlatBufferBuilder builder, TLevelPlayRefresh levelPlayRefreshConfigType)
	{
		builder.AddByte(34, (byte)levelPlayRefreshConfigType, (byte)0);
	}

	public static void AddLevelPlayRefreshConfig(FlatBufferBuilder builder, int levelPlayRefreshConfigOffset)
	{
		builder.AddOffset(35, levelPlayRefreshConfigOffset, 0);
	}

	public static void AddLevelPlayOpenCondition(FlatBufferBuilder builder, Offset<ILevelPlayOpenCondition> levelPlayOpenConditionOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(36, levelPlayOpenConditionOffset.Value, 0);
	}

	public static void AddLevelPlayActive(FlatBufferBuilder builder, Offset<ILevelPlayActive> levelPlayActiveOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(37, levelPlayActiveOffset.Value, 0);
	}

	public static void AddLevelPlayOpenActions(FlatBufferBuilder builder, VectorOffset levelPlayOpenActionsOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(38, levelPlayOpenActionsOffset.Value, 0);
	}

	public static VectorOffset CreateLevelPlayOpenActionsVector(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateLevelPlayOpenActionsVectorBlock(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLevelPlayOpenActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActionInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLevelPlayOpenActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActionInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartLevelPlayOpenActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddEscActionsAfterDungeonCompletion(FlatBufferBuilder builder, VectorOffset escActionsAfterDungeonCompletionOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(39, escActionsAfterDungeonCompletionOffset.Value, 0);
	}

	public static VectorOffset CreateEscActionsAfterDungeonCompletionVector(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateEscActionsAfterDungeonCompletionVectorBlock(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEscActionsAfterDungeonCompletionVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActionInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEscActionsAfterDungeonCompletionVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActionInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartEscActionsAfterDungeonCompletionVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddExploratoryDegree(FlatBufferBuilder builder, int exploratoryDegree)
	{
		builder.AddInt(40, exploratoryDegree, 0);
	}

	public static void AddExploratoryConfig(FlatBufferBuilder builder, Offset<ILevelPlayExploratoryConfig> exploratoryConfigOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(41, exploratoryConfigOffset.Value, 0);
	}

	public static void AddReferenceAllEntity(FlatBufferBuilder builder, VectorOffset referenceAllEntityOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(42, referenceAllEntityOffset.Value, 0);
	}

	public static VectorOffset CreateReferenceAllEntityVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateReferenceAllEntityVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateReferenceAllEntityVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateReferenceAllEntityVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartReferenceAllEntityVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddTree(FlatBufferBuilder builder, Offset<IBehaviorTree> treeOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(43, treeOffset.Value, 0);
	}

	public static void AddFixProcessor(FlatBufferBuilder builder, Offset<ILevelPlayFixProcessor> fixProcessorOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(44, fixProcessorOffset.Value, 0);
	}

	public static void AddCustomIcon(FlatBufferBuilder builder, int customIcon)
	{
		builder.AddInt(45, customIcon, 0);
	}

	public static void AddCustomTrackUiIcon(FlatBufferBuilder builder, int customTrackUiIcon)
	{
		builder.AddInt(46, customTrackUiIcon, 0);
	}

	public static void AddRangeAbsorbPhantom(FlatBufferBuilder builder, Offset<IRangeAbsorbPhantom> rangeAbsorbPhantomOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(47, rangeAbsorbPhantomOffset.Value, 0);
	}

	public static void AddRewardConfig(FlatBufferBuilder builder, Offset<IRewardConfig> rewardConfigOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(48, rewardConfigOffset.Value, 0);
	}

	public static void AddIsTrackOnlyWhenQuestBind(FlatBufferBuilder builder, bool isTrackOnlyWhenQuestBind)
	{
		builder.AddBool(49, isTrackOnlyWhenQuestBind, false);
	}

	public static void AddRecallConfig(FlatBufferBuilder builder, Offset<ILevelPlayRecallConfig> recallConfigOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(50, recallConfigOffset.Value, 0);
	}

	public static void Add_EntityRefSearch(FlatBufferBuilder builder, Offset<IEntityRefSearchProp> _EntityRefSearchOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(51, _EntityRefSearchOffset.Value, 0);
	}

	public static void Add_HighlightDataPaths(FlatBufferBuilder builder, VectorOffset _HighlightDataPathsOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(52, _HighlightDataPathsOffset.Value, 0);
	}

	public static VectorOffset Create_HighlightDataPathsVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset Create_HighlightDataPathsVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset Create_HighlightDataPathsVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset Create_HighlightDataPathsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void Start_HighlightDataPathsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void Add_FocusDataPath(FlatBufferBuilder builder, StringOffset _FocusDataPathOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(53, _FocusDataPathOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, uint nullMask)
	{
		builder.AddUint(54, nullMask, 0u);
	}

	public static Offset<ILevelPlay> EndILevelPlay(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILevelPlay>(builder.EndTable());
	}

	public ILevelPlayT UnPack()
	{
		ILevelPlayT levelPlayT = new ILevelPlayT();
		UnPackTo(levelPlayT);
		return levelPlayT;
	}

	public void UnPackTo(ILevelPlayT _o)
	{
		_o.ObjType = ObjType;
		_o.Children = new List<string>();
		for (int i = 0; i < ChildrenLength; i++)
		{
			_o.Children.Add(Children(i));
		}
		_o.Reference = new List<string>();
		for (int j = 0; j < ReferenceLength; j++)
		{
			_o.Reference.Add(Reference(j));
		}
		_o.WeakReference = new List<string>();
		for (int k = 0; k < WeakReferenceLength; k++)
		{
			_o.WeakReference.Add(WeakReference(k));
		}
		_o.Id = Id;
		_o.Key = Key;
		_o.Type = Type;
		_o.DecisionBtType = DecisionBtType;
		_o.PrefabId = PrefabId;
		_o.BindSystems = new List<ESystemModuleName>();
		for (int l = 0; l < BindSystemsLength; l++)
		{
			_o.BindSystems.Add(BindSystems(l));
		}
		_o.TidName = TidName;
		_o.LevelId = LevelId;
		_o.PackId = PackId;
		_o.InstanceId = InstanceId;
		_o.IsOnlineStandalone = IsOnlineStandalone;
		_o.SpecifiedOnlineStandaloneParentUids = new List<string>();
		for (int m = 0; m < SpecifiedOnlineStandaloneParentUidsLength; m++)
		{
			_o.SpecifiedOnlineStandaloneParentUids.Add(SpecifiedOnlineStandaloneParentUids(m));
		}
		_o.OnlineType = OnlineType;
		_o.InternalDest = InternalDest;
		_o.LevelAdditiveId = LevelAdditiveId;
		_o.LevelAiTeamLevelId = LevelAiTeamLevelId;
		_o.LevelPlayZaxis = (LevelPlayZaxis.HasValue ? LevelPlayZaxis.Value.UnPack() : null);
		_o.LevelPlayEntityId = LevelPlayEntityId;
		_o.EnterRadius = EnterRadius;
		_o.LeaveRadius = LeaveRadius;
		_o.DelayRefresh = DelayRefresh;
		_o.DelayDestroy = DelayDestroy;
		_o.NotAllowHidedByGroup = NotAllowHidedByGroup;
		_o.AutoRestoreTreeAddedPlayerBuff = AutoRestoreTreeAddedPlayerBuff;
		_o.EnterInRangeActions = new List<IActionInfoT>();
		for (int n = 0; n < EnterInRangeActionsLength; n++)
		{
			_o.EnterInRangeActions.Add(EnterInRangeActions(n).HasValue ? EnterInRangeActions(n).Value.UnPack() : null);
		}
		_o.LevelPlayCloseActions = new List<IActionInfoT>();
		for (int num = 0; num < LevelPlayCloseActionsLength; num++)
		{
			_o.LevelPlayCloseActions.Add(LevelPlayCloseActions(num).HasValue ? LevelPlayCloseActions(num).Value.UnPack() : null);
		}
		_o.LevelPlayMark = (LevelPlayMark.HasValue ? LevelPlayMark.Value.UnPack() : null);
		_o.LevelPlayTrack = (LevelPlayTrack.HasValue ? LevelPlayTrack.Value.UnPack() : null);
		_o.LevelPlayRewardConfig = new TLevelPlayRewardUnion();
		_o.LevelPlayRewardConfig.Type = LevelPlayRewardConfigType;
		switch (LevelPlayRewardConfigType)
		{
		case TLevelPlayReward.IAutomaticRewardParam:
			_o.LevelPlayRewardConfig.Value = (this.LevelPlayRewardConfig<IAutomaticRewardParam>().HasValue ? this.LevelPlayRewardConfig<IAutomaticRewardParam>().Value.UnPack() : null);
			break;
		case TLevelPlayReward.IInteractRewardParam:
			_o.LevelPlayRewardConfig.Value = (this.LevelPlayRewardConfig<IInteractRewardParam>().HasValue ? this.LevelPlayRewardConfig<IInteractRewardParam>().Value.UnPack() : null);
			break;
		case TLevelPlayReward.INoneRewardParam:
			_o.LevelPlayRewardConfig.Value = (this.LevelPlayRewardConfig<INoneRewardParam>().HasValue ? this.LevelPlayRewardConfig<INoneRewardParam>().Value.UnPack() : null);
			break;
		case TLevelPlayReward.IVariableRewardParam:
			_o.LevelPlayRewardConfig.Value = (this.LevelPlayRewardConfig<IVariableRewardParam>().HasValue ? this.LevelPlayRewardConfig<IVariableRewardParam>().Value.UnPack() : null);
			break;
		}
		_o.LevelPlayRefreshConfig = new TLevelPlayRefreshUnion();
		_o.LevelPlayRefreshConfig.Type = LevelPlayRefreshConfigType;
		switch (LevelPlayRefreshConfigType)
		{
		case TLevelPlayRefresh.IChildDestroyOrAwardedRefresh:
			_o.LevelPlayRefreshConfig.Value = (this.LevelPlayRefreshConfig<IChildDestroyOrAwardedRefresh>().HasValue ? this.LevelPlayRefreshConfig<IChildDestroyOrAwardedRefresh>().Value.UnPack() : null);
			break;
		case TLevelPlayRefresh.IChildDestroyRefresh:
			_o.LevelPlayRefreshConfig.Value = (this.LevelPlayRefreshConfig<IChildDestroyRefresh>().HasValue ? this.LevelPlayRefreshConfig<IChildDestroyRefresh>().Value.UnPack() : null);
			break;
		case TLevelPlayRefresh.ICompletedRefresh:
			_o.LevelPlayRefreshConfig.Value = (this.LevelPlayRefreshConfig<ICompletedRefresh>().HasValue ? this.LevelPlayRefreshConfig<ICompletedRefresh>().Value.UnPack() : null);
			break;
		case TLevelPlayRefresh.ICustomOnlineRefresh:
			_o.LevelPlayRefreshConfig.Value = (this.LevelPlayRefreshConfig<ICustomOnlineRefresh>().HasValue ? this.LevelPlayRefreshConfig<ICustomOnlineRefresh>().Value.UnPack() : null);
			break;
		case TLevelPlayRefresh.ICustomRefresh:
			_o.LevelPlayRefreshConfig.Value = (this.LevelPlayRefreshConfig<ICustomRefresh>().HasValue ? this.LevelPlayRefreshConfig<ICustomRefresh>().Value.UnPack() : null);
			break;
		case TLevelPlayRefresh.IFixedDateTimeRefresh:
			_o.LevelPlayRefreshConfig.Value = (this.LevelPlayRefreshConfig<IFixedDateTimeRefresh>().HasValue ? this.LevelPlayRefreshConfig<IFixedDateTimeRefresh>().Value.UnPack() : null);
			break;
		case TLevelPlayRefresh.INoneRefresh:
			_o.LevelPlayRefreshConfig.Value = (this.LevelPlayRefreshConfig<INoneRefresh>().HasValue ? this.LevelPlayRefreshConfig<INoneRefresh>().Value.UnPack() : null);
			break;
		}
		_o.LevelPlayOpenCondition = (LevelPlayOpenCondition.HasValue ? LevelPlayOpenCondition.Value.UnPack() : null);
		_o.LevelPlayActive = (LevelPlayActive.HasValue ? LevelPlayActive.Value.UnPack() : null);
		_o.LevelPlayOpenActions = new List<IActionInfoT>();
		for (int num2 = 0; num2 < LevelPlayOpenActionsLength; num2++)
		{
			_o.LevelPlayOpenActions.Add(LevelPlayOpenActions(num2).HasValue ? LevelPlayOpenActions(num2).Value.UnPack() : null);
		}
		_o.EscActionsAfterDungeonCompletion = new List<IActionInfoT>();
		for (int num3 = 0; num3 < EscActionsAfterDungeonCompletionLength; num3++)
		{
			_o.EscActionsAfterDungeonCompletion.Add(EscActionsAfterDungeonCompletion(num3).HasValue ? EscActionsAfterDungeonCompletion(num3).Value.UnPack() : null);
		}
		_o.ExploratoryDegree = ExploratoryDegree;
		_o.ExploratoryConfig = (ExploratoryConfig.HasValue ? ExploratoryConfig.Value.UnPack() : null);
		_o.ReferenceAllEntity = new List<int>();
		for (int num4 = 0; num4 < ReferenceAllEntityLength; num4++)
		{
			_o.ReferenceAllEntity.Add(ReferenceAllEntity(num4));
		}
		_o.Tree = (Tree.HasValue ? Tree.Value.UnPack() : null);
		_o.FixProcessor = (FixProcessor.HasValue ? FixProcessor.Value.UnPack() : null);
		_o.CustomIcon = CustomIcon;
		_o.CustomTrackUiIcon = CustomTrackUiIcon;
		_o.RangeAbsorbPhantom = (RangeAbsorbPhantom.HasValue ? RangeAbsorbPhantom.Value.UnPack() : null);
		_o.RewardConfig = (RewardConfig.HasValue ? RewardConfig.Value.UnPack() : null);
		_o.IsTrackOnlyWhenQuestBind = IsTrackOnlyWhenQuestBind;
		_o.RecallConfig = (RecallConfig.HasValue ? RecallConfig.Value.UnPack() : null);
		_o._EntityRefSearch = (_EntityRefSearch.HasValue ? _EntityRefSearch.Value.UnPack() : null);
		_o._HighlightDataPaths = new List<string>();
		for (int num5 = 0; num5 < _HighlightDataPathsLength; num5++)
		{
			_o._HighlightDataPaths.Add(_HighlightDataPaths(num5));
		}
		_o._FocusDataPath = _FocusDataPath;
		_o.NullMask = NullMask;
	}

	public static Offset<ILevelPlay> Pack(FlatBufferBuilder builder, ILevelPlayT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		//IL_032e: Unknown result type (might be due to invalid IL or missing references)
		//IL_033f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0444: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0420: Unknown result type (might be due to invalid IL or missing references)
		//IL_0425: Unknown result type (might be due to invalid IL or missing references)
		//IL_043b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0440: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_047b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0480: Unknown result type (might be due to invalid IL or missing references)
		//IL_0496: Unknown result type (might be due to invalid IL or missing references)
		//IL_049b: Unknown result type (might be due to invalid IL or missing references)
		//IL_04df: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0504: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0506: Unknown result type (might be due to invalid IL or missing references)
		//IL_0520: Unknown result type (might be due to invalid IL or missing references)
		//IL_0526: Unknown result type (might be due to invalid IL or missing references)
		//IL_0517: Unknown result type (might be due to invalid IL or missing references)
		//IL_0528: Unknown result type (might be due to invalid IL or missing references)
		//IL_0542: Unknown result type (might be due to invalid IL or missing references)
		//IL_0548: Unknown result type (might be due to invalid IL or missing references)
		//IL_0539: Unknown result type (might be due to invalid IL or missing references)
		//IL_054a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0564: Unknown result type (might be due to invalid IL or missing references)
		//IL_056a: Unknown result type (might be due to invalid IL or missing references)
		//IL_055b: Unknown result type (might be due to invalid IL or missing references)
		//IL_056c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0586: Unknown result type (might be due to invalid IL or missing references)
		//IL_058c: Unknown result type (might be due to invalid IL or missing references)
		//IL_057d: Unknown result type (might be due to invalid IL or missing references)
		//IL_058e: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_059f: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0625: Unknown result type (might be due to invalid IL or missing references)
		//IL_062b: Unknown result type (might be due to invalid IL or missing references)
		//IL_061c: Unknown result type (might be due to invalid IL or missing references)
		//IL_062d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0630: Unknown result type (might be due to invalid IL or missing references)
		//IL_0631: Unknown result type (might be due to invalid IL or missing references)
		//IL_0632: Unknown result type (might be due to invalid IL or missing references)
		//IL_0633: Unknown result type (might be due to invalid IL or missing references)
		//IL_063a: Unknown result type (might be due to invalid IL or missing references)
		//IL_064e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0650: Unknown result type (might be due to invalid IL or missing references)
		//IL_066a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0672: Unknown result type (might be due to invalid IL or missing references)
		//IL_0680: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_06be: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06de: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0606: Unknown result type (might be due to invalid IL or missing references)
		//IL_060b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset objTypeOffset = ((_o.ObjType == null) ? default(StringOffset) : builder.CreateString(_o.ObjType));
		VectorOffset childrenOffset = default;
		if (_o.Children != null)
		{
			StringOffset[] array = new StringOffset[_o.Children.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = builder.CreateString(_o.Children[i]);
			}
			childrenOffset = CreateChildrenVector(builder, array);
		}
		VectorOffset referenceOffset = default;
		if (_o.Reference != null)
		{
			StringOffset[] array2 = new StringOffset[_o.Reference.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = builder.CreateString(_o.Reference[j]);
			}
			referenceOffset = CreateReferenceVector(builder, array2);
		}
		VectorOffset weakReferenceOffset = default;
		if (_o.WeakReference != null)
		{
			StringOffset[] array3 = new StringOffset[_o.WeakReference.Count];
			for (int k = 0; k < array3.Length; k++)
			{
				array3[k] = builder.CreateString(_o.WeakReference[k]);
			}
			weakReferenceOffset = CreateWeakReferenceVector(builder, array3);
		}
		StringOffset keyOffset = ((_o.Key == null) ? default(StringOffset) : builder.CreateString(_o.Key));
		VectorOffset bindSystemsOffset = default;
		if (_o.BindSystems != null)
		{
			ESystemModuleName[] data = _o.BindSystems.ToArray();
			bindSystemsOffset = CreateBindSystemsVector(builder, data);
		}
		StringOffset tidNameOffset = ((_o.TidName == null) ? default(StringOffset) : builder.CreateString(_o.TidName));
		VectorOffset specifiedOnlineStandaloneParentUidsOffset = default;
		if (_o.SpecifiedOnlineStandaloneParentUids != null)
		{
			StringOffset[] array4 = new StringOffset[_o.SpecifiedOnlineStandaloneParentUids.Count];
			for (int l = 0; l < array4.Length; l++)
			{
				array4[l] = builder.CreateString(_o.SpecifiedOnlineStandaloneParentUids[l]);
			}
			specifiedOnlineStandaloneParentUidsOffset = CreateSpecifiedOnlineStandaloneParentUidsVector(builder, array4);
		}
		StringOffset internalDestOffset = ((_o.InternalDest == null) ? default(StringOffset) : builder.CreateString(_o.InternalDest));
		Offset<ILevelPlayZaxis> levelPlayZaxisOffset = ((_o.LevelPlayZaxis == null) ? default(Offset<ILevelPlayZaxis>) : ILevelPlayZaxis.Pack(builder, _o.LevelPlayZaxis));
		VectorOffset enterInRangeActionsOffset = default;
		if (_o.EnterInRangeActions != null)
		{
			Offset<IActionInfo>[] array5 = new Offset<IActionInfo>[_o.EnterInRangeActions.Count];
			for (int m = 0; m < array5.Length; m++)
			{
				array5[m] = IActionInfo.Pack(builder, _o.EnterInRangeActions[m]);
			}
			enterInRangeActionsOffset = CreateEnterInRangeActionsVector(builder, array5);
		}
		VectorOffset levelPlayCloseActionsOffset = default;
		if (_o.LevelPlayCloseActions != null)
		{
			Offset<IActionInfo>[] array6 = new Offset<IActionInfo>[_o.LevelPlayCloseActions.Count];
			for (int n = 0; n < array6.Length; n++)
			{
				array6[n] = IActionInfo.Pack(builder, _o.LevelPlayCloseActions[n]);
			}
			levelPlayCloseActionsOffset = CreateLevelPlayCloseActionsVector(builder, array6);
		}
		Offset<ILevelPlayMark> levelPlayMarkOffset = ((_o.LevelPlayMark == null) ? default(Offset<ILevelPlayMark>) : ILevelPlayMark.Pack(builder, _o.LevelPlayMark));
		Offset<ILevelPlayTrack> levelPlayTrackOffset = ((_o.LevelPlayTrack == null) ? default(Offset<ILevelPlayTrack>) : ILevelPlayTrack.Pack(builder, _o.LevelPlayTrack));
		TLevelPlayReward levelPlayRewardConfig_type = ((_o.LevelPlayRewardConfig != null) ? _o.LevelPlayRewardConfig.Type : TLevelPlayReward.NONE);
		int levelPlayRewardConfigOffset = ((_o.LevelPlayRewardConfig != null) ? TLevelPlayRewardUnion.Pack(builder, _o.LevelPlayRewardConfig) : 0);
		TLevelPlayRefresh levelPlayRefreshConfig_type = ((_o.LevelPlayRefreshConfig != null) ? _o.LevelPlayRefreshConfig.Type : TLevelPlayRefresh.NONE);
		int levelPlayRefreshConfigOffset = ((_o.LevelPlayRefreshConfig != null) ? TLevelPlayRefreshUnion.Pack(builder, _o.LevelPlayRefreshConfig) : 0);
		Offset<ILevelPlayOpenCondition> levelPlayOpenConditionOffset = ((_o.LevelPlayOpenCondition == null) ? default(Offset<ILevelPlayOpenCondition>) : ILevelPlayOpenCondition.Pack(builder, _o.LevelPlayOpenCondition));
		Offset<ILevelPlayActive> levelPlayActiveOffset = ((_o.LevelPlayActive == null) ? default(Offset<ILevelPlayActive>) : ILevelPlayActive.Pack(builder, _o.LevelPlayActive));
		VectorOffset levelPlayOpenActionsOffset = default;
		if (_o.LevelPlayOpenActions != null)
		{
			Offset<IActionInfo>[] array7 = new Offset<IActionInfo>[_o.LevelPlayOpenActions.Count];
			for (int num = 0; num < array7.Length; num++)
			{
				array7[num] = IActionInfo.Pack(builder, _o.LevelPlayOpenActions[num]);
			}
			levelPlayOpenActionsOffset = CreateLevelPlayOpenActionsVector(builder, array7);
		}
		VectorOffset escActionsAfterDungeonCompletionOffset = default;
		if (_o.EscActionsAfterDungeonCompletion != null)
		{
			Offset<IActionInfo>[] array8 = new Offset<IActionInfo>[_o.EscActionsAfterDungeonCompletion.Count];
			for (int num2 = 0; num2 < array8.Length; num2++)
			{
				array8[num2] = IActionInfo.Pack(builder, _o.EscActionsAfterDungeonCompletion[num2]);
			}
			escActionsAfterDungeonCompletionOffset = CreateEscActionsAfterDungeonCompletionVector(builder, array8);
		}
		Offset<ILevelPlayExploratoryConfig> exploratoryConfigOffset = ((_o.ExploratoryConfig == null) ? default(Offset<ILevelPlayExploratoryConfig>) : ILevelPlayExploratoryConfig.Pack(builder, _o.ExploratoryConfig));
		VectorOffset referenceAllEntityOffset = default;
		if (_o.ReferenceAllEntity != null)
		{
			int[] data2 = _o.ReferenceAllEntity.ToArray();
			referenceAllEntityOffset = CreateReferenceAllEntityVector(builder, data2);
		}
		Offset<IBehaviorTree> treeOffset = ((_o.Tree == null) ? default(Offset<IBehaviorTree>) : IBehaviorTree.Pack(builder, _o.Tree));
		Offset<ILevelPlayFixProcessor> fixProcessorOffset = ((_o.FixProcessor == null) ? default(Offset<ILevelPlayFixProcessor>) : ILevelPlayFixProcessor.Pack(builder, _o.FixProcessor));
		Offset<IRangeAbsorbPhantom> rangeAbsorbPhantomOffset = ((_o.RangeAbsorbPhantom == null) ? default(Offset<IRangeAbsorbPhantom>) : IRangeAbsorbPhantom.Pack(builder, _o.RangeAbsorbPhantom));
		Offset<IRewardConfig> rewardConfigOffset = ((_o.RewardConfig == null) ? default(Offset<IRewardConfig>) : IRewardConfig.Pack(builder, _o.RewardConfig));
		Offset<ILevelPlayRecallConfig> recallConfigOffset = ((_o.RecallConfig == null) ? default(Offset<ILevelPlayRecallConfig>) : ILevelPlayRecallConfig.Pack(builder, _o.RecallConfig));
		Offset<IEntityRefSearchProp> entityRefSearchOffset = ((_o._EntityRefSearch == null) ? default(Offset<IEntityRefSearchProp>) : IEntityRefSearchProp.Pack(builder, _o._EntityRefSearch));
		VectorOffset highlightDataPathsOffset = default;
		if (_o._HighlightDataPaths != null)
		{
			StringOffset[] array9 = new StringOffset[_o._HighlightDataPaths.Count];
			for (int num3 = 0; num3 < array9.Length; num3++)
			{
				array9[num3] = builder.CreateString(_o._HighlightDataPaths[num3]);
			}
			highlightDataPathsOffset = Create_HighlightDataPathsVector(builder, array9);
		}
		StringOffset focusDataPathOffset = ((_o._FocusDataPath == null) ? default(StringOffset) : builder.CreateString(_o._FocusDataPath));
		return CreateILevelPlay(builder, objTypeOffset, childrenOffset, referenceOffset, weakReferenceOffset, _o.Id, keyOffset, _o.Type, _o.DecisionBtType, _o.PrefabId, bindSystemsOffset, tidNameOffset, _o.LevelId, _o.PackId, _o.InstanceId, _o.IsOnlineStandalone, specifiedOnlineStandaloneParentUidsOffset, _o.OnlineType, internalDestOffset, _o.LevelAdditiveId, _o.LevelAiTeamLevelId, levelPlayZaxisOffset, _o.LevelPlayEntityId, _o.EnterRadius, _o.LeaveRadius, _o.DelayRefresh, _o.DelayDestroy, _o.NotAllowHidedByGroup, _o.AutoRestoreTreeAddedPlayerBuff, enterInRangeActionsOffset, levelPlayCloseActionsOffset, levelPlayMarkOffset, levelPlayTrackOffset, levelPlayRewardConfig_type, levelPlayRewardConfigOffset, levelPlayRefreshConfig_type, levelPlayRefreshConfigOffset, levelPlayOpenConditionOffset, levelPlayActiveOffset, levelPlayOpenActionsOffset, escActionsAfterDungeonCompletionOffset, _o.ExploratoryDegree, exploratoryConfigOffset, referenceAllEntityOffset, treeOffset, fixProcessorOffset, _o.CustomIcon, _o.CustomTrackUiIcon, rangeAbsorbPhantomOffset, rewardConfigOffset, _o.IsTrackOnlyWhenQuestBind, recallConfigOffset, entityRefSearchOffset, highlightDataPathsOffset, focusDataPathOffset, _o.NullMask);
	}
}
