using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct ITrapDefenseSpawnMonsterConditionGroup : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EConditionCount Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EConditionCount.All;
			}
			return (EConditionCount)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ConditionsTypeLength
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

	public int ConditionsLength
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

	public static ITrapDefenseSpawnMonsterConditionGroup GetRootAsITrapDefenseSpawnMonsterConditionGroup(ByteBuffer _bb)
	{
		return GetRootAsITrapDefenseSpawnMonsterConditionGroup(_bb, default);
	}

	public static ITrapDefenseSpawnMonsterConditionGroup GetRootAsITrapDefenseSpawnMonsterConditionGroup(ByteBuffer _bb, ITrapDefenseSpawnMonsterConditionGroup obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITrapDefenseSpawnMonsterConditionGroup __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTrapDefenseSpawnMonsterCondition ConditionsType(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return TTrapDefenseSpawnMonsterCondition.NONE;
		}
		return (TTrapDefenseSpawnMonsterCondition)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TTrapDefenseSpawnMonsterCondition> GetConditionsTypeBytes()
	{
		return __p.__vector_as_span<TTrapDefenseSpawnMonsterCondition>(6, 1);
	}

	public TTrapDefenseSpawnMonsterCondition[] GetConditionsTypeArray()
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TTrapDefenseSpawnMonsterCondition[] array = new TTrapDefenseSpawnMonsterCondition[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TTrapDefenseSpawnMonsterCondition)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? Conditions<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public static Offset<ITrapDefenseSpawnMonsterConditionGroup> CreateITrapDefenseSpawnMonsterConditionGroup(FlatBufferBuilder builder, EConditionCount Type = EConditionCount.All, VectorOffset Conditions_typeOffset = default(VectorOffset), VectorOffset ConditionsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddConditions(builder, ConditionsOffset);
		AddConditionsType(builder, Conditions_typeOffset);
		AddType(builder, Type);
		return EndITrapDefenseSpawnMonsterConditionGroup(builder);
	}

	public static void StartITrapDefenseSpawnMonsterConditionGroup(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EConditionCount type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddConditionsType(FlatBufferBuilder builder, VectorOffset conditionsTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, conditionsTypeOffset.Value, 0);
	}

	public static VectorOffset CreateConditionsTypeVector(FlatBufferBuilder builder, TTrapDefenseSpawnMonsterCondition[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionsTypeVectorBlock(FlatBufferBuilder builder, TTrapDefenseSpawnMonsterCondition[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TTrapDefenseSpawnMonsterCondition>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionsTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TTrapDefenseSpawnMonsterCondition> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TTrapDefenseSpawnMonsterCondition>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionsTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TTrapDefenseSpawnMonsterCondition>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartConditionsTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddConditions(FlatBufferBuilder builder, VectorOffset conditionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, conditionsOffset.Value, 0);
	}

	public static VectorOffset CreateConditionsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartConditionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<ITrapDefenseSpawnMonsterConditionGroup> EndITrapDefenseSpawnMonsterConditionGroup(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITrapDefenseSpawnMonsterConditionGroup>(builder.EndTable());
	}

	public ITrapDefenseSpawnMonsterConditionGroupT UnPack()
	{
		ITrapDefenseSpawnMonsterConditionGroupT trapDefenseSpawnMonsterConditionGroupT = new ITrapDefenseSpawnMonsterConditionGroupT();
		UnPackTo(trapDefenseSpawnMonsterConditionGroupT);
		return trapDefenseSpawnMonsterConditionGroupT;
	}

	public void UnPackTo(ITrapDefenseSpawnMonsterConditionGroupT _o)
	{
		_o.Type = Type;
		_o.Conditions = new List<TTrapDefenseSpawnMonsterConditionUnion>();
		for (int i = 0; i < ConditionsLength; i++)
		{
			TTrapDefenseSpawnMonsterConditionUnion tTrapDefenseSpawnMonsterConditionUnion = new TTrapDefenseSpawnMonsterConditionUnion();
			tTrapDefenseSpawnMonsterConditionUnion.Type = ConditionsType(i);
			switch (ConditionsType(i))
			{
			case TTrapDefenseSpawnMonsterCondition.ITrapDefenseSpawnMonsterConditionAllOpenedIsCompletion:
				tTrapDefenseSpawnMonsterConditionUnion.Value = (this.Conditions<ITrapDefenseSpawnMonsterConditionAllOpenedIsCompletion>(i).HasValue ? this.Conditions<ITrapDefenseSpawnMonsterConditionAllOpenedIsCompletion>(i).Value.UnPack() : null);
				break;
			case TTrapDefenseSpawnMonsterCondition.ITrapDefenseSpawnMonsterConditionCompleted:
				tTrapDefenseSpawnMonsterConditionUnion.Value = (this.Conditions<ITrapDefenseSpawnMonsterConditionCompleted>(i).HasValue ? this.Conditions<ITrapDefenseSpawnMonsterConditionCompleted>(i).Value.UnPack() : null);
				break;
			case TTrapDefenseSpawnMonsterCondition.ITrapDefenseSpawnMonsterConditionOpen:
				tTrapDefenseSpawnMonsterConditionUnion.Value = (this.Conditions<ITrapDefenseSpawnMonsterConditionOpen>(i).HasValue ? this.Conditions<ITrapDefenseSpawnMonsterConditionOpen>(i).Value.UnPack() : null);
				break;
			}
			_o.Conditions.Add(tTrapDefenseSpawnMonsterConditionUnion);
		}
	}

	public static Offset<ITrapDefenseSpawnMonsterConditionGroup> Pack(FlatBufferBuilder builder, ITrapDefenseSpawnMonsterConditionGroupT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset conditions_typeOffset = default;
		if (_o.Conditions != null)
		{
			TTrapDefenseSpawnMonsterCondition[] array = new TTrapDefenseSpawnMonsterCondition[_o.Conditions.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _o.Conditions[i].Type;
			}
			conditions_typeOffset = CreateConditionsTypeVector(builder, array);
		}
		VectorOffset conditionsOffset = default;
		if (_o.Conditions != null)
		{
			int[] array2 = new int[_o.Conditions.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = TTrapDefenseSpawnMonsterConditionUnion.Pack(builder, _o.Conditions[j]);
			}
			conditionsOffset = CreateConditionsVector(builder, array2);
		}
		return CreateITrapDefenseSpawnMonsterConditionGroup(builder, _o.Type, conditions_typeOffset, conditionsOffset);
	}
}
