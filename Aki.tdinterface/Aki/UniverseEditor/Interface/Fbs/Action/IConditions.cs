using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IConditions : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string LogicOpType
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

	public int ConditionsLength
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

	public static IConditions GetRootAsIConditions(ByteBuffer _bb)
	{
		return GetRootAsIConditions(_bb, default);
	}

	public static IConditions GetRootAsIConditions(ByteBuffer _bb, IConditions obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IConditions __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetLogicOpTypeBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetLogicOpTypeArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public ICondition? Conditions(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(ICondition).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IConditions> CreateIConditions(FlatBufferBuilder builder, StringOffset LogicOpTypeOffset = default(StringOffset), VectorOffset ConditionsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddConditions(builder, ConditionsOffset);
		AddLogicOpType(builder, LogicOpTypeOffset);
		return EndIConditions(builder);
	}

	public static void StartIConditions(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddLogicOpType(FlatBufferBuilder builder, StringOffset logicOpTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, logicOpTypeOffset.Value, 0);
	}

	public static void AddConditions(FlatBufferBuilder builder, VectorOffset conditionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, conditionsOffset.Value, 0);
	}

	public static VectorOffset CreateConditionsVector(FlatBufferBuilder builder, Offset<ICondition>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionsVectorBlock(FlatBufferBuilder builder, Offset<ICondition>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ICondition>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ICondition>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ICondition>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ICondition>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartConditionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IConditions> EndIConditions(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IConditions>(builder.EndTable());
	}

	public IConditionsT UnPack()
	{
		IConditionsT conditionsT = new IConditionsT();
		UnPackTo(conditionsT);
		return conditionsT;
	}

	public void UnPackTo(IConditionsT _o)
	{
		_o.LogicOpType = LogicOpType;
		_o.Conditions = new List<IConditionT>();
		for (int i = 0; i < ConditionsLength; i++)
		{
			_o.Conditions.Add(Conditions(i).HasValue ? Conditions(i).Value.UnPack() : null);
		}
	}

	public static Offset<IConditions> Pack(FlatBufferBuilder builder, IConditionsT _o)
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
		StringOffset logicOpTypeOffset = ((_o.LogicOpType == null) ? default(StringOffset) : builder.CreateString(_o.LogicOpType));
		VectorOffset conditionsOffset = default;
		if (_o.Conditions != null)
		{
			Offset<ICondition>[] array = new Offset<ICondition>[_o.Conditions.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ICondition.Pack(builder, _o.Conditions[i]);
			}
			conditionsOffset = CreateConditionsVector(builder, array);
		}
		return CreateIConditions(builder, logicOpTypeOffset, conditionsOffset);
	}
}
