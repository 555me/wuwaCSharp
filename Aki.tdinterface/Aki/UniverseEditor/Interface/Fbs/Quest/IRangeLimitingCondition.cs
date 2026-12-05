using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IRangeLimitingCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ERangeLimitingPriority Priority
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ERangeLimitingPriority.Low;
			}
			return (ERangeLimitingPriority)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IVectorInfo? Point
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int Range
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string RangeEffectPath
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

	public float OverRangeCountdown
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int WarningRange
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

	public bool RequiresSecondConfirmation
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

	public int RangeEntitiesLength
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int WarningRangeEntitiesLength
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

	public IWarningPreform? WarningPreform
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return null;
			}
			return default(IWarningPreform).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int AcceptableDungeonIdsLength
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool OnlyFailOnceOutsideDungeon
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(28);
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

	public static IRangeLimitingCondition GetRootAsIRangeLimitingCondition(ByteBuffer _bb)
	{
		return GetRootAsIRangeLimitingCondition(_bb, default);
	}

	public static IRangeLimitingCondition GetRootAsIRangeLimitingCondition(ByteBuffer _bb, IRangeLimitingCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRangeLimitingCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetRangeEffectPathBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetRangeEffectPathArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public int RangeEntities(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRangeEntitiesBytes()
	{
		return __p.__vector_as_span<int>(18, 4);
	}

	public int[] GetRangeEntitiesArray()
	{
		return __p.__vector_as_array<int>(18);
	}

	public int WarningRangeEntities(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetWarningRangeEntitiesBytes()
	{
		return __p.__vector_as_span<int>(20, 4);
	}

	public int[] GetWarningRangeEntitiesArray()
	{
		return __p.__vector_as_array<int>(20);
	}

	public int AcceptableDungeonIds(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetAcceptableDungeonIdsBytes()
	{
		return __p.__vector_as_span<int>(24, 4);
	}

	public int[] GetAcceptableDungeonIdsArray()
	{
		return __p.__vector_as_array<int>(24);
	}

	public static Offset<IRangeLimitingCondition> CreateIRangeLimitingCondition(FlatBufferBuilder builder, ERangeLimitingPriority Priority = ERangeLimitingPriority.Low, Offset<IVectorInfo> PointOffset = default(Offset<IVectorInfo>), int Range = 0, StringOffset RangeEffectPathOffset = default(StringOffset), float OverRangeCountdown = 0f, int WarningRange = 0, bool RequiresSecondConfirmation = false, VectorOffset RangeEntitiesOffset = default(VectorOffset), VectorOffset WarningRangeEntitiesOffset = default(VectorOffset), Offset<IWarningPreform> WarningPreformOffset = default(Offset<IWarningPreform>), VectorOffset AcceptableDungeonIdsOffset = default(VectorOffset), bool OnlyFailOnceOutsideDungeon = false, byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(13);
		AddAcceptableDungeonIds(builder, AcceptableDungeonIdsOffset);
		AddWarningPreform(builder, WarningPreformOffset);
		AddWarningRangeEntities(builder, WarningRangeEntitiesOffset);
		AddRangeEntities(builder, RangeEntitiesOffset);
		AddWarningRange(builder, WarningRange);
		AddOverRangeCountdown(builder, OverRangeCountdown);
		AddRangeEffectPath(builder, RangeEffectPathOffset);
		AddRange(builder, Range);
		AddPoint(builder, PointOffset);
		AddNullMask(builder, NullMask);
		AddOnlyFailOnceOutsideDungeon(builder, OnlyFailOnceOutsideDungeon);
		AddRequiresSecondConfirmation(builder, RequiresSecondConfirmation);
		AddPriority(builder, Priority);
		return EndIRangeLimitingCondition(builder);
	}

	public static void StartIRangeLimitingCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(13);
	}

	public static void AddPriority(FlatBufferBuilder builder, ERangeLimitingPriority priority)
	{
		builder.AddByte(0, (byte)priority, (byte)0);
	}

	public static void AddPoint(FlatBufferBuilder builder, Offset<IVectorInfo> pointOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, pointOffset.Value, 0);
	}

	public static void AddRange(FlatBufferBuilder builder, int range)
	{
		builder.AddInt(2, range, 0);
	}

	public static void AddRangeEffectPath(FlatBufferBuilder builder, StringOffset rangeEffectPathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, rangeEffectPathOffset.Value, 0);
	}

	public static void AddOverRangeCountdown(FlatBufferBuilder builder, float overRangeCountdown)
	{
		builder.AddFloat(4, overRangeCountdown, 0.0);
	}

	public static void AddWarningRange(FlatBufferBuilder builder, int warningRange)
	{
		builder.AddInt(5, warningRange, 0);
	}

	public static void AddRequiresSecondConfirmation(FlatBufferBuilder builder, bool requiresSecondConfirmation)
	{
		builder.AddBool(6, requiresSecondConfirmation, false);
	}

	public static void AddRangeEntities(FlatBufferBuilder builder, VectorOffset rangeEntitiesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, rangeEntitiesOffset.Value, 0);
	}

	public static VectorOffset CreateRangeEntitiesVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateRangeEntitiesVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRangeEntitiesVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRangeEntitiesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartRangeEntitiesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddWarningRangeEntities(FlatBufferBuilder builder, VectorOffset warningRangeEntitiesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(8, warningRangeEntitiesOffset.Value, 0);
	}

	public static VectorOffset CreateWarningRangeEntitiesVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateWarningRangeEntitiesVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateWarningRangeEntitiesVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateWarningRangeEntitiesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartWarningRangeEntitiesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddWarningPreform(FlatBufferBuilder builder, Offset<IWarningPreform> warningPreformOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(9, warningPreformOffset.Value, 0);
	}

	public static void AddAcceptableDungeonIds(FlatBufferBuilder builder, VectorOffset acceptableDungeonIdsOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(10, acceptableDungeonIdsOffset.Value, 0);
	}

	public static VectorOffset CreateAcceptableDungeonIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateAcceptableDungeonIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAcceptableDungeonIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAcceptableDungeonIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartAcceptableDungeonIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddOnlyFailOnceOutsideDungeon(FlatBufferBuilder builder, bool onlyFailOnceOutsideDungeon)
	{
		builder.AddBool(11, onlyFailOnceOutsideDungeon, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(12, nullMask, (byte)0);
	}

	public static Offset<IRangeLimitingCondition> EndIRangeLimitingCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRangeLimitingCondition>(builder.EndTable());
	}

	public IRangeLimitingConditionT UnPack()
	{
		IRangeLimitingConditionT rangeLimitingConditionT = new IRangeLimitingConditionT();
		UnPackTo(rangeLimitingConditionT);
		return rangeLimitingConditionT;
	}

	public void UnPackTo(IRangeLimitingConditionT _o)
	{
		_o.Priority = Priority;
		_o.Point = (Point.HasValue ? Point.Value.UnPack() : null);
		_o.Range = Range;
		_o.RangeEffectPath = RangeEffectPath;
		_o.OverRangeCountdown = OverRangeCountdown;
		_o.WarningRange = WarningRange;
		_o.RequiresSecondConfirmation = RequiresSecondConfirmation;
		_o.RangeEntities = new List<int>();
		for (int i = 0; i < RangeEntitiesLength; i++)
		{
			_o.RangeEntities.Add(RangeEntities(i));
		}
		_o.WarningRangeEntities = new List<int>();
		for (int j = 0; j < WarningRangeEntitiesLength; j++)
		{
			_o.WarningRangeEntities.Add(WarningRangeEntities(j));
		}
		_o.WarningPreform = (WarningPreform.HasValue ? WarningPreform.Value.UnPack() : null);
		_o.AcceptableDungeonIds = new List<int>();
		for (int k = 0; k < AcceptableDungeonIdsLength; k++)
		{
			_o.AcceptableDungeonIds.Add(AcceptableDungeonIds(k));
		}
		_o.OnlyFailOnceOutsideDungeon = OnlyFailOnceOutsideDungeon;
		_o.NullMask = NullMask;
	}

	public static Offset<IRangeLimitingCondition> Pack(FlatBufferBuilder builder, IRangeLimitingConditionT _o)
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
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> pointOffset = ((_o.Point == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Point));
		StringOffset rangeEffectPathOffset = ((_o.RangeEffectPath == null) ? default(StringOffset) : builder.CreateString(_o.RangeEffectPath));
		VectorOffset rangeEntitiesOffset = default;
		if (_o.RangeEntities != null)
		{
			int[] data = _o.RangeEntities.ToArray();
			rangeEntitiesOffset = CreateRangeEntitiesVector(builder, data);
		}
		VectorOffset warningRangeEntitiesOffset = default;
		if (_o.WarningRangeEntities != null)
		{
			int[] data2 = _o.WarningRangeEntities.ToArray();
			warningRangeEntitiesOffset = CreateWarningRangeEntitiesVector(builder, data2);
		}
		Offset<IWarningPreform> warningPreformOffset = ((_o.WarningPreform == null) ? default(Offset<IWarningPreform>) : IWarningPreform.Pack(builder, _o.WarningPreform));
		VectorOffset acceptableDungeonIdsOffset = default;
		if (_o.AcceptableDungeonIds != null)
		{
			int[] data3 = _o.AcceptableDungeonIds.ToArray();
			acceptableDungeonIdsOffset = CreateAcceptableDungeonIdsVector(builder, data3);
		}
		return CreateIRangeLimitingCondition(builder, _o.Priority, pointOffset, _o.Range, rangeEffectPathOffset, _o.OverRangeCountdown, _o.WarningRange, _o.RequiresSecondConfirmation, rangeEntitiesOffset, warningRangeEntitiesOffset, warningPreformOffset, acceptableDungeonIdsOffset, _o.OnlyFailOnceOutsideDungeon, _o.NullMask);
	}
}
