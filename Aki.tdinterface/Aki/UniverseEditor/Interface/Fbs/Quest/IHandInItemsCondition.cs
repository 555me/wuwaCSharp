using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IHandInItemsCondition : IFlatbufferObject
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

	public IHandInItems? HandInItems
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IHandInItems).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int ItemVarsTypeLength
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

	public int ItemVarsLength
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

	public IAddInteractOption? AddOption
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(IAddInteractOption).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(16);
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

	public static IHandInItemsCondition GetRootAsIHandInItemsCondition(ByteBuffer _bb)
	{
		return GetRootAsIHandInItemsCondition(_bb, default);
	}

	public static IHandInItemsCondition GetRootAsIHandInItemsCondition(ByteBuffer _bb, IHandInItemsCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHandInItemsCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TItemVariable ItemVarsType(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return TItemVariable.NONE;
		}
		return (TItemVariable)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TItemVariable> GetItemVarsTypeBytes()
	{
		return __p.__vector_as_span<TItemVariable>(10, 1);
	}

	public TItemVariable[] GetItemVarsTypeArray()
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TItemVariable[] array = new TItemVariable[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TItemVariable)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? ItemVars<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public static Offset<IHandInItemsCondition> CreateIHandInItemsCondition(FlatBufferBuilder builder, EChildQuest Type = EChildQuest.DoInteract, Offset<IConditionGroup> PreConditionsOffset = default(Offset<IConditionGroup>), Offset<IHandInItems> HandInItemsOffset = default(Offset<IHandInItems>), VectorOffset ItemVars_typeOffset = default(VectorOffset), VectorOffset ItemVarsOffset = default(VectorOffset), Offset<IAddInteractOption> AddOptionOffset = default(Offset<IAddInteractOption>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddAddOption(builder, AddOptionOffset);
		AddItemVars(builder, ItemVarsOffset);
		AddItemVarsType(builder, ItemVars_typeOffset);
		AddHandInItems(builder, HandInItemsOffset);
		AddPreConditions(builder, PreConditionsOffset);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIHandInItemsCondition(builder);
	}

	public static void StartIHandInItemsCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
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

	public static void AddHandInItems(FlatBufferBuilder builder, Offset<IHandInItems> handInItemsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, handInItemsOffset.Value, 0);
	}

	public static void AddItemVarsType(FlatBufferBuilder builder, VectorOffset itemVarsTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, itemVarsTypeOffset.Value, 0);
	}

	public static VectorOffset CreateItemVarsTypeVector(FlatBufferBuilder builder, TItemVariable[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateItemVarsTypeVectorBlock(FlatBufferBuilder builder, TItemVariable[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TItemVariable>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateItemVarsTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TItemVariable> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TItemVariable>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateItemVarsTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TItemVariable>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartItemVarsTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddItemVars(FlatBufferBuilder builder, VectorOffset itemVarsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, itemVarsOffset.Value, 0);
	}

	public static VectorOffset CreateItemVarsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateItemVarsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateItemVarsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateItemVarsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartItemVarsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddAddOption(FlatBufferBuilder builder, Offset<IAddInteractOption> addOptionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, addOptionOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<IHandInItemsCondition> EndIHandInItemsCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHandInItemsCondition>(builder.EndTable());
	}

	public IHandInItemsConditionT UnPack()
	{
		IHandInItemsConditionT handInItemsConditionT = new IHandInItemsConditionT();
		UnPackTo(handInItemsConditionT);
		return handInItemsConditionT;
	}

	public void UnPackTo(IHandInItemsConditionT _o)
	{
		_o.Type = Type;
		_o.PreConditions = (PreConditions.HasValue ? PreConditions.Value.UnPack() : null);
		_o.HandInItems = (HandInItems.HasValue ? HandInItems.Value.UnPack() : null);
		_o.ItemVars = new List<TItemVariableUnion>();
		for (int i = 0; i < ItemVarsLength; i++)
		{
			TItemVariableUnion tItemVariableUnion = new TItemVariableUnion();
			tItemVariableUnion.Type = ItemVarsType(i);
			switch (ItemVarsType(i))
			{
			case TItemVariable.IItemIdVariable:
				tItemVariableUnion.Value = (this.ItemVars<IItemIdVariable>(i).HasValue ? this.ItemVars<IItemIdVariable>(i).Value.UnPack() : null);
				break;
			case TItemVariable.IItemTypeVariable:
				tItemVariableUnion.Value = (this.ItemVars<IItemTypeVariable>(i).HasValue ? this.ItemVars<IItemTypeVariable>(i).Value.UnPack() : null);
				break;
			}
			_o.ItemVars.Add(tItemVariableUnion);
		}
		_o.AddOption = (AddOption.HasValue ? AddOption.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IHandInItemsCondition> Pack(FlatBufferBuilder builder, IHandInItemsConditionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConditionGroup> preConditionsOffset = ((_o.PreConditions == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.PreConditions));
		Offset<IHandInItems> handInItemsOffset = ((_o.HandInItems == null) ? default(Offset<IHandInItems>) : IHandInItems.Pack(builder, _o.HandInItems));
		VectorOffset itemVars_typeOffset = default;
		if (_o.ItemVars != null)
		{
			TItemVariable[] array = new TItemVariable[_o.ItemVars.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _o.ItemVars[i].Type;
			}
			itemVars_typeOffset = CreateItemVarsTypeVector(builder, array);
		}
		VectorOffset itemVarsOffset = default;
		if (_o.ItemVars != null)
		{
			int[] array2 = new int[_o.ItemVars.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = TItemVariableUnion.Pack(builder, _o.ItemVars[j]);
			}
			itemVarsOffset = CreateItemVarsVector(builder, array2);
		}
		Offset<IAddInteractOption> addOptionOffset = ((_o.AddOption == null) ? default(Offset<IAddInteractOption>) : IAddInteractOption.Pack(builder, _o.AddOption));
		return CreateIHandInItemsCondition(builder, _o.Type, preConditionsOffset, handInItemsOffset, itemVars_typeOffset, itemVarsOffset, addOptionOffset, _o.NullMask);
	}
}
