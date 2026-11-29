using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IBvbCardFilterGroup : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EVarConditionType GroupType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EVarConditionType.All;
			}
			return (EVarConditionType)__p.bb.Get(num + __p.bb_pos);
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

	public static IBvbCardFilterGroup GetRootAsIBvbCardFilterGroup(ByteBuffer _bb)
	{
		return GetRootAsIBvbCardFilterGroup(_bb, default);
	}

	public static IBvbCardFilterGroup GetRootAsIBvbCardFilterGroup(ByteBuffer _bb, IBvbCardFilterGroup obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBvbCardFilterGroup __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IBvbCardFilterBase_Union ConditionsType(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return IBvbCardFilterBase_Union.NONE;
		}
		return (IBvbCardFilterBase_Union)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<IBvbCardFilterBase_Union> GetConditionsTypeBytes()
	{
		return __p.__vector_as_span<IBvbCardFilterBase_Union>(6, 1);
	}

	public IBvbCardFilterBase_Union[] GetConditionsTypeArray()
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		IBvbCardFilterBase_Union[] array = new IBvbCardFilterBase_Union[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (IBvbCardFilterBase_Union)__p.bb.Get(num2 + i);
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

	public static Offset<IBvbCardFilterGroup> CreateIBvbCardFilterGroup(FlatBufferBuilder builder, EVarConditionType GroupType = EVarConditionType.All, VectorOffset Conditions_typeOffset = default(VectorOffset), VectorOffset ConditionsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddConditions(builder, ConditionsOffset);
		AddConditionsType(builder, Conditions_typeOffset);
		AddGroupType(builder, GroupType);
		return EndIBvbCardFilterGroup(builder);
	}

	public static void StartIBvbCardFilterGroup(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddGroupType(FlatBufferBuilder builder, EVarConditionType groupType)
	{
		builder.AddByte(0, (byte)groupType, (byte)0);
	}

	public static void AddConditionsType(FlatBufferBuilder builder, VectorOffset conditionsTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, conditionsTypeOffset.Value, 0);
	}

	public static VectorOffset CreateConditionsTypeVector(FlatBufferBuilder builder, IBvbCardFilterBase_Union[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionsTypeVectorBlock(FlatBufferBuilder builder, IBvbCardFilterBase_Union[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<IBvbCardFilterBase_Union>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionsTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<IBvbCardFilterBase_Union> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<IBvbCardFilterBase_Union>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionsTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<IBvbCardFilterBase_Union>(dataPtr, sizeInBytes);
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

	public static Offset<IBvbCardFilterGroup> EndIBvbCardFilterGroup(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBvbCardFilterGroup>(builder.EndTable());
	}

	public IBvbCardFilterGroupT UnPack()
	{
		IBvbCardFilterGroupT bvbCardFilterGroupT = new IBvbCardFilterGroupT();
		UnPackTo(bvbCardFilterGroupT);
		return bvbCardFilterGroupT;
	}

	public void UnPackTo(IBvbCardFilterGroupT _o)
	{
		_o.GroupType = GroupType;
		_o.Conditions = new List<IBvbCardFilterBase_UnionUnion>();
		for (int i = 0; i < ConditionsLength; i++)
		{
			IBvbCardFilterBase_UnionUnion bvbCardFilterBase_UnionUnion = new IBvbCardFilterBase_UnionUnion();
			bvbCardFilterBase_UnionUnion.Type = ConditionsType(i);
			switch (ConditionsType(i))
			{
			case IBvbCardFilterBase_Union.IBvbCardFilterBase:
				bvbCardFilterBase_UnionUnion.Value = (this.Conditions<IBvbCardFilterBase>(i).HasValue ? this.Conditions<IBvbCardFilterBase>(i).Value.UnPack() : null);
				break;
			case IBvbCardFilterBase_Union.IBvbCardFilterCompareCost:
				bvbCardFilterBase_UnionUnion.Value = (this.Conditions<IBvbCardFilterCompareCost>(i).HasValue ? this.Conditions<IBvbCardFilterCompareCost>(i).Value.UnPack() : null);
				break;
			case IBvbCardFilterBase_Union.IBvbCardFilterCompareCardType:
				bvbCardFilterBase_UnionUnion.Value = (this.Conditions<IBvbCardFilterCompareCardType>(i).HasValue ? this.Conditions<IBvbCardFilterCompareCardType>(i).Value.UnPack() : null);
				break;
			case IBvbCardFilterBase_Union.IBvbCardFilterCheckIsCore:
				bvbCardFilterBase_UnionUnion.Value = (this.Conditions<IBvbCardFilterCheckIsCore>(i).HasValue ? this.Conditions<IBvbCardFilterCheckIsCore>(i).Value.UnPack() : null);
				break;
			case IBvbCardFilterBase_Union.IBvbCardFilterCompareActiveSkillTag:
				bvbCardFilterBase_UnionUnion.Value = (this.Conditions<IBvbCardFilterCompareActiveSkillTag>(i).HasValue ? this.Conditions<IBvbCardFilterCompareActiveSkillTag>(i).Value.UnPack() : null);
				break;
			case IBvbCardFilterBase_Union.IBvbCardFilterCheckHasBattleFactor:
				bvbCardFilterBase_UnionUnion.Value = (this.Conditions<IBvbCardFilterCheckHasBattleFactor>(i).HasValue ? this.Conditions<IBvbCardFilterCheckHasBattleFactor>(i).Value.UnPack() : null);
				break;
			case IBvbCardFilterBase_Union.IBvbCardFilterCheckHasOptimalFactor:
				bvbCardFilterBase_UnionUnion.Value = (this.Conditions<IBvbCardFilterCheckHasOptimalFactor>(i).HasValue ? this.Conditions<IBvbCardFilterCheckHasOptimalFactor>(i).Value.UnPack() : null);
				break;
			case IBvbCardFilterBase_Union.IBvbCardFilterCheckIsCapableToEvolve:
				bvbCardFilterBase_UnionUnion.Value = (this.Conditions<IBvbCardFilterCheckIsCapableToEvolve>(i).HasValue ? this.Conditions<IBvbCardFilterCheckIsCapableToEvolve>(i).Value.UnPack() : null);
				break;
			}
			_o.Conditions.Add(bvbCardFilterBase_UnionUnion);
		}
	}

	public static Offset<IBvbCardFilterGroup> Pack(FlatBufferBuilder builder, IBvbCardFilterGroupT _o)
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
			IBvbCardFilterBase_Union[] array = new IBvbCardFilterBase_Union[_o.Conditions.Count];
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
				array2[j] = IBvbCardFilterBase_UnionUnion.Pack(builder, _o.Conditions[j]);
			}
			conditionsOffset = CreateConditionsVector(builder, array2);
		}
		return CreateIBvbCardFilterGroup(builder, _o.GroupType, conditions_typeOffset, conditionsOffset);
	}
}
