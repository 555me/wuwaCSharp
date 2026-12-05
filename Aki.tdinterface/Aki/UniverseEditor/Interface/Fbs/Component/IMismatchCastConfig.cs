using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IMismatchCastConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int MismatchSequenceLength
	{
		get
		{
			int num = __p.__offset(4);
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
			int num = __p.__offset(6);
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

	public static IMismatchCastConfig GetRootAsIMismatchCastConfig(ByteBuffer _bb)
	{
		return GetRootAsIMismatchCastConfig(_bb, default);
	}

	public static IMismatchCastConfig GetRootAsIMismatchCastConfig(ByteBuffer _bb, IMismatchCastConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMismatchCastConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IMismatchSequence? MismatchSequence(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return default(IMismatchSequence).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IMismatchCastConfig> CreateIMismatchCastConfig(FlatBufferBuilder builder, VectorOffset MismatchSequenceOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddMismatchSequence(builder, MismatchSequenceOffset);
		AddNullMask(builder, NullMask);
		return EndIMismatchCastConfig(builder);
	}

	public static void StartIMismatchCastConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddMismatchSequence(FlatBufferBuilder builder, VectorOffset mismatchSequenceOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, mismatchSequenceOffset.Value, 0);
	}

	public static VectorOffset CreateMismatchSequenceVector(FlatBufferBuilder builder, Offset<IMismatchSequence>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateMismatchSequenceVectorBlock(FlatBufferBuilder builder, Offset<IMismatchSequence>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IMismatchSequence>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMismatchSequenceVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IMismatchSequence>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IMismatchSequence>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMismatchSequenceVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IMismatchSequence>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartMismatchSequenceVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(1, nullMask, (byte)0);
	}

	public static Offset<IMismatchCastConfig> EndIMismatchCastConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMismatchCastConfig>(builder.EndTable());
	}

	public IMismatchCastConfigT UnPack()
	{
		IMismatchCastConfigT mismatchCastConfigT = new IMismatchCastConfigT();
		UnPackTo(mismatchCastConfigT);
		return mismatchCastConfigT;
	}

	public void UnPackTo(IMismatchCastConfigT _o)
	{
		_o.MismatchSequence = new List<IMismatchSequenceT>();
		for (int i = 0; i < MismatchSequenceLength; i++)
		{
			_o.MismatchSequence.Add(MismatchSequence(i).HasValue ? MismatchSequence(i).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IMismatchCastConfig> Pack(FlatBufferBuilder builder, IMismatchCastConfigT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset mismatchSequenceOffset = default;
		if (_o.MismatchSequence != null)
		{
			Offset<IMismatchSequence>[] array = new Offset<IMismatchSequence>[_o.MismatchSequence.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IMismatchSequence.Pack(builder, _o.MismatchSequence[i]);
			}
			mismatchSequenceOffset = CreateMismatchSequenceVector(builder, array);
		}
		return CreateIMismatchCastConfig(builder, mismatchSequenceOffset, _o.NullMask);
	}
}
