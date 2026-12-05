using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IFailureStateTrigger : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int FailureConditionsTypeLength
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

	public int FailureConditionsLength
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

	public IOperationsAfterEntityGroupFailure? FailureOperations
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IOperationsAfterEntityGroupFailure).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFailureStateTrigger GetRootAsIFailureStateTrigger(ByteBuffer _bb)
	{
		return GetRootAsIFailureStateTrigger(_bb, default);
	}

	public static IFailureStateTrigger GetRootAsIFailureStateTrigger(ByteBuffer _bb, IFailureStateTrigger obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFailureStateTrigger __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TEntityGroupFailureCondition FailureConditionsType(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return TEntityGroupFailureCondition.NONE;
		}
		return (TEntityGroupFailureCondition)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TEntityGroupFailureCondition> GetFailureConditionsTypeBytes()
	{
		return __p.__vector_as_span<TEntityGroupFailureCondition>(4, 1);
	}

	public TEntityGroupFailureCondition[] GetFailureConditionsTypeArray()
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TEntityGroupFailureCondition[] array = new TEntityGroupFailureCondition[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TEntityGroupFailureCondition)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? FailureConditions<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public static Offset<IFailureStateTrigger> CreateIFailureStateTrigger(FlatBufferBuilder builder, VectorOffset FailureConditions_typeOffset = default(VectorOffset), VectorOffset FailureConditionsOffset = default(VectorOffset), Offset<IOperationsAfterEntityGroupFailure> FailureOperationsOffset = default(Offset<IOperationsAfterEntityGroupFailure>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddFailureOperations(builder, FailureOperationsOffset);
		AddFailureConditions(builder, FailureConditionsOffset);
		AddFailureConditionsType(builder, FailureConditions_typeOffset);
		return EndIFailureStateTrigger(builder);
	}

	public static void StartIFailureStateTrigger(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddFailureConditionsType(FlatBufferBuilder builder, VectorOffset failureConditionsTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, failureConditionsTypeOffset.Value, 0);
	}

	public static VectorOffset CreateFailureConditionsTypeVector(FlatBufferBuilder builder, TEntityGroupFailureCondition[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateFailureConditionsTypeVectorBlock(FlatBufferBuilder builder, TEntityGroupFailureCondition[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TEntityGroupFailureCondition>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateFailureConditionsTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TEntityGroupFailureCondition> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TEntityGroupFailureCondition>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateFailureConditionsTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TEntityGroupFailureCondition>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartFailureConditionsTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddFailureConditions(FlatBufferBuilder builder, VectorOffset failureConditionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, failureConditionsOffset.Value, 0);
	}

	public static VectorOffset CreateFailureConditionsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateFailureConditionsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateFailureConditionsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateFailureConditionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartFailureConditionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddFailureOperations(FlatBufferBuilder builder, Offset<IOperationsAfterEntityGroupFailure> failureOperationsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, failureOperationsOffset.Value, 0);
	}

	public static Offset<IFailureStateTrigger> EndIFailureStateTrigger(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFailureStateTrigger>(builder.EndTable());
	}

	public IFailureStateTriggerT UnPack()
	{
		IFailureStateTriggerT failureStateTriggerT = new IFailureStateTriggerT();
		UnPackTo(failureStateTriggerT);
		return failureStateTriggerT;
	}

	public void UnPackTo(IFailureStateTriggerT _o)
	{
		_o.FailureConditions = new List<TEntityGroupFailureConditionUnion>();
		for (int i = 0; i < FailureConditionsLength; i++)
		{
			TEntityGroupFailureConditionUnion tEntityGroupFailureConditionUnion = new TEntityGroupFailureConditionUnion();
			tEntityGroupFailureConditionUnion.Type = FailureConditionsType(i);
			switch (FailureConditionsType(i))
			{
			case TEntityGroupFailureCondition.IEntityGroupFailureArbitraryState:
				tEntityGroupFailureConditionUnion.Value = (this.FailureConditions<IEntityGroupFailureArbitraryState>(i).HasValue ? this.FailureConditions<IEntityGroupFailureArbitraryState>(i).Value.UnPack() : null);
				break;
			case TEntityGroupFailureCondition.IEntityGroupFailureSequentialState:
				tEntityGroupFailureConditionUnion.Value = (this.FailureConditions<IEntityGroupFailureSequentialState>(i).HasValue ? this.FailureConditions<IEntityGroupFailureSequentialState>(i).Value.UnPack() : null);
				break;
			}
			_o.FailureConditions.Add(tEntityGroupFailureConditionUnion);
		}
		_o.FailureOperations = (FailureOperations.HasValue ? FailureOperations.Value.UnPack() : null);
	}

	public static Offset<IFailureStateTrigger> Pack(FlatBufferBuilder builder, IFailureStateTriggerT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset failureConditions_typeOffset = default;
		if (_o.FailureConditions != null)
		{
			TEntityGroupFailureCondition[] array = new TEntityGroupFailureCondition[_o.FailureConditions.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _o.FailureConditions[i].Type;
			}
			failureConditions_typeOffset = CreateFailureConditionsTypeVector(builder, array);
		}
		VectorOffset failureConditionsOffset = default;
		if (_o.FailureConditions != null)
		{
			int[] array2 = new int[_o.FailureConditions.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = TEntityGroupFailureConditionUnion.Pack(builder, _o.FailureConditions[j]);
			}
			failureConditionsOffset = CreateFailureConditionsVector(builder, array2);
		}
		Offset<IOperationsAfterEntityGroupFailure> failureOperationsOffset = ((_o.FailureOperations == null) ? default(Offset<IOperationsAfterEntityGroupFailure>) : IOperationsAfterEntityGroupFailure.Pack(builder, _o.FailureOperations));
		return CreateIFailureStateTrigger(builder, failureConditions_typeOffset, failureConditionsOffset, failureOperationsOffset);
	}
}
