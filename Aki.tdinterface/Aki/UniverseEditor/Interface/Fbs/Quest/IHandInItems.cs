using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IHandInItems : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int ItemsLength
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

	public IHandInGroup? GroupConfig
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IHandInGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string TidTitleText
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string TidDescText
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public bool RepeatItems
	{
		get
		{
			int num = __p.__offset(12);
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
			int num = __p.__offset(14);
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

	public static IHandInItems GetRootAsIHandInItems(ByteBuffer _bb)
	{
		return GetRootAsIHandInItems(_bb, default);
	}

	public static IHandInItems GetRootAsIHandInItems(ByteBuffer _bb, IHandInItems obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHandInItems __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IHandInItem? Items(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return default(IHandInItem).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetTidTitleTextBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetTidTitleTextArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public Span<byte> GetTidDescTextBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetTidDescTextArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public static Offset<IHandInItems> CreateIHandInItems(FlatBufferBuilder builder, VectorOffset ItemsOffset = default(VectorOffset), Offset<IHandInGroup> GroupConfigOffset = default(Offset<IHandInGroup>), StringOffset TidTitleTextOffset = default(StringOffset), StringOffset TidDescTextOffset = default(StringOffset), bool RepeatItems = false, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddTidDescText(builder, TidDescTextOffset);
		AddTidTitleText(builder, TidTitleTextOffset);
		AddGroupConfig(builder, GroupConfigOffset);
		AddItems(builder, ItemsOffset);
		AddNullMask(builder, NullMask);
		AddRepeatItems(builder, RepeatItems);
		return EndIHandInItems(builder);
	}

	public static void StartIHandInItems(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddItems(FlatBufferBuilder builder, VectorOffset itemsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, itemsOffset.Value, 0);
	}

	public static VectorOffset CreateItemsVector(FlatBufferBuilder builder, Offset<IHandInItem>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateItemsVectorBlock(FlatBufferBuilder builder, Offset<IHandInItem>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IHandInItem>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateItemsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IHandInItem>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IHandInItem>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateItemsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IHandInItem>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartItemsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddGroupConfig(FlatBufferBuilder builder, Offset<IHandInGroup> groupConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, groupConfigOffset.Value, 0);
	}

	public static void AddTidTitleText(FlatBufferBuilder builder, StringOffset tidTitleTextOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, tidTitleTextOffset.Value, 0);
	}

	public static void AddTidDescText(FlatBufferBuilder builder, StringOffset tidDescTextOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, tidDescTextOffset.Value, 0);
	}

	public static void AddRepeatItems(FlatBufferBuilder builder, bool repeatItems)
	{
		builder.AddBool(4, repeatItems, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IHandInItems> EndIHandInItems(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHandInItems>(builder.EndTable());
	}

	public IHandInItemsT UnPack()
	{
		IHandInItemsT handInItemsT = new IHandInItemsT();
		UnPackTo(handInItemsT);
		return handInItemsT;
	}

	public void UnPackTo(IHandInItemsT _o)
	{
		_o.Items = new List<IHandInItemT>();
		for (int i = 0; i < ItemsLength; i++)
		{
			_o.Items.Add(Items(i).HasValue ? Items(i).Value.UnPack() : null);
		}
		_o.GroupConfig = (GroupConfig.HasValue ? GroupConfig.Value.UnPack() : null);
		_o.TidTitleText = TidTitleText;
		_o.TidDescText = TidDescText;
		_o.RepeatItems = RepeatItems;
		_o.NullMask = NullMask;
	}

	public static Offset<IHandInItems> Pack(FlatBufferBuilder builder, IHandInItemsT _o)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset itemsOffset = default;
		if (_o.Items != null)
		{
			Offset<IHandInItem>[] array = new Offset<IHandInItem>[_o.Items.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IHandInItem.Pack(builder, _o.Items[i]);
			}
			itemsOffset = CreateItemsVector(builder, array);
		}
		Offset<IHandInGroup> groupConfigOffset = ((_o.GroupConfig == null) ? default(Offset<IHandInGroup>) : IHandInGroup.Pack(builder, _o.GroupConfig));
		StringOffset tidTitleTextOffset = ((_o.TidTitleText == null) ? default(StringOffset) : builder.CreateString(_o.TidTitleText));
		StringOffset tidDescTextOffset = ((_o.TidDescText == null) ? default(StringOffset) : builder.CreateString(_o.TidDescText));
		return CreateIHandInItems(builder, itemsOffset, groupConfigOffset, tidTitleTextOffset, tidDescTextOffset, _o.RepeatItems, _o.NullMask);
	}
}
