using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ICheckTargetBattleAttributeCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EChildQuest Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EChildQuest.DoInteract;
			}
			return (EChildQuest)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IConditionGroup? PreConditions
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public EConditionCount Count
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return EConditionCount.All;
			}
			return (EConditionCount)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int OptionTypeLength
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int OptionLength
	{
		get
		{
			int num = __p.__offset(12);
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

	public static ICheckTargetBattleAttributeCondition GetRootAsICheckTargetBattleAttributeCondition(ByteBuffer _bb)
	{
		return GetRootAsICheckTargetBattleAttributeCondition(_bb, default);
	}

	public static ICheckTargetBattleAttributeCondition GetRootAsICheckTargetBattleAttributeCondition(ByteBuffer _bb, ICheckTargetBattleAttributeCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckTargetBattleAttributeCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTargetBattleAttribute OptionType(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return TTargetBattleAttribute.NONE;
		}
		return (TTargetBattleAttribute)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TTargetBattleAttribute> GetOptionTypeBytes()
	{
		return __p.__vector_as_span<TTargetBattleAttribute>(10, 1);
	}

	public TTargetBattleAttribute[] GetOptionTypeArray()
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TTargetBattleAttribute[] array = new TTargetBattleAttribute[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TTargetBattleAttribute)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? Option<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public static Offset<ICheckTargetBattleAttributeCondition> CreateICheckTargetBattleAttributeCondition(FlatBufferBuilder builder, EChildQuest Type = EChildQuest.DoInteract, Offset<IConditionGroup> PreConditionsOffset = default(Offset<IConditionGroup>), EConditionCount Count = EConditionCount.All, VectorOffset Option_typeOffset = default(VectorOffset), VectorOffset OptionOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddOption(builder, OptionOffset);
		AddOptionType(builder, Option_typeOffset);
		AddPreConditions(builder, PreConditionsOffset);
		AddCount(builder, Count);
		AddType(builder, Type);
		return EndICheckTargetBattleAttributeCondition(builder);
	}

	public static void StartICheckTargetBattleAttributeCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, EChildQuest type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPreConditions(FlatBufferBuilder builder, Offset<IConditionGroup> preConditionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, preConditionsOffset.Value, 0);
	}

	public static void AddCount(FlatBufferBuilder builder, EConditionCount count)
	{
		builder.AddByte(2, (byte)count, (byte)0);
	}

	public static void AddOptionType(FlatBufferBuilder builder, VectorOffset optionTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, optionTypeOffset.Value, 0);
	}

	public static VectorOffset CreateOptionTypeVector(FlatBufferBuilder builder, TTargetBattleAttribute[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateOptionTypeVectorBlock(FlatBufferBuilder builder, TTargetBattleAttribute[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TTargetBattleAttribute>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOptionTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TTargetBattleAttribute> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TTargetBattleAttribute>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOptionTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TTargetBattleAttribute>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartOptionTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddOption(FlatBufferBuilder builder, VectorOffset optionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, optionOffset.Value, 0);
	}

	public static VectorOffset CreateOptionVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateOptionVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOptionVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOptionVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartOptionVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<ICheckTargetBattleAttributeCondition> EndICheckTargetBattleAttributeCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckTargetBattleAttributeCondition>(builder.EndTable());
	}

	public ICheckTargetBattleAttributeConditionT UnPack()
	{
		ICheckTargetBattleAttributeConditionT checkTargetBattleAttributeConditionT = new ICheckTargetBattleAttributeConditionT();
		UnPackTo(checkTargetBattleAttributeConditionT);
		return checkTargetBattleAttributeConditionT;
	}

	public void UnPackTo(ICheckTargetBattleAttributeConditionT _o)
	{
		_o.Type = Type;
		_o.PreConditions = (PreConditions.HasValue ? PreConditions.Value.UnPack() : null);
		_o.Count = Count;
		_o.Option = new List<TTargetBattleAttributeUnion>();
		for (int i = 0; i < OptionLength; i++)
		{
			TTargetBattleAttributeUnion tTargetBattleAttributeUnion = new TTargetBattleAttributeUnion();
			tTargetBattleAttributeUnion.Type = OptionType(i);
			switch (OptionType(i))
			{
			case TTargetBattleAttribute.ICheckMonsterBattleAttribute:
				tTargetBattleAttributeUnion.Value = (this.Option<ICheckMonsterBattleAttribute>(i).HasValue ? this.Option<ICheckMonsterBattleAttribute>(i).Value.UnPack() : null);
				break;
			case TTargetBattleAttribute.ICheckPlayerBattleAttribute:
				tTargetBattleAttributeUnion.Value = (this.Option<ICheckPlayerBattleAttribute>(i).HasValue ? this.Option<ICheckPlayerBattleAttribute>(i).Value.UnPack() : null);
				break;
			}
			_o.Option.Add(tTargetBattleAttributeUnion);
		}
	}

	public static Offset<ICheckTargetBattleAttributeCondition> Pack(FlatBufferBuilder builder, ICheckTargetBattleAttributeConditionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConditionGroup> preConditionsOffset = ((_o.PreConditions == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.PreConditions));
		VectorOffset option_typeOffset = default;
		if (_o.Option != null)
		{
			TTargetBattleAttribute[] array = new TTargetBattleAttribute[_o.Option.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _o.Option[i].Type;
			}
			option_typeOffset = CreateOptionTypeVector(builder, array);
		}
		VectorOffset optionOffset = default;
		if (_o.Option != null)
		{
			int[] array2 = new int[_o.Option.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = TTargetBattleAttributeUnion.Pack(builder, _o.Option[j]);
			}
			optionOffset = CreateOptionVector(builder, array2);
		}
		return CreateICheckTargetBattleAttributeCondition(builder, _o.Type, preConditionsOffset, _o.Count, option_typeOffset, optionOffset);
	}
}
