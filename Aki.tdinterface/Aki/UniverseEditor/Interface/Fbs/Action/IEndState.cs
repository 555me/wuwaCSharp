using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IEndState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int StayFlowMontageActorsLength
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

	public static IEndState GetRootAsIEndState(ByteBuffer _bb)
	{
		return GetRootAsIEndState(_bb, default);
	}

	public static IEndState GetRootAsIEndState(ByteBuffer _bb, IEndState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEndState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int StayFlowMontageActors(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetStayFlowMontageActorsBytes()
	{
		return __p.__vector_as_span<int>(4, 4);
	}

	public int[] GetStayFlowMontageActorsArray()
	{
		return __p.__vector_as_array<int>(4);
	}

	public static Offset<IEndState> CreateIEndState(FlatBufferBuilder builder, VectorOffset StayFlowMontageActorsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddStayFlowMontageActors(builder, StayFlowMontageActorsOffset);
		AddNullMask(builder, NullMask);
		return EndIEndState(builder);
	}

	public static void StartIEndState(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddStayFlowMontageActors(FlatBufferBuilder builder, VectorOffset stayFlowMontageActorsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, stayFlowMontageActorsOffset.Value, 0);
	}

	public static VectorOffset CreateStayFlowMontageActorsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateStayFlowMontageActorsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateStayFlowMontageActorsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateStayFlowMontageActorsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartStayFlowMontageActorsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(1, nullMask, (byte)0);
	}

	public static Offset<IEndState> EndIEndState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEndState>(builder.EndTable());
	}

	public IEndStateT UnPack()
	{
		IEndStateT endStateT = new IEndStateT();
		UnPackTo(endStateT);
		return endStateT;
	}

	public void UnPackTo(IEndStateT _o)
	{
		_o.StayFlowMontageActors = new List<int>();
		for (int i = 0; i < StayFlowMontageActorsLength; i++)
		{
			_o.StayFlowMontageActors.Add(StayFlowMontageActors(i));
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IEndState> Pack(FlatBufferBuilder builder, IEndStateT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset stayFlowMontageActorsOffset = default;
		if (_o.StayFlowMontageActors != null)
		{
			int[] data = _o.StayFlowMontageActors.ToArray();
			stayFlowMontageActorsOffset = CreateStayFlowMontageActorsVector(builder, data);
		}
		return CreateIEndState(builder, stayFlowMontageActorsOffset, _o.NullMask);
	}
}
