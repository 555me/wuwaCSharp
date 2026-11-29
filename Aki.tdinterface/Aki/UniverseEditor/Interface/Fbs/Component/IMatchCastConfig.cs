using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IMatchCastConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Time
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

	public string Spline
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

	public int MatchSequenceLength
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

	public string SpeedCurve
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

	public static IMatchCastConfig GetRootAsIMatchCastConfig(ByteBuffer _bb)
	{
		return GetRootAsIMatchCastConfig(_bb, default);
	}

	public static IMatchCastConfig GetRootAsIMatchCastConfig(ByteBuffer _bb, IMatchCastConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMatchCastConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetSplineBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetSplineArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public IMatchSequence? MatchSequence(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IMatchSequence).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetSpeedCurveBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetSpeedCurveArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public static Offset<IMatchCastConfig> CreateIMatchCastConfig(FlatBufferBuilder builder, int Time = 0, StringOffset SplineOffset = default(StringOffset), VectorOffset MatchSequenceOffset = default(VectorOffset), StringOffset SpeedCurveOffset = default(StringOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddSpeedCurve(builder, SpeedCurveOffset);
		AddMatchSequence(builder, MatchSequenceOffset);
		AddSpline(builder, SplineOffset);
		AddTime(builder, Time);
		AddNullMask(builder, NullMask);
		return EndIMatchCastConfig(builder);
	}

	public static void StartIMatchCastConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddTime(FlatBufferBuilder builder, int time)
	{
		builder.AddInt(0, time, 0);
	}

	public static void AddSpline(FlatBufferBuilder builder, StringOffset splineOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, splineOffset.Value, 0);
	}

	public static void AddMatchSequence(FlatBufferBuilder builder, VectorOffset matchSequenceOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, matchSequenceOffset.Value, 0);
	}

	public static VectorOffset CreateMatchSequenceVector(FlatBufferBuilder builder, Offset<IMatchSequence>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchSequenceVectorBlock(FlatBufferBuilder builder, Offset<IMatchSequence>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IMatchSequence>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchSequenceVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IMatchSequence>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IMatchSequence>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchSequenceVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IMatchSequence>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartMatchSequenceVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddSpeedCurve(FlatBufferBuilder builder, StringOffset speedCurveOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, speedCurveOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IMatchCastConfig> EndIMatchCastConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMatchCastConfig>(builder.EndTable());
	}

	public IMatchCastConfigT UnPack()
	{
		IMatchCastConfigT matchCastConfigT = new IMatchCastConfigT();
		UnPackTo(matchCastConfigT);
		return matchCastConfigT;
	}

	public void UnPackTo(IMatchCastConfigT _o)
	{
		_o.Time = Time;
		_o.Spline = Spline;
		_o.MatchSequence = new List<IMatchSequenceT>();
		for (int i = 0; i < MatchSequenceLength; i++)
		{
			_o.MatchSequence.Add(MatchSequence(i).HasValue ? MatchSequence(i).Value.UnPack() : null);
		}
		_o.SpeedCurve = SpeedCurve;
		_o.NullMask = NullMask;
	}

	public static Offset<IMatchCastConfig> Pack(FlatBufferBuilder builder, IMatchCastConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset splineOffset = ((_o.Spline == null) ? default(StringOffset) : builder.CreateString(_o.Spline));
		VectorOffset matchSequenceOffset = default;
		if (_o.MatchSequence != null)
		{
			Offset<IMatchSequence>[] array = new Offset<IMatchSequence>[_o.MatchSequence.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IMatchSequence.Pack(builder, _o.MatchSequence[i]);
			}
			matchSequenceOffset = CreateMatchSequenceVector(builder, array);
		}
		StringOffset speedCurveOffset = ((_o.SpeedCurve == null) ? default(StringOffset) : builder.CreateString(_o.SpeedCurve));
		return CreateIMatchCastConfig(builder, _o.Time, splineOffset, matchSequenceOffset, speedCurveOffset, _o.NullMask);
	}
}
