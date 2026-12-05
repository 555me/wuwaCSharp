using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IVisibleConditionGroup : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int ConditionsTypeLength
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

	public static IVisibleConditionGroup GetRootAsIVisibleConditionGroup(ByteBuffer _bb)
	{
		return GetRootAsIVisibleConditionGroup(_bb, default);
	}

	public static IVisibleConditionGroup GetRootAsIVisibleConditionGroup(ByteBuffer _bb, IVisibleConditionGroup obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVisibleConditionGroup __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TVisibleCondition ConditionsType(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return TVisibleCondition.NONE;
		}
		return (TVisibleCondition)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TVisibleCondition> GetConditionsTypeBytes()
	{
		return __p.__vector_as_span<TVisibleCondition>(4, 1);
	}

	public TVisibleCondition[] GetConditionsTypeArray()
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TVisibleCondition[] array = new TVisibleCondition[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TVisibleCondition)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? Conditions<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public static Offset<IVisibleConditionGroup> CreateIVisibleConditionGroup(FlatBufferBuilder builder, VectorOffset Conditions_typeOffset = default(VectorOffset), VectorOffset ConditionsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddConditions(builder, ConditionsOffset);
		AddConditionsType(builder, Conditions_typeOffset);
		return EndIVisibleConditionGroup(builder);
	}

	public static void StartIVisibleConditionGroup(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddConditionsType(FlatBufferBuilder builder, VectorOffset conditionsTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, conditionsTypeOffset.Value, 0);
	}

	public static VectorOffset CreateConditionsTypeVector(FlatBufferBuilder builder, TVisibleCondition[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionsTypeVectorBlock(FlatBufferBuilder builder, TVisibleCondition[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TVisibleCondition>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionsTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TVisibleCondition> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TVisibleCondition>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionsTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TVisibleCondition>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartConditionsTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddConditions(FlatBufferBuilder builder, VectorOffset conditionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, conditionsOffset.Value, 0);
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

	public static Offset<IVisibleConditionGroup> EndIVisibleConditionGroup(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVisibleConditionGroup>(builder.EndTable());
	}

	public IVisibleConditionGroupT UnPack()
	{
		IVisibleConditionGroupT visibleConditionGroupT = new IVisibleConditionGroupT();
		UnPackTo(visibleConditionGroupT);
		return visibleConditionGroupT;
	}

	public void UnPackTo(IVisibleConditionGroupT _o)
	{
		_o.Conditions = new List<TVisibleConditionUnion>();
		for (int i = 0; i < ConditionsLength; i++)
		{
			TVisibleConditionUnion tVisibleConditionUnion = new TVisibleConditionUnion();
			tVisibleConditionUnion.Type = ConditionsType(i);
			switch (ConditionsType(i))
			{
			case TVisibleCondition.IClock:
				tVisibleConditionUnion.Value = (this.Conditions<IClock>(i).HasValue ? this.Conditions<IClock>(i).Value.UnPack() : null);
				break;
			case TVisibleCondition.ICompareVar:
				tVisibleConditionUnion.Value = (this.Conditions<ICompareVar>(i).HasValue ? this.Conditions<ICompareVar>(i).Value.UnPack() : null);
				break;
			case TVisibleCondition.IPreChildQuest:
				tVisibleConditionUnion.Value = (this.Conditions<IPreChildQuest>(i).HasValue ? this.Conditions<IPreChildQuest>(i).Value.UnPack() : null);
				break;
			case TVisibleCondition.IPreQuest:
				tVisibleConditionUnion.Value = (this.Conditions<IPreQuest>(i).HasValue ? this.Conditions<IPreQuest>(i).Value.UnPack() : null);
				break;
			case TVisibleCondition.ISeasonAndWeather:
				tVisibleConditionUnion.Value = (this.Conditions<ISeasonAndWeather>(i).HasValue ? this.Conditions<ISeasonAndWeather>(i).Value.UnPack() : null);
				break;
			case TVisibleCondition.ITargetEntityInvisible:
				tVisibleConditionUnion.Value = (this.Conditions<ITargetEntityInvisible>(i).HasValue ? this.Conditions<ITargetEntityInvisible>(i).Value.UnPack() : null);
				break;
			case TVisibleCondition.ITimePeriod:
				tVisibleConditionUnion.Value = (this.Conditions<ITimePeriod>(i).HasValue ? this.Conditions<ITimePeriod>(i).Value.UnPack() : null);
				break;
			case TVisibleCondition.IWeather:
				tVisibleConditionUnion.Value = (this.Conditions<IWeather>(i).HasValue ? this.Conditions<IWeather>(i).Value.UnPack() : null);
				break;
			}
			_o.Conditions.Add(tVisibleConditionUnion);
		}
	}

	public static Offset<IVisibleConditionGroup> Pack(FlatBufferBuilder builder, IVisibleConditionGroupT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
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
			TVisibleCondition[] array = new TVisibleCondition[_o.Conditions.Count];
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
				array2[j] = TVisibleConditionUnion.Pack(builder, _o.Conditions[j]);
			}
			conditionsOffset = CreateConditionsVector(builder, array2);
		}
		return CreateIVisibleConditionGroup(builder, conditions_typeOffset, conditionsOffset);
	}
}
