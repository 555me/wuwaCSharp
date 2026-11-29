using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ILiftFloorSeqMarkConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string SequencePath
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

	public int FloorMarksLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ILiftFloorSeqMarkConfig GetRootAsILiftFloorSeqMarkConfig(ByteBuffer _bb)
	{
		return GetRootAsILiftFloorSeqMarkConfig(_bb, default);
	}

	public static ILiftFloorSeqMarkConfig GetRootAsILiftFloorSeqMarkConfig(ByteBuffer _bb, ILiftFloorSeqMarkConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILiftFloorSeqMarkConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetSequencePathBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetSequencePathArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public ILiftFloorSeqMark? FloorMarks(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(ILiftFloorSeqMark).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ILiftFloorSeqMarkConfig> CreateILiftFloorSeqMarkConfig(FlatBufferBuilder builder, StringOffset SequencePathOffset = default(StringOffset), VectorOffset FloorMarksOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddFloorMarks(builder, FloorMarksOffset);
		AddSequencePath(builder, SequencePathOffset);
		return EndILiftFloorSeqMarkConfig(builder);
	}

	public static void StartILiftFloorSeqMarkConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddSequencePath(FlatBufferBuilder builder, StringOffset sequencePathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, sequencePathOffset.Value, 0);
	}

	public static void AddFloorMarks(FlatBufferBuilder builder, VectorOffset floorMarksOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, floorMarksOffset.Value, 0);
	}

	public static VectorOffset CreateFloorMarksVector(FlatBufferBuilder builder, Offset<ILiftFloorSeqMark>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateFloorMarksVectorBlock(FlatBufferBuilder builder, Offset<ILiftFloorSeqMark>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ILiftFloorSeqMark>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateFloorMarksVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ILiftFloorSeqMark>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ILiftFloorSeqMark>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateFloorMarksVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ILiftFloorSeqMark>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartFloorMarksVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<ILiftFloorSeqMarkConfig> EndILiftFloorSeqMarkConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILiftFloorSeqMarkConfig>(builder.EndTable());
	}

	public ILiftFloorSeqMarkConfigT UnPack()
	{
		ILiftFloorSeqMarkConfigT liftFloorSeqMarkConfigT = new ILiftFloorSeqMarkConfigT();
		UnPackTo(liftFloorSeqMarkConfigT);
		return liftFloorSeqMarkConfigT;
	}

	public void UnPackTo(ILiftFloorSeqMarkConfigT _o)
	{
		_o.SequencePath = SequencePath;
		_o.FloorMarks = new List<ILiftFloorSeqMarkT>();
		for (int i = 0; i < FloorMarksLength; i++)
		{
			_o.FloorMarks.Add(FloorMarks(i).HasValue ? FloorMarks(i).Value.UnPack() : null);
		}
	}

	public static Offset<ILiftFloorSeqMarkConfig> Pack(FlatBufferBuilder builder, ILiftFloorSeqMarkConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset sequencePathOffset = ((_o.SequencePath == null) ? default(StringOffset) : builder.CreateString(_o.SequencePath));
		VectorOffset floorMarksOffset = default;
		if (_o.FloorMarks != null)
		{
			Offset<ILiftFloorSeqMark>[] array = new Offset<ILiftFloorSeqMark>[_o.FloorMarks.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ILiftFloorSeqMark.Pack(builder, _o.FloorMarks[i]);
			}
			floorMarksOffset = CreateFloorMarksVector(builder, array);
		}
		return CreateILiftFloorSeqMarkConfig(builder, sequencePathOffset, floorMarksOffset);
	}
}
