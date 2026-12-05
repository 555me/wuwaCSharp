using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IGetItem : IFlatbufferObject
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

	public EItemGetUiType UiType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EItemGetUiType.None;
			}
			return (EItemGetUiType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IItemGetUiConfigSpecialQuest? UiConfig
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IItemGetUiConfigSpecialQuest).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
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

	public static IGetItem GetRootAsIGetItem(ByteBuffer _bb)
	{
		return GetRootAsIGetItem(_bb, default);
	}

	public static IGetItem GetRootAsIGetItem(ByteBuffer _bb, IGetItem obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGetItem __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IItemData? Items(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return default(IItemData).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IGetItem> CreateIGetItem(FlatBufferBuilder builder, VectorOffset ItemsOffset = default(VectorOffset), EItemGetUiType UiType = EItemGetUiType.None, Offset<IItemGetUiConfigSpecialQuest> UiConfigOffset = default(Offset<IItemGetUiConfigSpecialQuest>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddUiConfig(builder, UiConfigOffset);
		AddItems(builder, ItemsOffset);
		AddNullMask(builder, NullMask);
		AddUiType(builder, UiType);
		return EndIGetItem(builder);
	}

	public static void StartIGetItem(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddItems(FlatBufferBuilder builder, VectorOffset itemsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, itemsOffset.Value, 0);
	}

	public static VectorOffset CreateItemsVector(FlatBufferBuilder builder, Offset<IItemData>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateItemsVectorBlock(FlatBufferBuilder builder, Offset<IItemData>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IItemData>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateItemsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IItemData>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IItemData>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateItemsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IItemData>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartItemsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddUiType(FlatBufferBuilder builder, EItemGetUiType uiType)
	{
		builder.AddByte(1, (byte)uiType, (byte)0);
	}

	public static void AddUiConfig(FlatBufferBuilder builder, Offset<IItemGetUiConfigSpecialQuest> uiConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, uiConfigOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IGetItem> EndIGetItem(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGetItem>(builder.EndTable());
	}

	public IGetItemT UnPack()
	{
		IGetItemT getItemT = new IGetItemT();
		UnPackTo(getItemT);
		return getItemT;
	}

	public void UnPackTo(IGetItemT _o)
	{
		_o.Items = new List<IItemDataT>();
		for (int i = 0; i < ItemsLength; i++)
		{
			_o.Items.Add(Items(i).HasValue ? Items(i).Value.UnPack() : null);
		}
		_o.UiType = UiType;
		_o.UiConfig = (UiConfig.HasValue ? UiConfig.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IGetItem> Pack(FlatBufferBuilder builder, IGetItemT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset itemsOffset = default;
		if (_o.Items != null)
		{
			Offset<IItemData>[] array = new Offset<IItemData>[_o.Items.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IItemData.Pack(builder, _o.Items[i]);
			}
			itemsOffset = CreateItemsVector(builder, array);
		}
		Offset<IItemGetUiConfigSpecialQuest> uiConfigOffset = ((_o.UiConfig == null) ? default(Offset<IItemGetUiConfigSpecialQuest>) : IItemGetUiConfigSpecialQuest.Pack(builder, _o.UiConfig));
		return CreateIGetItem(builder, itemsOffset, _o.UiType, uiConfigOffset, _o.NullMask);
	}
}
