using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IEntityGroupFailureSequentialState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EEntityGroupFailureCondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EEntityGroupFailureCondition.SequentialState;
			}
			return (EEntityGroupFailureCondition)__p.bb.Get(num + __p.bb_pos);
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IEntityGroupFailureSequentialState GetRootAsIEntityGroupFailureSequentialState(ByteBuffer _bb)
	{
		return GetRootAsIEntityGroupFailureSequentialState(_bb, default);
	}

	public static IEntityGroupFailureSequentialState GetRootAsIEntityGroupFailureSequentialState(ByteBuffer _bb, IEntityGroupFailureSequentialState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityGroupFailureSequentialState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IEntityStateCondition? Order(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IEntityStateCondition).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IEntityGroupFailureSequentialState> CreateIEntityGroupFailureSequentialState(FlatBufferBuilder builder, EEntityGroupFailureCondition Type = EEntityGroupFailureCondition.SequentialState, VectorOffset OrderOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddOrder(builder, OrderOffset);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIEntityGroupFailureSequentialState(builder);
	}

	public static void StartIEntityGroupFailureSequentialState(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EEntityGroupFailureCondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddOrder(FlatBufferBuilder builder, VectorOffset orderOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, orderOffset.Value, 0);
	}

	public static VectorOffset CreateOrderVector(FlatBufferBuilder builder, Offset<IEntityStateCondition>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateOrderVectorBlock(FlatBufferBuilder builder, Offset<IEntityStateCondition>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IEntityStateCondition>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOrderVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IEntityStateCondition>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IEntityStateCondition>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOrderVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IEntityStateCondition>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartOrderVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IEntityGroupFailureSequentialState> EndIEntityGroupFailureSequentialState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEntityGroupFailureSequentialState>(builder.EndTable());
	}

	public IEntityGroupFailureSequentialStateT UnPack()
	{
		IEntityGroupFailureSequentialStateT entityGroupFailureSequentialStateT = new IEntityGroupFailureSequentialStateT();
		UnPackTo(entityGroupFailureSequentialStateT);
		return entityGroupFailureSequentialStateT;
	}

	public void UnPackTo(IEntityGroupFailureSequentialStateT _o)
	{
		_o.Type = Type;
		_o.Order = new List<IEntityStateConditionT>();
		for (int i = 0; i < OrderLength; i++)
		{
			_o.Order.Add(Order(i).HasValue ? Order(i).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IEntityGroupFailureSequentialState> Pack(FlatBufferBuilder builder, IEntityGroupFailureSequentialStateT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset orderOffset = default;
		if (_o.Order != null)
		{
			Offset<IEntityStateCondition>[] array = new Offset<IEntityStateCondition>[_o.Order.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IEntityStateCondition.Pack(builder, _o.Order[i]);
			}
			orderOffset = CreateOrderVector(builder, array);
		}
		return CreateIEntityGroupFailureSequentialState(builder, _o.Type, orderOffset, _o.NullMask);
	}
}
