using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IHandInGroup : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EHandInItemType HandInType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EHandInItemType.ItemIds;
			}
			return (EHandInItemType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ItemIdsLength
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

	public int Count
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Slot
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public IHandInItemRange? ChoiceRange
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IHandInItemRange).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IHandInGroup GetRootAsIHandInGroup(ByteBuffer _bb)
	{
		return GetRootAsIHandInGroup(_bb, default);
	}

	public static IHandInGroup GetRootAsIHandInGroup(ByteBuffer _bb, IHandInGroup obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHandInGroup __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int ItemIds(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetItemIdsBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetItemIdsArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public static Offset<IHandInGroup> CreateIHandInGroup(FlatBufferBuilder builder, EHandInItemType HandInType = EHandInItemType.ItemIds, VectorOffset ItemIdsOffset = default(VectorOffset), int Count = 0, int Slot = 0, Offset<IHandInItemRange> ChoiceRangeOffset = default(Offset<IHandInItemRange>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddChoiceRange(builder, ChoiceRangeOffset);
		AddSlot(builder, Slot);
		AddCount(builder, Count);
		AddItemIds(builder, ItemIdsOffset);
		AddHandInType(builder, HandInType);
		return EndIHandInGroup(builder);
	}

	public static void StartIHandInGroup(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddHandInType(FlatBufferBuilder builder, EHandInItemType handInType)
	{
		builder.AddByte(0, (byte)handInType, (byte)0);
	}

	public static void AddItemIds(FlatBufferBuilder builder, VectorOffset itemIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, itemIdsOffset.Value, 0);
	}

	public static VectorOffset CreateItemIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateItemIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateItemIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateItemIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartItemIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddCount(FlatBufferBuilder builder, int count)
	{
		builder.AddInt(2, count, 0);
	}

	public static void AddSlot(FlatBufferBuilder builder, int slot)
	{
		builder.AddInt(3, slot, 0);
	}

	public static void AddChoiceRange(FlatBufferBuilder builder, Offset<IHandInItemRange> choiceRangeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, choiceRangeOffset.Value, 0);
	}

	public static Offset<IHandInGroup> EndIHandInGroup(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHandInGroup>(builder.EndTable());
	}

	public IHandInGroupT UnPack()
	{
		IHandInGroupT handInGroupT = new IHandInGroupT();
		UnPackTo(handInGroupT);
		return handInGroupT;
	}

	public void UnPackTo(IHandInGroupT _o)
	{
		_o.HandInType = HandInType;
		_o.ItemIds = new List<int>();
		for (int i = 0; i < ItemIdsLength; i++)
		{
			_o.ItemIds.Add(ItemIds(i));
		}
		_o.Count = Count;
		_o.Slot = Slot;
		_o.ChoiceRange = (ChoiceRange.HasValue ? ChoiceRange.Value.UnPack() : null);
	}

	public static Offset<IHandInGroup> Pack(FlatBufferBuilder builder, IHandInGroupT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset itemIdsOffset = default;
		if (_o.ItemIds != null)
		{
			int[] data = _o.ItemIds.ToArray();
			itemIdsOffset = CreateItemIdsVector(builder, data);
		}
		Offset<IHandInItemRange> choiceRangeOffset = ((_o.ChoiceRange == null) ? default(Offset<IHandInItemRange>) : IHandInItemRange.Pack(builder, _o.ChoiceRange));
		return CreateIHandInGroup(builder, _o.HandInType, itemIdsOffset, _o.Count, _o.Slot, choiceRangeOffset);
	}
}
