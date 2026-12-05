using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISequenceTrackControl : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETrackControlMode Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETrackControlMode.Sequence;
			}
			return (ETrackControlMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Sequence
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

	public int ControlPointsLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISequenceTrackControl GetRootAsISequenceTrackControl(ByteBuffer _bb)
	{
		return GetRootAsISequenceTrackControl(_bb, default);
	}

	public static ISequenceTrackControl GetRootAsISequenceTrackControl(ByteBuffer _bb, ISequenceTrackControl obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISequenceTrackControl __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetSequenceBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetSequenceArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public ISequenceTrackControlPoint? ControlPoints(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(ISequenceTrackControlPoint).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ISequenceTrackControl> CreateISequenceTrackControl(FlatBufferBuilder builder, ETrackControlMode Type = ETrackControlMode.Sequence, StringOffset SequenceOffset = default(StringOffset), VectorOffset ControlPointsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddControlPoints(builder, ControlPointsOffset);
		AddSequence(builder, SequenceOffset);
		AddType(builder, Type);
		return EndISequenceTrackControl(builder);
	}

	public static void StartISequenceTrackControl(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ETrackControlMode type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSequence(FlatBufferBuilder builder, StringOffset sequenceOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, sequenceOffset.Value, 0);
	}

	public static void AddControlPoints(FlatBufferBuilder builder, VectorOffset controlPointsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, controlPointsOffset.Value, 0);
	}

	public static VectorOffset CreateControlPointsVector(FlatBufferBuilder builder, Offset<ISequenceTrackControlPoint>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateControlPointsVectorBlock(FlatBufferBuilder builder, Offset<ISequenceTrackControlPoint>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ISequenceTrackControlPoint>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateControlPointsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ISequenceTrackControlPoint>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ISequenceTrackControlPoint>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateControlPointsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ISequenceTrackControlPoint>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartControlPointsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<ISequenceTrackControl> EndISequenceTrackControl(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISequenceTrackControl>(builder.EndTable());
	}

	public ISequenceTrackControlT UnPack()
	{
		ISequenceTrackControlT sequenceTrackControlT = new ISequenceTrackControlT();
		UnPackTo(sequenceTrackControlT);
		return sequenceTrackControlT;
	}

	public void UnPackTo(ISequenceTrackControlT _o)
	{
		_o.Type = Type;
		_o.Sequence = Sequence;
		_o.ControlPoints = new List<ISequenceTrackControlPointT>();
		for (int i = 0; i < ControlPointsLength; i++)
		{
			_o.ControlPoints.Add(ControlPoints(i).HasValue ? ControlPoints(i).Value.UnPack() : null);
		}
	}

	public static Offset<ISequenceTrackControl> Pack(FlatBufferBuilder builder, ISequenceTrackControlT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset sequenceOffset = ((_o.Sequence == null) ? default(StringOffset) : builder.CreateString(_o.Sequence));
		VectorOffset controlPointsOffset = default;
		if (_o.ControlPoints != null)
		{
			Offset<ISequenceTrackControlPoint>[] array = new Offset<ISequenceTrackControlPoint>[_o.ControlPoints.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ISequenceTrackControlPoint.Pack(builder, _o.ControlPoints[i]);
			}
			controlPointsOffset = CreateControlPointsVector(builder, array);
		}
		return CreateISequenceTrackControl(builder, _o.Type, sequenceOffset, controlPointsOffset);
	}
}
