using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IQuestFailedCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ITimerConfig? Timer
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(ITimerConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ITimeRange? TimeRange
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ITimeRange).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool CanGiveUp
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string TidGiveUpText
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

	public string TidGiveUpConfirmText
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

	public bool IsTransferFailure
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsTeamDeathFailure
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsNonAiTeamDeathFailure
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsLeaveDungeonFailure
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int CheckDungeonFailureLength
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

	public IRangeLimitingCondition? RangeLimiting
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return null;
			}
			return default(IRangeLimitingCondition).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IEntityDistanceLimitingCondition? EntityDistanceLimiting
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return null;
			}
			return default(IEntityDistanceLimitingCondition).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IQuestFailedConditionEntityAlert? EntityAlert
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return null;
			}
			return default(IQuestFailedConditionEntityAlert).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IQuestFailedConditionEntityDeath? EntityDeathCondition
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return null;
			}
			return default(IQuestFailedConditionEntityDeath).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IQuestFailedConditionEntityState? EntityStateCondition
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return null;
			}
			return default(IQuestFailedConditionEntityState).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ISneakPlayCondition? SneakPlayCondition
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return null;
			}
			return default(ISneakPlayCondition).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IQuestFailedConditionPlayerMotionState? PlayerMotionStateCondition
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return null;
			}
			return default(IQuestFailedConditionPlayerMotionState).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IQuestFailedConditionPlayerMovementMode? PlayerMovementModeCondition
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return null;
			}
			return default(IQuestFailedConditionPlayerMovementMode).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ICheckDataLayer? CheckDataLayer
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return null;
			}
			return default(ICheckDataLayer).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IFailedTeleport? FailedTeleport
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return null;
			}
			return default(IFailedTeleport).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IAddTimeConfig? AddTimeConfig
	{
		get
		{
			int num = __p.__offset(44);
			if (num == 0)
			{
				return null;
			}
			return default(IAddTimeConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ICompareVarConditionInQuestFailed? CompareVar
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return null;
			}
			return default(ICompareVarConditionInQuestFailed).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IRecallFishingBoat? RecallVehicle
	{
		get
		{
			int num = __p.__offset(48);
			if (num == 0)
			{
				return null;
			}
			return default(IRecallFishingBoat).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool SwitchGameDifficulty
	{
		get
		{
			int num = __p.__offset(50);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(52);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IQuestFailedCondition GetRootAsIQuestFailedCondition(ByteBuffer _bb)
	{
		return GetRootAsIQuestFailedCondition(_bb, default);
	}

	public static IQuestFailedCondition GetRootAsIQuestFailedCondition(ByteBuffer _bb, IQuestFailedCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IQuestFailedCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTidGiveUpTextBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetTidGiveUpTextArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public Span<byte> GetTidGiveUpConfirmTextBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetTidGiveUpConfirmTextArray()
	{
		return __p.__vector_as_array<byte>(12);
	}

	public int CheckDungeonFailure(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetCheckDungeonFailureBytes()
	{
		return __p.__vector_as_span<int>(22, 4);
	}

	public int[] GetCheckDungeonFailureArray()
	{
		return __p.__vector_as_array<int>(22);
	}

	public static Offset<IQuestFailedCondition> CreateIQuestFailedCondition(FlatBufferBuilder builder, Offset<ITimerConfig> TimerOffset = default(Offset<ITimerConfig>), Offset<ITimeRange> TimeRangeOffset = default(Offset<ITimeRange>), bool CanGiveUp = false, StringOffset TidGiveUpTextOffset = default(StringOffset), StringOffset TidGiveUpConfirmTextOffset = default(StringOffset), bool IsTransferFailure = false, bool IsTeamDeathFailure = false, bool IsNonAiTeamDeathFailure = false, bool IsLeaveDungeonFailure = false, VectorOffset CheckDungeonFailureOffset = default(VectorOffset), Offset<IRangeLimitingCondition> RangeLimitingOffset = default(Offset<IRangeLimitingCondition>), Offset<IEntityDistanceLimitingCondition> EntityDistanceLimitingOffset = default(Offset<IEntityDistanceLimitingCondition>), Offset<IQuestFailedConditionEntityAlert> EntityAlertOffset = default(Offset<IQuestFailedConditionEntityAlert>), Offset<IQuestFailedConditionEntityDeath> EntityDeathConditionOffset = default(Offset<IQuestFailedConditionEntityDeath>), Offset<IQuestFailedConditionEntityState> EntityStateConditionOffset = default(Offset<IQuestFailedConditionEntityState>), Offset<ISneakPlayCondition> SneakPlayConditionOffset = default(Offset<ISneakPlayCondition>), Offset<IQuestFailedConditionPlayerMotionState> PlayerMotionStateConditionOffset = default(Offset<IQuestFailedConditionPlayerMotionState>), Offset<IQuestFailedConditionPlayerMovementMode> PlayerMovementModeConditionOffset = default(Offset<IQuestFailedConditionPlayerMovementMode>), Offset<ICheckDataLayer> CheckDataLayerOffset = default(Offset<ICheckDataLayer>), Offset<IFailedTeleport> FailedTeleportOffset = default(Offset<IFailedTeleport>), Offset<IAddTimeConfig> AddTimeConfigOffset = default(Offset<IAddTimeConfig>), Offset<ICompareVarConditionInQuestFailed> CompareVarOffset = default(Offset<ICompareVarConditionInQuestFailed>), Offset<IRecallFishingBoat> RecallVehicleOffset = default(Offset<IRecallFishingBoat>), bool SwitchGameDifficulty = false, byte NullMask = 0)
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
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(25);
		AddRecallVehicle(builder, RecallVehicleOffset);
		AddCompareVar(builder, CompareVarOffset);
		AddAddTimeConfig(builder, AddTimeConfigOffset);
		AddFailedTeleport(builder, FailedTeleportOffset);
		AddCheckDataLayer(builder, CheckDataLayerOffset);
		AddPlayerMovementModeCondition(builder, PlayerMovementModeConditionOffset);
		AddPlayerMotionStateCondition(builder, PlayerMotionStateConditionOffset);
		AddSneakPlayCondition(builder, SneakPlayConditionOffset);
		AddEntityStateCondition(builder, EntityStateConditionOffset);
		AddEntityDeathCondition(builder, EntityDeathConditionOffset);
		AddEntityAlert(builder, EntityAlertOffset);
		AddEntityDistanceLimiting(builder, EntityDistanceLimitingOffset);
		AddRangeLimiting(builder, RangeLimitingOffset);
		AddCheckDungeonFailure(builder, CheckDungeonFailureOffset);
		AddTidGiveUpConfirmText(builder, TidGiveUpConfirmTextOffset);
		AddTidGiveUpText(builder, TidGiveUpTextOffset);
		AddTimeRange(builder, TimeRangeOffset);
		AddTimer(builder, TimerOffset);
		AddNullMask(builder, NullMask);
		AddSwitchGameDifficulty(builder, SwitchGameDifficulty);
		AddIsLeaveDungeonFailure(builder, IsLeaveDungeonFailure);
		AddIsNonAiTeamDeathFailure(builder, IsNonAiTeamDeathFailure);
		AddIsTeamDeathFailure(builder, IsTeamDeathFailure);
		AddIsTransferFailure(builder, IsTransferFailure);
		AddCanGiveUp(builder, CanGiveUp);
		return EndIQuestFailedCondition(builder);
	}

	public static void StartIQuestFailedCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(25);
	}

	public static void AddTimer(FlatBufferBuilder builder, Offset<ITimerConfig> timerOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, timerOffset.Value, 0);
	}

	public static void AddTimeRange(FlatBufferBuilder builder, Offset<ITimeRange> timeRangeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, timeRangeOffset.Value, 0);
	}

	public static void AddCanGiveUp(FlatBufferBuilder builder, bool canGiveUp)
	{
		builder.AddBool(2, canGiveUp, false);
	}

	public static void AddTidGiveUpText(FlatBufferBuilder builder, StringOffset tidGiveUpTextOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, tidGiveUpTextOffset.Value, 0);
	}

	public static void AddTidGiveUpConfirmText(FlatBufferBuilder builder, StringOffset tidGiveUpConfirmTextOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, tidGiveUpConfirmTextOffset.Value, 0);
	}

	public static void AddIsTransferFailure(FlatBufferBuilder builder, bool isTransferFailure)
	{
		builder.AddBool(5, isTransferFailure, false);
	}

	public static void AddIsTeamDeathFailure(FlatBufferBuilder builder, bool isTeamDeathFailure)
	{
		builder.AddBool(6, isTeamDeathFailure, false);
	}

	public static void AddIsNonAiTeamDeathFailure(FlatBufferBuilder builder, bool isNonAiTeamDeathFailure)
	{
		builder.AddBool(7, isNonAiTeamDeathFailure, false);
	}

	public static void AddIsLeaveDungeonFailure(FlatBufferBuilder builder, bool isLeaveDungeonFailure)
	{
		builder.AddBool(8, isLeaveDungeonFailure, false);
	}

	public static void AddCheckDungeonFailure(FlatBufferBuilder builder, VectorOffset checkDungeonFailureOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(9, checkDungeonFailureOffset.Value, 0);
	}

	public static VectorOffset CreateCheckDungeonFailureVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateCheckDungeonFailureVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCheckDungeonFailureVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCheckDungeonFailureVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartCheckDungeonFailureVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddRangeLimiting(FlatBufferBuilder builder, Offset<IRangeLimitingCondition> rangeLimitingOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(10, rangeLimitingOffset.Value, 0);
	}

	public static void AddEntityDistanceLimiting(FlatBufferBuilder builder, Offset<IEntityDistanceLimitingCondition> entityDistanceLimitingOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(11, entityDistanceLimitingOffset.Value, 0);
	}

	public static void AddEntityAlert(FlatBufferBuilder builder, Offset<IQuestFailedConditionEntityAlert> entityAlertOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(12, entityAlertOffset.Value, 0);
	}

	public static void AddEntityDeathCondition(FlatBufferBuilder builder, Offset<IQuestFailedConditionEntityDeath> entityDeathConditionOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(13, entityDeathConditionOffset.Value, 0);
	}

	public static void AddEntityStateCondition(FlatBufferBuilder builder, Offset<IQuestFailedConditionEntityState> entityStateConditionOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(14, entityStateConditionOffset.Value, 0);
	}

	public static void AddSneakPlayCondition(FlatBufferBuilder builder, Offset<ISneakPlayCondition> sneakPlayConditionOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(15, sneakPlayConditionOffset.Value, 0);
	}

	public static void AddPlayerMotionStateCondition(FlatBufferBuilder builder, Offset<IQuestFailedConditionPlayerMotionState> playerMotionStateConditionOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(16, playerMotionStateConditionOffset.Value, 0);
	}

	public static void AddPlayerMovementModeCondition(FlatBufferBuilder builder, Offset<IQuestFailedConditionPlayerMovementMode> playerMovementModeConditionOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(17, playerMovementModeConditionOffset.Value, 0);
	}

	public static void AddCheckDataLayer(FlatBufferBuilder builder, Offset<ICheckDataLayer> checkDataLayerOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(18, checkDataLayerOffset.Value, 0);
	}

	public static void AddFailedTeleport(FlatBufferBuilder builder, Offset<IFailedTeleport> failedTeleportOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(19, failedTeleportOffset.Value, 0);
	}

	public static void AddAddTimeConfig(FlatBufferBuilder builder, Offset<IAddTimeConfig> addTimeConfigOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(20, addTimeConfigOffset.Value, 0);
	}

	public static void AddCompareVar(FlatBufferBuilder builder, Offset<ICompareVarConditionInQuestFailed> compareVarOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(21, compareVarOffset.Value, 0);
	}

	public static void AddRecallVehicle(FlatBufferBuilder builder, Offset<IRecallFishingBoat> recallVehicleOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(22, recallVehicleOffset.Value, 0);
	}

	public static void AddSwitchGameDifficulty(FlatBufferBuilder builder, bool switchGameDifficulty)
	{
		builder.AddBool(23, switchGameDifficulty, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(24, nullMask, (byte)0);
	}

	public static Offset<IQuestFailedCondition> EndIQuestFailedCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IQuestFailedCondition>(builder.EndTable());
	}

	public IQuestFailedConditionT UnPack()
	{
		IQuestFailedConditionT questFailedConditionT = new IQuestFailedConditionT();
		UnPackTo(questFailedConditionT);
		return questFailedConditionT;
	}

	public void UnPackTo(IQuestFailedConditionT _o)
	{
		_o.Timer = (Timer.HasValue ? Timer.Value.UnPack() : null);
		_o.TimeRange = (TimeRange.HasValue ? TimeRange.Value.UnPack() : null);
		_o.CanGiveUp = CanGiveUp;
		_o.TidGiveUpText = TidGiveUpText;
		_o.TidGiveUpConfirmText = TidGiveUpConfirmText;
		_o.IsTransferFailure = IsTransferFailure;
		_o.IsTeamDeathFailure = IsTeamDeathFailure;
		_o.IsNonAiTeamDeathFailure = IsNonAiTeamDeathFailure;
		_o.IsLeaveDungeonFailure = IsLeaveDungeonFailure;
		_o.CheckDungeonFailure = new List<int>();
		for (int i = 0; i < CheckDungeonFailureLength; i++)
		{
			_o.CheckDungeonFailure.Add(CheckDungeonFailure(i));
		}
		_o.RangeLimiting = (RangeLimiting.HasValue ? RangeLimiting.Value.UnPack() : null);
		_o.EntityDistanceLimiting = (EntityDistanceLimiting.HasValue ? EntityDistanceLimiting.Value.UnPack() : null);
		_o.EntityAlert = (EntityAlert.HasValue ? EntityAlert.Value.UnPack() : null);
		_o.EntityDeathCondition = (EntityDeathCondition.HasValue ? EntityDeathCondition.Value.UnPack() : null);
		_o.EntityStateCondition = (EntityStateCondition.HasValue ? EntityStateCondition.Value.UnPack() : null);
		_o.SneakPlayCondition = (SneakPlayCondition.HasValue ? SneakPlayCondition.Value.UnPack() : null);
		_o.PlayerMotionStateCondition = (PlayerMotionStateCondition.HasValue ? PlayerMotionStateCondition.Value.UnPack() : null);
		_o.PlayerMovementModeCondition = (PlayerMovementModeCondition.HasValue ? PlayerMovementModeCondition.Value.UnPack() : null);
		_o.CheckDataLayer = (CheckDataLayer.HasValue ? CheckDataLayer.Value.UnPack() : null);
		_o.FailedTeleport = (FailedTeleport.HasValue ? FailedTeleport.Value.UnPack() : null);
		_o.AddTimeConfig = (AddTimeConfig.HasValue ? AddTimeConfig.Value.UnPack() : null);
		_o.CompareVar = (CompareVar.HasValue ? CompareVar.Value.UnPack() : null);
		_o.RecallVehicle = (RecallVehicle.HasValue ? RecallVehicle.Value.UnPack() : null);
		_o.SwitchGameDifficulty = SwitchGameDifficulty;
		_o.NullMask = NullMask;
	}

	public static Offset<IQuestFailedCondition> Pack(FlatBufferBuilder builder, IQuestFailedConditionT _o)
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
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ITimerConfig> timerOffset = ((_o.Timer == null) ? default(Offset<ITimerConfig>) : ITimerConfig.Pack(builder, _o.Timer));
		Offset<ITimeRange> timeRangeOffset = ((_o.TimeRange == null) ? default(Offset<ITimeRange>) : ITimeRange.Pack(builder, _o.TimeRange));
		StringOffset tidGiveUpTextOffset = ((_o.TidGiveUpText == null) ? default(StringOffset) : builder.CreateString(_o.TidGiveUpText));
		StringOffset tidGiveUpConfirmTextOffset = ((_o.TidGiveUpConfirmText == null) ? default(StringOffset) : builder.CreateString(_o.TidGiveUpConfirmText));
		VectorOffset checkDungeonFailureOffset = default;
		if (_o.CheckDungeonFailure != null)
		{
			int[] data = _o.CheckDungeonFailure.ToArray();
			checkDungeonFailureOffset = CreateCheckDungeonFailureVector(builder, data);
		}
		Offset<IRangeLimitingCondition> rangeLimitingOffset = ((_o.RangeLimiting == null) ? default(Offset<IRangeLimitingCondition>) : IRangeLimitingCondition.Pack(builder, _o.RangeLimiting));
		Offset<IEntityDistanceLimitingCondition> entityDistanceLimitingOffset = ((_o.EntityDistanceLimiting == null) ? default(Offset<IEntityDistanceLimitingCondition>) : IEntityDistanceLimitingCondition.Pack(builder, _o.EntityDistanceLimiting));
		Offset<IQuestFailedConditionEntityAlert> entityAlertOffset = ((_o.EntityAlert == null) ? default(Offset<IQuestFailedConditionEntityAlert>) : IQuestFailedConditionEntityAlert.Pack(builder, _o.EntityAlert));
		Offset<IQuestFailedConditionEntityDeath> entityDeathConditionOffset = ((_o.EntityDeathCondition == null) ? default(Offset<IQuestFailedConditionEntityDeath>) : IQuestFailedConditionEntityDeath.Pack(builder, _o.EntityDeathCondition));
		Offset<IQuestFailedConditionEntityState> entityStateConditionOffset = ((_o.EntityStateCondition == null) ? default(Offset<IQuestFailedConditionEntityState>) : IQuestFailedConditionEntityState.Pack(builder, _o.EntityStateCondition));
		Offset<ISneakPlayCondition> sneakPlayConditionOffset = ((_o.SneakPlayCondition == null) ? default(Offset<ISneakPlayCondition>) : ISneakPlayCondition.Pack(builder, _o.SneakPlayCondition));
		Offset<IQuestFailedConditionPlayerMotionState> playerMotionStateConditionOffset = ((_o.PlayerMotionStateCondition == null) ? default(Offset<IQuestFailedConditionPlayerMotionState>) : IQuestFailedConditionPlayerMotionState.Pack(builder, _o.PlayerMotionStateCondition));
		Offset<IQuestFailedConditionPlayerMovementMode> playerMovementModeConditionOffset = ((_o.PlayerMovementModeCondition == null) ? default(Offset<IQuestFailedConditionPlayerMovementMode>) : IQuestFailedConditionPlayerMovementMode.Pack(builder, _o.PlayerMovementModeCondition));
		Offset<ICheckDataLayer> checkDataLayerOffset = ((_o.CheckDataLayer == null) ? default(Offset<ICheckDataLayer>) : ICheckDataLayer.Pack(builder, _o.CheckDataLayer));
		Offset<IFailedTeleport> failedTeleportOffset = ((_o.FailedTeleport == null) ? default(Offset<IFailedTeleport>) : IFailedTeleport.Pack(builder, _o.FailedTeleport));
		Offset<IAddTimeConfig> addTimeConfigOffset = ((_o.AddTimeConfig == null) ? default(Offset<IAddTimeConfig>) : IAddTimeConfig.Pack(builder, _o.AddTimeConfig));
		Offset<ICompareVarConditionInQuestFailed> compareVarOffset = ((_o.CompareVar == null) ? default(Offset<ICompareVarConditionInQuestFailed>) : ICompareVarConditionInQuestFailed.Pack(builder, _o.CompareVar));
		Offset<IRecallFishingBoat> recallVehicleOffset = ((_o.RecallVehicle == null) ? default(Offset<IRecallFishingBoat>) : IRecallFishingBoat.Pack(builder, _o.RecallVehicle));
		return CreateIQuestFailedCondition(builder, timerOffset, timeRangeOffset, _o.CanGiveUp, tidGiveUpTextOffset, tidGiveUpConfirmTextOffset, _o.IsTransferFailure, _o.IsTeamDeathFailure, _o.IsNonAiTeamDeathFailure, _o.IsLeaveDungeonFailure, checkDungeonFailureOffset, rangeLimitingOffset, entityDistanceLimitingOffset, entityAlertOffset, entityDeathConditionOffset, entityStateConditionOffset, sneakPlayConditionOffset, playerMotionStateConditionOffset, playerMovementModeConditionOffset, checkDataLayerOffset, failedTeleportOffset, addTimeConfigOffset, compareVarOffset, recallVehicleOffset, _o.SwitchGameDifficulty, _o.NullMask);
	}
}
