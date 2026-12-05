using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IFailureConditionSequentialState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETargetGearGroupFailureCondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETargetGearGroupFailureCondition.ArbitraryState;
			}
			return (ETargetGearGroupFailureCondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int OrderLength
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

	public static IFailureConditionSequentialState GetRootAsIFailureConditionSequentialState(ByteBuffer _bb)
	{
		return GetRootAsIFailureConditionSequentialState(_bb, default);
	}

	public static IFailureConditionSequentialState GetRootAsIFailureConditionSequentialState(ByteBuffer _bb, IFailureConditionSequentialState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFailureConditionSequentialState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int Order(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetOrderBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetOrderArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public static Offset<IFailureConditionSequentialState> CreateIFailureConditionSequentialState(FlatBufferBuilder builder, ETargetGearGroupFailureCondition Type = ETargetGearGroupFailureCondition.ArbitraryState, VectorOffset OrderOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddOrder(builder, OrderOffset);
		AddType(builder, Type);
		return EndIFailureConditionSequentialState(builder);
	}

	public static void StartIFailureConditionSequentialState(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ETargetGearGroupFailureCondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddOrder(FlatBufferBuilder builder, VectorOffset orderOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, orderOffset.Value, 0);
	}

	public static VectorOffset CreateOrderVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateOrderVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOrderVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOrderVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartOrderVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IFailureConditionSequentialState> EndIFailureConditionSequentialState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFailureConditionSequentialState>(builder.EndTable());
	}

	public IFailureConditionSequentialStateT UnPack()
	{
		IFailureConditionSequentialStateT failureConditionSequentialStateT = new IFailureConditionSequentialStateT();
		UnPackTo(failureConditionSequentialStateT);
		return failureConditionSequentialStateT;
	}

	public void UnPackTo(IFailureConditionSequentialStateT _o)
	{
		_o.Type = Type;
		_o.Order = new List<int>();
		for (int i = 0; i < OrderLength; i++)
		{
			_o.Order.Add(Order(i));
		}
	}

	public static Offset<IFailureConditionSequentialState> Pack(FlatBufferBuilder builder, IFailureConditionSequentialStateT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset orderOffset = default;
		if (_o.Order != null)
		{
			int[] data = _o.Order.ToArray();
			orderOffset = CreateOrderVector(builder, data);
		}
		return CreateIFailureConditionSequentialState(builder, _o.Type, orderOffset);
	}
}
