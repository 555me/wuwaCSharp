using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct ILevelPlayOpenCondition : IFlatbufferObject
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

	public bool DelayRefresh
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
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

	public static ILevelPlayOpenCondition GetRootAsILevelPlayOpenCondition(ByteBuffer _bb)
	{
		return GetRootAsILevelPlayOpenCondition(_bb, default);
	}

	public static ILevelPlayOpenCondition GetRootAsILevelPlayOpenCondition(ByteBuffer _bb, ILevelPlayOpenCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILevelPlayOpenCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TAccessQuestCondition ConditionsType(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return TAccessQuestCondition.NONE;
		}
		return (TAccessQuestCondition)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TAccessQuestCondition> GetConditionsTypeBytes()
	{
		return __p.__vector_as_span<TAccessQuestCondition>(6, 1);
	}

	public TAccessQuestCondition[] GetConditionsTypeArray()
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TAccessQuestCondition[] array = new TAccessQuestCondition[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TAccessQuestCondition)__p.bb.Get(num2 + i);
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

	public static Offset<ILevelPlayOpenCondition> CreateILevelPlayOpenCondition(FlatBufferBuilder builder, EConditionCount Type = EConditionCount.All, VectorOffset Conditions_typeOffset = default(VectorOffset), VectorOffset ConditionsOffset = default(VectorOffset), bool DelayRefresh = false, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddConditions(builder, ConditionsOffset);
		AddConditionsType(builder, Conditions_typeOffset);
		AddNullMask(builder, NullMask);
		AddDelayRefresh(builder, DelayRefresh);
		AddType(builder, Type);
		return EndILevelPlayOpenCondition(builder);
	}

	public static void StartILevelPlayOpenCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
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

	public static VectorOffset CreateConditionsTypeVector(FlatBufferBuilder builder, TAccessQuestCondition[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionsTypeVectorBlock(FlatBufferBuilder builder, TAccessQuestCondition[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TAccessQuestCondition>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionsTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TAccessQuestCondition> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TAccessQuestCondition>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionsTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TAccessQuestCondition>(dataPtr, sizeInBytes);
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

	public static void AddDelayRefresh(FlatBufferBuilder builder, bool delayRefresh)
	{
		builder.AddBool(3, delayRefresh, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<ILevelPlayOpenCondition> EndILevelPlayOpenCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILevelPlayOpenCondition>(builder.EndTable());
	}

	public ILevelPlayOpenConditionT UnPack()
	{
		ILevelPlayOpenConditionT levelPlayOpenConditionT = new ILevelPlayOpenConditionT();
		UnPackTo(levelPlayOpenConditionT);
		return levelPlayOpenConditionT;
	}

	public void UnPackTo(ILevelPlayOpenConditionT _o)
	{
		_o.Type = Type;
		_o.Conditions = new List<TAccessQuestConditionUnion>();
		for (int i = 0; i < ConditionsLength; i++)
		{
			TAccessQuestConditionUnion tAccessQuestConditionUnion = new TAccessQuestConditionUnion();
			tAccessQuestConditionUnion.Type = ConditionsType(i);
			switch (ConditionsType(i))
			{
			case TAccessQuestCondition.IDungeonQuestPreCondition:
				tAccessQuestConditionUnion.Value = (this.Conditions<IDungeonQuestPreCondition>(i).HasValue ? this.Conditions<IDungeonQuestPreCondition>(i).Value.UnPack() : null);
				break;
			case TAccessQuestCondition.IExploreLevelCondtion:
				tAccessQuestConditionUnion.Value = (this.Conditions<IExploreLevelCondtion>(i).HasValue ? this.Conditions<IExploreLevelCondtion>(i).Value.UnPack() : null);
				break;
			case TAccessQuestCondition.IFeatureCollectionLevelPreCondition:
				tAccessQuestConditionUnion.Value = (this.Conditions<IFeatureCollectionLevelPreCondition>(i).HasValue ? this.Conditions<IFeatureCollectionLevelPreCondition>(i).Value.UnPack() : null);
				break;
			case TAccessQuestCondition.IItemCondition:
				tAccessQuestConditionUnion.Value = (this.Conditions<IItemCondition>(i).HasValue ? this.Conditions<IItemCondition>(i).Value.UnPack() : null);
				break;
			case TAccessQuestCondition.IPreChildQuestCondtion:
				tAccessQuestConditionUnion.Value = (this.Conditions<IPreChildQuestCondtion>(i).HasValue ? this.Conditions<IPreChildQuestCondtion>(i).Value.UnPack() : null);
				break;
			case TAccessQuestCondition.IPreGenderCondtion:
				tAccessQuestConditionUnion.Value = (this.Conditions<IPreGenderCondtion>(i).HasValue ? this.Conditions<IPreGenderCondtion>(i).Value.UnPack() : null);
				break;
			case TAccessQuestCondition.IPreLevelPlayCondtion:
				tAccessQuestConditionUnion.Value = (this.Conditions<IPreLevelPlayCondtion>(i).HasValue ? this.Conditions<IPreLevelPlayCondtion>(i).Value.UnPack() : null);
				break;
			case TAccessQuestCondition.IPreQuestCondtion:
				tAccessQuestConditionUnion.Value = (this.Conditions<IPreQuestCondtion>(i).HasValue ? this.Conditions<IPreQuestCondtion>(i).Value.UnPack() : null);
				break;
			case TAccessQuestCondition.IReachAreaCondtion:
				tAccessQuestConditionUnion.Value = (this.Conditions<IReachAreaCondtion>(i).HasValue ? this.Conditions<IReachAreaCondtion>(i).Value.UnPack() : null);
				break;
			case TAccessQuestCondition.ISystemStateConditon:
				tAccessQuestConditionUnion.Value = (this.Conditions<ISystemStateConditon>(i).HasValue ? this.Conditions<ISystemStateConditon>(i).Value.UnPack() : null);
				break;
			case TAccessQuestCondition.IOpenDateConditon:
				tAccessQuestConditionUnion.Value = (this.Conditions<IOpenDateConditon>(i).HasValue ? this.Conditions<IOpenDateConditon>(i).Value.UnPack() : null);
				break;
			case TAccessQuestCondition.IMapThemedActivityReachRank:
				tAccessQuestConditionUnion.Value = (this.Conditions<IMapThemedActivityReachRank>(i).HasValue ? this.Conditions<IMapThemedActivityReachRank>(i).Value.UnPack() : null);
				break;
			}
			_o.Conditions.Add(tAccessQuestConditionUnion);
		}
		_o.DelayRefresh = DelayRefresh;
		_o.NullMask = NullMask;
	}

	public static Offset<ILevelPlayOpenCondition> Pack(FlatBufferBuilder builder, ILevelPlayOpenConditionT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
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
			TAccessQuestCondition[] array = new TAccessQuestCondition[_o.Conditions.Count];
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
				array2[j] = TAccessQuestConditionUnion.Pack(builder, _o.Conditions[j]);
			}
			conditionsOffset = CreateConditionsVector(builder, array2);
		}
		return CreateILevelPlayOpenCondition(builder, _o.Type, conditions_typeOffset, conditionsOffset, _o.DelayRefresh, _o.NullMask);
	}
}
