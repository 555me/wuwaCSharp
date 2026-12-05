using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Common;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.Match;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ITrampleComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IConditionGroup? Condition
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ITrampleRayDetection? RayDetectionCondition
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(ITrampleRayDetection).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IEntityMatch? Match
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IEntityMatch).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int MatchRoleOptionTypeLength
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int MatchRoleOptionLength
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public float DownTime
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float StayTime
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float UpTime
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public bool IsResetGear
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IEnterLeaveRadius? ShowLandTipRadius
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return null;
			}
			return default(IEnterLeaveRadius).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool StopTeleControlMove
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public TTrampleTipOption TrampleTipOptionType
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return TTrampleTipOption.NONE;
			}
			return (TTrampleTipOption)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int EnterActionsLength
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

	public int ExitActionsLength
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(36);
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

	public static ITrampleComponent GetRootAsITrampleComponent(ByteBuffer _bb)
	{
		return GetRootAsITrampleComponent(_bb, default);
	}

	public static ITrampleComponent GetRootAsITrampleComponent(ByteBuffer _bb, ITrampleComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITrampleComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TMatchRoleOption MatchRoleOptionType(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return TMatchRoleOption.NONE;
		}
		return (TMatchRoleOption)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TMatchRoleOption> GetMatchRoleOptionTypeBytes()
	{
		return __p.__vector_as_span<TMatchRoleOption>(12, 1);
	}

	public TMatchRoleOption[] GetMatchRoleOptionTypeArray()
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TMatchRoleOption[] array = new TMatchRoleOption[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TMatchRoleOption)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? MatchRoleOption<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public TTable? TrampleTipOption<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(30);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ICountDownTextTip TrampleTipOptionAsICountDownTextTip()
	{
		return this.TrampleTipOption<ICountDownTextTip>().Value;
	}

	public IMechaTrackCountDownTip TrampleTipOptionAsIMechaTrackCountDownTip()
	{
		return this.TrampleTipOption<IMechaTrackCountDownTip>().Value;
	}

	public IActionInfo? EnterActions(int j)
	{
		int num = __p.__offset(32);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IActionInfo? ExitActions(int j)
	{
		int num = __p.__offset(34);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ITrampleComponent> CreateITrampleComponent(FlatBufferBuilder builder, bool Disabled = false, Offset<IConditionGroup> ConditionOffset = default(Offset<IConditionGroup>), Offset<ITrampleRayDetection> RayDetectionConditionOffset = default(Offset<ITrampleRayDetection>), Offset<IEntityMatch> MatchOffset = default(Offset<IEntityMatch>), VectorOffset MatchRoleOption_typeOffset = default(VectorOffset), VectorOffset MatchRoleOptionOffset = default(VectorOffset), float DownTime = 0f, float StayTime = 0f, float UpTime = 0f, bool IsResetGear = false, Offset<IEnterLeaveRadius> ShowLandTipRadiusOffset = default(Offset<IEnterLeaveRadius>), bool StopTeleControlMove = false, TTrampleTipOption TrampleTipOption_type = TTrampleTipOption.NONE, int TrampleTipOptionOffset = 0, VectorOffset EnterActionsOffset = default(VectorOffset), VectorOffset ExitActionsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(17);
		AddExitActions(builder, ExitActionsOffset);
		AddEnterActions(builder, EnterActionsOffset);
		AddTrampleTipOption(builder, TrampleTipOptionOffset);
		AddShowLandTipRadius(builder, ShowLandTipRadiusOffset);
		AddUpTime(builder, UpTime);
		AddStayTime(builder, StayTime);
		AddDownTime(builder, DownTime);
		AddMatchRoleOption(builder, MatchRoleOptionOffset);
		AddMatchRoleOptionType(builder, MatchRoleOption_typeOffset);
		AddMatch(builder, MatchOffset);
		AddRayDetectionCondition(builder, RayDetectionConditionOffset);
		AddCondition(builder, ConditionOffset);
		AddNullMask(builder, NullMask);
		AddTrampleTipOptionType(builder, TrampleTipOption_type);
		AddStopTeleControlMove(builder, StopTeleControlMove);
		AddIsResetGear(builder, IsResetGear);
		AddDisabled(builder, Disabled);
		return EndITrampleComponent(builder);
	}

	public static void StartITrampleComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(17);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddCondition(FlatBufferBuilder builder, Offset<IConditionGroup> conditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, conditionOffset.Value, 0);
	}

	public static void AddRayDetectionCondition(FlatBufferBuilder builder, Offset<ITrampleRayDetection> rayDetectionConditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, rayDetectionConditionOffset.Value, 0);
	}

	public static void AddMatch(FlatBufferBuilder builder, Offset<IEntityMatch> matchOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, matchOffset.Value, 0);
	}

	public static void AddMatchRoleOptionType(FlatBufferBuilder builder, VectorOffset matchRoleOptionTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, matchRoleOptionTypeOffset.Value, 0);
	}

	public static VectorOffset CreateMatchRoleOptionTypeVector(FlatBufferBuilder builder, TMatchRoleOption[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchRoleOptionTypeVectorBlock(FlatBufferBuilder builder, TMatchRoleOption[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TMatchRoleOption>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchRoleOptionTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TMatchRoleOption> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TMatchRoleOption>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchRoleOptionTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TMatchRoleOption>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartMatchRoleOptionTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddMatchRoleOption(FlatBufferBuilder builder, VectorOffset matchRoleOptionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, matchRoleOptionOffset.Value, 0);
	}

	public static VectorOffset CreateMatchRoleOptionVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchRoleOptionVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchRoleOptionVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchRoleOptionVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartMatchRoleOptionVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddDownTime(FlatBufferBuilder builder, float downTime)
	{
		builder.AddFloat(6, downTime, 0.0);
	}

	public static void AddStayTime(FlatBufferBuilder builder, float stayTime)
	{
		builder.AddFloat(7, stayTime, 0.0);
	}

	public static void AddUpTime(FlatBufferBuilder builder, float upTime)
	{
		builder.AddFloat(8, upTime, 0.0);
	}

	public static void AddIsResetGear(FlatBufferBuilder builder, bool isResetGear)
	{
		builder.AddBool(9, isResetGear, false);
	}

	public static void AddShowLandTipRadius(FlatBufferBuilder builder, Offset<IEnterLeaveRadius> showLandTipRadiusOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(10, showLandTipRadiusOffset.Value, 0);
	}

	public static void AddStopTeleControlMove(FlatBufferBuilder builder, bool stopTeleControlMove)
	{
		builder.AddBool(11, stopTeleControlMove, false);
	}

	public static void AddTrampleTipOptionType(FlatBufferBuilder builder, TTrampleTipOption trampleTipOptionType)
	{
		builder.AddByte(12, (byte)trampleTipOptionType, (byte)0);
	}

	public static void AddTrampleTipOption(FlatBufferBuilder builder, int trampleTipOptionOffset)
	{
		builder.AddOffset(13, trampleTipOptionOffset, 0);
	}

	public static void AddEnterActions(FlatBufferBuilder builder, VectorOffset enterActionsOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(14, enterActionsOffset.Value, 0);
	}

	public static VectorOffset CreateEnterActionsVector(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateEnterActionsVectorBlock(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEnterActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActionInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEnterActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActionInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartEnterActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddExitActions(FlatBufferBuilder builder, VectorOffset exitActionsOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(15, exitActionsOffset.Value, 0);
	}

	public static VectorOffset CreateExitActionsVector(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateExitActionsVectorBlock(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateExitActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActionInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateExitActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActionInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartExitActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(16, nullMask, (byte)0);
	}

	public static Offset<ITrampleComponent> EndITrampleComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITrampleComponent>(builder.EndTable());
	}

	public ITrampleComponentT UnPack()
	{
		ITrampleComponentT trampleComponentT = new ITrampleComponentT();
		UnPackTo(trampleComponentT);
		return trampleComponentT;
	}

	public void UnPackTo(ITrampleComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.Condition = (Condition.HasValue ? Condition.Value.UnPack() : null);
		_o.RayDetectionCondition = (RayDetectionCondition.HasValue ? RayDetectionCondition.Value.UnPack() : null);
		_o.Match = (Match.HasValue ? Match.Value.UnPack() : null);
		_o.MatchRoleOption = new List<TMatchRoleOptionUnion>();
		for (int i = 0; i < MatchRoleOptionLength; i++)
		{
			TMatchRoleOptionUnion tMatchRoleOptionUnion = new TMatchRoleOptionUnion();
			tMatchRoleOptionUnion.Type = MatchRoleOptionType(i);
			switch (MatchRoleOptionType(i))
			{
			case TMatchRoleOption.IMatchAssistCharacterRole:
				tMatchRoleOptionUnion.Value = (this.MatchRoleOption<IMatchAssistCharacterRole>(i).HasValue ? this.MatchRoleOption<IMatchAssistCharacterRole>(i).Value.UnPack() : null);
				break;
			case TMatchRoleOption.IMatchPhantomRole:
				tMatchRoleOptionUnion.Value = (this.MatchRoleOption<IMatchPhantomRole>(i).HasValue ? this.MatchRoleOption<IMatchPhantomRole>(i).Value.UnPack() : null);
				break;
			case TMatchRoleOption.IMatchPlayerRole:
				tMatchRoleOptionUnion.Value = (this.MatchRoleOption<IMatchPlayerRole>(i).HasValue ? this.MatchRoleOption<IMatchPlayerRole>(i).Value.UnPack() : null);
				break;
			}
			_o.MatchRoleOption.Add(tMatchRoleOptionUnion);
		}
		_o.DownTime = DownTime;
		_o.StayTime = StayTime;
		_o.UpTime = UpTime;
		_o.IsResetGear = IsResetGear;
		_o.ShowLandTipRadius = (ShowLandTipRadius.HasValue ? ShowLandTipRadius.Value.UnPack() : null);
		_o.StopTeleControlMove = StopTeleControlMove;
		_o.TrampleTipOption = new TTrampleTipOptionUnion();
		_o.TrampleTipOption.Type = TrampleTipOptionType;
		switch (TrampleTipOptionType)
		{
		case TTrampleTipOption.ICountDownTextTip:
			_o.TrampleTipOption.Value = (this.TrampleTipOption<ICountDownTextTip>().HasValue ? this.TrampleTipOption<ICountDownTextTip>().Value.UnPack() : null);
			break;
		case TTrampleTipOption.IMechaTrackCountDownTip:
			_o.TrampleTipOption.Value = (this.TrampleTipOption<IMechaTrackCountDownTip>().HasValue ? this.TrampleTipOption<IMechaTrackCountDownTip>().Value.UnPack() : null);
			break;
		}
		_o.EnterActions = new List<IActionInfoT>();
		for (int j = 0; j < EnterActionsLength; j++)
		{
			_o.EnterActions.Add(EnterActions(j).HasValue ? EnterActions(j).Value.UnPack() : null);
		}
		_o.ExitActions = new List<IActionInfoT>();
		for (int k = 0; k < ExitActionsLength; k++)
		{
			_o.ExitActions.Add(ExitActions(k).HasValue ? ExitActions(k).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<ITrampleComponent> Pack(FlatBufferBuilder builder, ITrampleComponentT _o)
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
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConditionGroup> conditionOffset = ((_o.Condition == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.Condition));
		Offset<ITrampleRayDetection> rayDetectionConditionOffset = ((_o.RayDetectionCondition == null) ? default(Offset<ITrampleRayDetection>) : ITrampleRayDetection.Pack(builder, _o.RayDetectionCondition));
		Offset<IEntityMatch> matchOffset = ((_o.Match == null) ? default(Offset<IEntityMatch>) : IEntityMatch.Pack(builder, _o.Match));
		VectorOffset matchRoleOption_typeOffset = default;
		if (_o.MatchRoleOption != null)
		{
			TMatchRoleOption[] array = new TMatchRoleOption[_o.MatchRoleOption.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _o.MatchRoleOption[i].Type;
			}
			matchRoleOption_typeOffset = CreateMatchRoleOptionTypeVector(builder, array);
		}
		VectorOffset matchRoleOptionOffset = default;
		if (_o.MatchRoleOption != null)
		{
			int[] array2 = new int[_o.MatchRoleOption.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = TMatchRoleOptionUnion.Pack(builder, _o.MatchRoleOption[j]);
			}
			matchRoleOptionOffset = CreateMatchRoleOptionVector(builder, array2);
		}
		Offset<IEnterLeaveRadius> showLandTipRadiusOffset = ((_o.ShowLandTipRadius == null) ? default(Offset<IEnterLeaveRadius>) : IEnterLeaveRadius.Pack(builder, _o.ShowLandTipRadius));
		TTrampleTipOption trampleTipOption_type = ((_o.TrampleTipOption != null) ? _o.TrampleTipOption.Type : TTrampleTipOption.NONE);
		int trampleTipOptionOffset = ((_o.TrampleTipOption != null) ? TTrampleTipOptionUnion.Pack(builder, _o.TrampleTipOption) : 0);
		VectorOffset enterActionsOffset = default;
		if (_o.EnterActions != null)
		{
			Offset<IActionInfo>[] array3 = new Offset<IActionInfo>[_o.EnterActions.Count];
			for (int k = 0; k < array3.Length; k++)
			{
				array3[k] = IActionInfo.Pack(builder, _o.EnterActions[k]);
			}
			enterActionsOffset = CreateEnterActionsVector(builder, array3);
		}
		VectorOffset exitActionsOffset = default;
		if (_o.ExitActions != null)
		{
			Offset<IActionInfo>[] array4 = new Offset<IActionInfo>[_o.ExitActions.Count];
			for (int l = 0; l < array4.Length; l++)
			{
				array4[l] = IActionInfo.Pack(builder, _o.ExitActions[l]);
			}
			exitActionsOffset = CreateExitActionsVector(builder, array4);
		}
		return CreateITrampleComponent(builder, _o.Disabled, conditionOffset, rayDetectionConditionOffset, matchOffset, matchRoleOption_typeOffset, matchRoleOptionOffset, _o.DownTime, _o.StayTime, _o.UpTime, _o.IsResetGear, showLandTipRadiusOffset, _o.StopTeleControlMove, trampleTipOption_type, trampleTipOptionOffset, enterActionsOffset, exitActionsOffset, _o.NullMask);
	}
}
