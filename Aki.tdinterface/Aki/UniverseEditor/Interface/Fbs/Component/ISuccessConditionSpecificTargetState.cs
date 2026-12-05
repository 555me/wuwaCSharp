using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISuccessConditionSpecificTargetState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETargetGearGroupSuccessCondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETargetGearGroupSuccessCondition.SameSpecificState;
			}
			return (ETargetGearGroupSuccessCondition)__p.bb.Get(num + __p.bb_pos);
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

	public static ISuccessConditionSpecificTargetState GetRootAsISuccessConditionSpecificTargetState(ByteBuffer _bb)
	{
		return GetRootAsISuccessConditionSpecificTargetState(_bb, default);
	}

	public static ISuccessConditionSpecificTargetState GetRootAsISuccessConditionSpecificTargetState(ByteBuffer _bb, ISuccessConditionSpecificTargetState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISuccessConditionSpecificTargetState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IEntityStateCondition? Conditions(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IEntityStateCondition).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ISuccessConditionSpecificTargetState> CreateISuccessConditionSpecificTargetState(FlatBufferBuilder builder, ETargetGearGroupSuccessCondition Type = ETargetGearGroupSuccessCondition.SameSpecificState, VectorOffset ConditionsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddConditions(builder, ConditionsOffset);
		AddType(builder, Type);
		return EndISuccessConditionSpecificTargetState(builder);
	}

	public static void StartISuccessConditionSpecificTargetState(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ETargetGearGroupSuccessCondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddConditions(FlatBufferBuilder builder, VectorOffset conditionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, conditionsOffset.Value, 0);
	}

	public static VectorOffset CreateConditionsVector(FlatBufferBuilder builder, Offset<IEntityStateCondition>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionsVectorBlock(FlatBufferBuilder builder, Offset<IEntityStateCondition>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IEntityStateCondition>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IEntityStateCondition>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IEntityStateCondition>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IEntityStateCondition>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartConditionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<ISuccessConditionSpecificTargetState> EndISuccessConditionSpecificTargetState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISuccessConditionSpecificTargetState>(builder.EndTable());
	}

	public ISuccessConditionSpecificTargetStateT UnPack()
	{
		ISuccessConditionSpecificTargetStateT successConditionSpecificTargetStateT = new ISuccessConditionSpecificTargetStateT();
		UnPackTo(successConditionSpecificTargetStateT);
		return successConditionSpecificTargetStateT;
	}

	public void UnPackTo(ISuccessConditionSpecificTargetStateT _o)
	{
		_o.Type = Type;
		_o.Conditions = new List<IEntityStateConditionT>();
		for (int i = 0; i < ConditionsLength; i++)
		{
			_o.Conditions.Add(Conditions(i).HasValue ? Conditions(i).Value.UnPack() : null);
		}
	}

	public static Offset<ISuccessConditionSpecificTargetState> Pack(FlatBufferBuilder builder, ISuccessConditionSpecificTargetStateT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset conditionsOffset = default;
		if (_o.Conditions != null)
		{
			Offset<IEntityStateCondition>[] array = new Offset<IEntityStateCondition>[_o.Conditions.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IEntityStateCondition.Pack(builder, _o.Conditions[i]);
			}
			conditionsOffset = CreateConditionsVector(builder, array);
		}
		return CreateISuccessConditionSpecificTargetState(builder, _o.Type, conditionsOffset);
	}
}
