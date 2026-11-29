using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.LevelPlay;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public struct IEditorTwoDimensionLevel : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Id
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public ETwoDimensionLevelType Type
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ETwoDimensionLevelType.Marble;
			}
			return (ETwoDimensionLevelType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ItemListTypeLength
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

	public int ItemListLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEditorTwoDimensionLevel GetRootAsIEditorTwoDimensionLevel(ByteBuffer _bb)
	{
		return GetRootAsIEditorTwoDimensionLevel(_bb, default);
	}

	public static IEditorTwoDimensionLevel GetRootAsIEditorTwoDimensionLevel(ByteBuffer _bb, IEditorTwoDimensionLevel obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEditorTwoDimensionLevel __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTwoDimensionItem ItemListType(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return TTwoDimensionItem.NONE;
		}
		return (TTwoDimensionItem)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TTwoDimensionItem> GetItemListTypeBytes()
	{
		return __p.__vector_as_span<TTwoDimensionItem>(8, 1);
	}

	public TTwoDimensionItem[] GetItemListTypeArray()
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TTwoDimensionItem[] array = new TTwoDimensionItem[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TTwoDimensionItem)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? ItemList<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public static Offset<IEditorTwoDimensionLevel> CreateIEditorTwoDimensionLevel(FlatBufferBuilder builder, int Id = 0, ETwoDimensionLevelType Type = ETwoDimensionLevelType.Marble, VectorOffset ItemList_typeOffset = default(VectorOffset), VectorOffset ItemListOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddItemList(builder, ItemListOffset);
		AddItemListType(builder, ItemList_typeOffset);
		AddId(builder, Id);
		AddType(builder, Type);
		return EndIEditorTwoDimensionLevel(builder);
	}

	public static void StartIEditorTwoDimensionLevel(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(0, id, 0);
	}

	public static void AddType(FlatBufferBuilder builder, ETwoDimensionLevelType type)
	{
		builder.AddByte(1, (byte)type, (byte)0);
	}

	public static void AddItemListType(FlatBufferBuilder builder, VectorOffset itemListTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, itemListTypeOffset.Value, 0);
	}

	public static VectorOffset CreateItemListTypeVector(FlatBufferBuilder builder, TTwoDimensionItem[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateItemListTypeVectorBlock(FlatBufferBuilder builder, TTwoDimensionItem[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TTwoDimensionItem>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateItemListTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TTwoDimensionItem> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TTwoDimensionItem>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateItemListTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TTwoDimensionItem>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartItemListTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddItemList(FlatBufferBuilder builder, VectorOffset itemListOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, itemListOffset.Value, 0);
	}

	public static VectorOffset CreateItemListVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateItemListVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateItemListVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateItemListVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartItemListVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IEditorTwoDimensionLevel> EndIEditorTwoDimensionLevel(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEditorTwoDimensionLevel>(builder.EndTable());
	}

	public IEditorTwoDimensionLevelT UnPack()
	{
		IEditorTwoDimensionLevelT editorTwoDimensionLevelT = new IEditorTwoDimensionLevelT();
		UnPackTo(editorTwoDimensionLevelT);
		return editorTwoDimensionLevelT;
	}

	public void UnPackTo(IEditorTwoDimensionLevelT _o)
	{
		_o.Id = Id;
		_o.Type = Type;
		_o.ItemList = new List<TTwoDimensionItemUnion>();
		for (int i = 0; i < ItemListLength; i++)
		{
			TTwoDimensionItemUnion tTwoDimensionItemUnion = new TTwoDimensionItemUnion();
			tTwoDimensionItemUnion.Type = ItemListType(i);
			switch (ItemListType(i))
			{
			case TTwoDimensionItem.IDangoBrawlBag:
				tTwoDimensionItemUnion.Value = (this.ItemList<IDangoBrawlBag>(i).HasValue ? this.ItemList<IDangoBrawlBag>(i).Value.UnPack() : null);
				break;
			case TTwoDimensionItem.IDangoBrawlItem:
				tTwoDimensionItemUnion.Value = (this.ItemList<IDangoBrawlItem>(i).HasValue ? this.ItemList<IDangoBrawlItem>(i).Value.UnPack() : null);
				break;
			case TTwoDimensionItem.IMarbleCommonItem:
				tTwoDimensionItemUnion.Value = (this.ItemList<IMarbleCommonItem>(i).HasValue ? this.ItemList<IMarbleCommonItem>(i).Value.UnPack() : null);
				break;
			case TTwoDimensionItem.IMarbleSpawnPoint:
				tTwoDimensionItemUnion.Value = (this.ItemList<IMarbleSpawnPoint>(i).HasValue ? this.ItemList<IMarbleSpawnPoint>(i).Value.UnPack() : null);
				break;
			}
			_o.ItemList.Add(tTwoDimensionItemUnion);
		}
	}

	public static Offset<IEditorTwoDimensionLevel> Pack(FlatBufferBuilder builder, IEditorTwoDimensionLevelT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset itemList_typeOffset = default;
		if (_o.ItemList != null)
		{
			TTwoDimensionItem[] array = new TTwoDimensionItem[_o.ItemList.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _o.ItemList[i].Type;
			}
			itemList_typeOffset = CreateItemListTypeVector(builder, array);
		}
		VectorOffset itemListOffset = default;
		if (_o.ItemList != null)
		{
			int[] array2 = new int[_o.ItemList.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = TTwoDimensionItemUnion.Pack(builder, _o.ItemList[j]);
			}
			itemListOffset = CreateItemListVector(builder, array2);
		}
		return CreateIEditorTwoDimensionLevel(builder, _o.Id, _o.Type, itemList_typeOffset, itemListOffset);
	}
}
