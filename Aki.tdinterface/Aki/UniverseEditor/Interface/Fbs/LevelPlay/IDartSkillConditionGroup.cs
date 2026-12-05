using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IDartSkillConditionGroup : IFlatbufferObject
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

	public static IDartSkillConditionGroup GetRootAsIDartSkillConditionGroup(ByteBuffer _bb)
	{
		return GetRootAsIDartSkillConditionGroup(_bb, default);
	}

	public static IDartSkillConditionGroup GetRootAsIDartSkillConditionGroup(ByteBuffer _bb, IDartSkillConditionGroup obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDartSkillConditionGroup __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TDartSkillCondition ConditionsType(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return TDartSkillCondition.NONE;
		}
		return (TDartSkillCondition)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TDartSkillCondition> GetConditionsTypeBytes()
	{
		return __p.__vector_as_span<TDartSkillCondition>(6, 1);
	}

	public TDartSkillCondition[] GetConditionsTypeArray()
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TDartSkillCondition[] array = new TDartSkillCondition[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TDartSkillCondition)__p.bb.Get(num2 + i);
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

	public static Offset<IDartSkillConditionGroup> CreateIDartSkillConditionGroup(FlatBufferBuilder builder, EConditionCount Type = EConditionCount.All, VectorOffset Conditions_typeOffset = default(VectorOffset), VectorOffset ConditionsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddConditions(builder, ConditionsOffset);
		AddConditionsType(builder, Conditions_typeOffset);
		AddType(builder, Type);
		return EndIDartSkillConditionGroup(builder);
	}

	public static void StartIDartSkillConditionGroup(FlatBufferBuilder builder)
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

	public static VectorOffset CreateConditionsTypeVector(FlatBufferBuilder builder, TDartSkillCondition[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionsTypeVectorBlock(FlatBufferBuilder builder, TDartSkillCondition[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TDartSkillCondition>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionsTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TDartSkillCondition> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TDartSkillCondition>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionsTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TDartSkillCondition>(dataPtr, sizeInBytes);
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

	public static Offset<IDartSkillConditionGroup> EndIDartSkillConditionGroup(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDartSkillConditionGroup>(builder.EndTable());
	}

	public IDartSkillConditionGroupT UnPack()
	{
		IDartSkillConditionGroupT dartSkillConditionGroupT = new IDartSkillConditionGroupT();
		UnPackTo(dartSkillConditionGroupT);
		return dartSkillConditionGroupT;
	}

	public void UnPackTo(IDartSkillConditionGroupT _o)
	{
		_o.Type = Type;
		_o.Conditions = new List<TDartSkillConditionUnion>();
		for (int i = 0; i < ConditionsLength; i++)
		{
			TDartSkillConditionUnion tDartSkillConditionUnion = new TDartSkillConditionUnion();
			tDartSkillConditionUnion.Type = ConditionsType(i);
			switch (ConditionsType(i))
			{
			case TDartSkillCondition.IBehindScoreGeCondition:
				tDartSkillConditionUnion.Value = (this.Conditions<IBehindScoreGeCondition>(i).HasValue ? this.Conditions<IBehindScoreGeCondition>(i).Value.UnPack() : null);
				break;
			case TDartSkillCondition.IBehindScoreLeCondition:
				tDartSkillConditionUnion.Value = (this.Conditions<IBehindScoreLeCondition>(i).HasValue ? this.Conditions<IBehindScoreLeCondition>(i).Value.UnPack() : null);
				break;
			case TDartSkillCondition.IFirstRoundsCondition:
				tDartSkillConditionUnion.Value = (this.Conditions<IFirstRoundsCondition>(i).HasValue ? this.Conditions<IFirstRoundsCondition>(i).Value.UnPack() : null);
				break;
			case TDartSkillCondition.IRemainScoreCanWinCondition:
				tDartSkillConditionUnion.Value = (this.Conditions<IRemainScoreCanWinCondition>(i).HasValue ? this.Conditions<IRemainScoreCanWinCondition>(i).Value.UnPack() : null);
				break;
			case TDartSkillCondition.IRemainScoreGeCondition:
				tDartSkillConditionUnion.Value = (this.Conditions<IRemainScoreGeCondition>(i).HasValue ? this.Conditions<IRemainScoreGeCondition>(i).Value.UnPack() : null);
				break;
			case TDartSkillCondition.IRemainScoreLeCondition:
				tDartSkillConditionUnion.Value = (this.Conditions<IRemainScoreLeCondition>(i).HasValue ? this.Conditions<IRemainScoreLeCondition>(i).Value.UnPack() : null);
				break;
			case TDartSkillCondition.IRoundIndexCondition:
				tDartSkillConditionUnion.Value = (this.Conditions<IRoundIndexCondition>(i).HasValue ? this.Conditions<IRoundIndexCondition>(i).Value.UnPack() : null);
				break;
			}
			_o.Conditions.Add(tDartSkillConditionUnion);
		}
	}

	public static Offset<IDartSkillConditionGroup> Pack(FlatBufferBuilder builder, IDartSkillConditionGroupT _o)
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
			TDartSkillCondition[] array = new TDartSkillCondition[_o.Conditions.Count];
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
				array2[j] = TDartSkillConditionUnion.Pack(builder, _o.Conditions[j]);
			}
			conditionsOffset = CreateConditionsVector(builder, array2);
		}
		return CreateIDartSkillConditionGroup(builder, _o.Type, conditions_typeOffset, conditionsOffset);
	}
}
