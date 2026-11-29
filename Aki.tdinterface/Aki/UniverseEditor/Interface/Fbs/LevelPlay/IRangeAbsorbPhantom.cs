using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IRangeAbsorbPhantom : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int PlayerActiveFuncRangeEntity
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

	public int AutoAbsorbRangeEntity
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

	public int IntervalKillNumberLength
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

	public float DelayTime
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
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

	public static IRangeAbsorbPhantom GetRootAsIRangeAbsorbPhantom(ByteBuffer _bb)
	{
		return GetRootAsIRangeAbsorbPhantom(_bb, default);
	}

	public static IRangeAbsorbPhantom GetRootAsIRangeAbsorbPhantom(ByteBuffer _bb, IRangeAbsorbPhantom obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRangeAbsorbPhantom __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int IntervalKillNumber(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetIntervalKillNumberBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetIntervalKillNumberArray()
	{
		return __p.__vector_as_array<int>(8);
	}

	public static Offset<IRangeAbsorbPhantom> CreateIRangeAbsorbPhantom(FlatBufferBuilder builder, int PlayerActiveFuncRangeEntity = 0, int AutoAbsorbRangeEntity = 0, VectorOffset IntervalKillNumberOffset = default(VectorOffset), float DelayTime = 0f, byte NullMask = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddDelayTime(builder, DelayTime);
		AddIntervalKillNumber(builder, IntervalKillNumberOffset);
		AddAutoAbsorbRangeEntity(builder, AutoAbsorbRangeEntity);
		AddPlayerActiveFuncRangeEntity(builder, PlayerActiveFuncRangeEntity);
		AddNullMask(builder, NullMask);
		return EndIRangeAbsorbPhantom(builder);
	}

	public static void StartIRangeAbsorbPhantom(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddPlayerActiveFuncRangeEntity(FlatBufferBuilder builder, int playerActiveFuncRangeEntity)
	{
		builder.AddInt(0, playerActiveFuncRangeEntity, 0);
	}

	public static void AddAutoAbsorbRangeEntity(FlatBufferBuilder builder, int autoAbsorbRangeEntity)
	{
		builder.AddInt(1, autoAbsorbRangeEntity, 0);
	}

	public static void AddIntervalKillNumber(FlatBufferBuilder builder, VectorOffset intervalKillNumberOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, intervalKillNumberOffset.Value, 0);
	}

	public static VectorOffset CreateIntervalKillNumberVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateIntervalKillNumberVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateIntervalKillNumberVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateIntervalKillNumberVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartIntervalKillNumberVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddDelayTime(FlatBufferBuilder builder, float delayTime)
	{
		builder.AddFloat(3, delayTime, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IRangeAbsorbPhantom> EndIRangeAbsorbPhantom(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRangeAbsorbPhantom>(builder.EndTable());
	}

	public IRangeAbsorbPhantomT UnPack()
	{
		IRangeAbsorbPhantomT rangeAbsorbPhantomT = new IRangeAbsorbPhantomT();
		UnPackTo(rangeAbsorbPhantomT);
		return rangeAbsorbPhantomT;
	}

	public void UnPackTo(IRangeAbsorbPhantomT _o)
	{
		_o.PlayerActiveFuncRangeEntity = PlayerActiveFuncRangeEntity;
		_o.AutoAbsorbRangeEntity = AutoAbsorbRangeEntity;
		_o.IntervalKillNumber = new List<int>();
		for (int i = 0; i < IntervalKillNumberLength; i++)
		{
			_o.IntervalKillNumber.Add(IntervalKillNumber(i));
		}
		_o.DelayTime = DelayTime;
		_o.NullMask = NullMask;
	}

	public static Offset<IRangeAbsorbPhantom> Pack(FlatBufferBuilder builder, IRangeAbsorbPhantomT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset intervalKillNumberOffset = default;
		if (_o.IntervalKillNumber != null)
		{
			int[] data = _o.IntervalKillNumber.ToArray();
			intervalKillNumberOffset = CreateIntervalKillNumberVector(builder, data);
		}
		return CreateIRangeAbsorbPhantom(builder, _o.PlayerActiveFuncRangeEntity, _o.AutoAbsorbRangeEntity, intervalKillNumberOffset, _o.DelayTime, _o.NullMask);
	}
}
