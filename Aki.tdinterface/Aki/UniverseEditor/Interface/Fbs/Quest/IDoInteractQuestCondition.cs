using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IDoInteractQuestCondition : IFlatbufferObject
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

	public int AddOptionsLength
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

	public static IDoInteractQuestCondition GetRootAsIDoInteractQuestCondition(ByteBuffer _bb)
	{
		return GetRootAsIDoInteractQuestCondition(_bb, default);
	}

	public static IDoInteractQuestCondition GetRootAsIDoInteractQuestCondition(ByteBuffer _bb, IDoInteractQuestCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDoInteractQuestCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IAddInteractOption? AddOptions(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IAddInteractOption).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IDoInteractQuestCondition> CreateIDoInteractQuestCondition(FlatBufferBuilder builder, EChildQuest Type = EChildQuest.DoInteract, Offset<IConditionGroup> PreConditionsOffset = default(Offset<IConditionGroup>), VectorOffset AddOptionsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddAddOptions(builder, AddOptionsOffset);
		AddPreConditions(builder, PreConditionsOffset);
		AddType(builder, Type);
		return EndIDoInteractQuestCondition(builder);
	}

	public static void StartIDoInteractQuestCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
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

	public static void AddAddOptions(FlatBufferBuilder builder, VectorOffset addOptionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, addOptionsOffset.Value, 0);
	}

	public static VectorOffset CreateAddOptionsVector(FlatBufferBuilder builder, Offset<IAddInteractOption>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateAddOptionsVectorBlock(FlatBufferBuilder builder, Offset<IAddInteractOption>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IAddInteractOption>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAddOptionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IAddInteractOption>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IAddInteractOption>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAddOptionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IAddInteractOption>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartAddOptionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IDoInteractQuestCondition> EndIDoInteractQuestCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDoInteractQuestCondition>(builder.EndTable());
	}

	public IDoInteractQuestConditionT UnPack()
	{
		IDoInteractQuestConditionT doInteractQuestConditionT = new IDoInteractQuestConditionT();
		UnPackTo(doInteractQuestConditionT);
		return doInteractQuestConditionT;
	}

	public void UnPackTo(IDoInteractQuestConditionT _o)
	{
		_o.Type = Type;
		_o.PreConditions = (PreConditions.HasValue ? PreConditions.Value.UnPack() : null);
		_o.AddOptions = new List<IAddInteractOptionT>();
		for (int i = 0; i < AddOptionsLength; i++)
		{
			_o.AddOptions.Add(AddOptions(i).HasValue ? AddOptions(i).Value.UnPack() : null);
		}
	}

	public static Offset<IDoInteractQuestCondition> Pack(FlatBufferBuilder builder, IDoInteractQuestConditionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConditionGroup> preConditionsOffset = ((_o.PreConditions == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.PreConditions));
		VectorOffset addOptionsOffset = default;
		if (_o.AddOptions != null)
		{
			Offset<IAddInteractOption>[] array = new Offset<IAddInteractOption>[_o.AddOptions.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IAddInteractOption.Pack(builder, _o.AddOptions[i]);
			}
			addOptionsOffset = CreateAddOptionsVector(builder, array);
		}
		return CreateIDoInteractQuestCondition(builder, _o.Type, preConditionsOffset, addOptionsOffset);
	}
}
