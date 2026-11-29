using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IRollBlockGridLaser : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ERollBlockGridType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ERollBlockGridType.Empty;
			}
			return (ERollBlockGridType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TRollBlock BlockType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TRollBlock.NONE;
			}
			return (TRollBlock)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ItemsTypeLength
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

	public int ItemsLength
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

	public ERollBlockLayType Direction
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return ERollBlockLayType.Left;
			}
			return (ERollBlockLayType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Length
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Height
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(20);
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

	public static IRollBlockGridLaser GetRootAsIRollBlockGridLaser(ByteBuffer _bb)
	{
		return GetRootAsIRollBlockGridLaser(_bb, default);
	}

	public static IRollBlockGridLaser GetRootAsIRollBlockGridLaser(ByteBuffer _bb, IRollBlockGridLaser obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRollBlockGridLaser __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Block<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IRollBlock1 BlockAsIRollBlock1()
	{
		return this.Block<IRollBlock1>().Value;
	}

	public IRollBlock2 BlockAsIRollBlock2()
	{
		return this.Block<IRollBlock2>().Value;
	}

	public TRollBlockItem ItemsType(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return TRollBlockItem.NONE;
		}
		return (TRollBlockItem)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TRollBlockItem> GetItemsTypeBytes()
	{
		return __p.__vector_as_span<TRollBlockItem>(10, 1);
	}

	public TRollBlockItem[] GetItemsTypeArray()
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TRollBlockItem[] array = new TRollBlockItem[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TRollBlockItem)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? Items<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public static Offset<IRollBlockGridLaser> CreateIRollBlockGridLaser(FlatBufferBuilder builder, ERollBlockGridType Type = ERollBlockGridType.Empty, TRollBlock Block_type = TRollBlock.NONE, int BlockOffset = 0, VectorOffset Items_typeOffset = default(VectorOffset), VectorOffset ItemsOffset = default(VectorOffset), ERollBlockLayType Direction = ERollBlockLayType.Left, int Length = 0, int Height = 0, byte NullMask = 0)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(9);
		AddHeight(builder, Height);
		AddLength(builder, Length);
		AddItems(builder, ItemsOffset);
		AddItemsType(builder, Items_typeOffset);
		AddBlock(builder, BlockOffset);
		AddNullMask(builder, NullMask);
		AddDirection(builder, Direction);
		AddBlockType(builder, Block_type);
		AddType(builder, Type);
		return EndIRollBlockGridLaser(builder);
	}

	public static void StartIRollBlockGridLaser(FlatBufferBuilder builder)
	{
		builder.StartTable(9);
	}

	public static void AddType(FlatBufferBuilder builder, ERollBlockGridType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddBlockType(FlatBufferBuilder builder, TRollBlock blockType)
	{
		builder.AddByte(1, (byte)blockType, (byte)0);
	}

	public static void AddBlock(FlatBufferBuilder builder, int blockOffset)
	{
		builder.AddOffset(2, blockOffset, 0);
	}

	public static void AddItemsType(FlatBufferBuilder builder, VectorOffset itemsTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, itemsTypeOffset.Value, 0);
	}

	public static VectorOffset CreateItemsTypeVector(FlatBufferBuilder builder, TRollBlockItem[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateItemsTypeVectorBlock(FlatBufferBuilder builder, TRollBlockItem[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TRollBlockItem>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateItemsTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TRollBlockItem> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TRollBlockItem>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateItemsTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TRollBlockItem>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartItemsTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddItems(FlatBufferBuilder builder, VectorOffset itemsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, itemsOffset.Value, 0);
	}

	public static VectorOffset CreateItemsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateItemsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateItemsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateItemsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartItemsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddDirection(FlatBufferBuilder builder, ERollBlockLayType direction)
	{
		builder.AddByte(5, (byte)direction, (byte)0);
	}

	public static void AddLength(FlatBufferBuilder builder, int length)
	{
		builder.AddInt(6, length, 0);
	}

	public static void AddHeight(FlatBufferBuilder builder, int height)
	{
		builder.AddInt(7, height, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(8, nullMask, (byte)0);
	}

	public static Offset<IRollBlockGridLaser> EndIRollBlockGridLaser(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRollBlockGridLaser>(builder.EndTable());
	}

	public IRollBlockGridLaserT UnPack()
	{
		IRollBlockGridLaserT rollBlockGridLaserT = new IRollBlockGridLaserT();
		UnPackTo(rollBlockGridLaserT);
		return rollBlockGridLaserT;
	}

	public void UnPackTo(IRollBlockGridLaserT _o)
	{
		_o.Type = Type;
		_o.Block = new TRollBlockUnion();
		_o.Block.Type = BlockType;
		switch (BlockType)
		{
		case TRollBlock.IRollBlock1:
			_o.Block.Value = (this.Block<IRollBlock1>().HasValue ? this.Block<IRollBlock1>().Value.UnPack() : null);
			break;
		case TRollBlock.IRollBlock2:
			_o.Block.Value = (this.Block<IRollBlock2>().HasValue ? this.Block<IRollBlock2>().Value.UnPack() : null);
			break;
		}
		_o.Items = new List<TRollBlockItemUnion>();
		for (int i = 0; i < ItemsLength; i++)
		{
			TRollBlockItemUnion tRollBlockItemUnion = new TRollBlockItemUnion();
			tRollBlockItemUnion.Type = ItemsType(i);
			switch (ItemsType(i))
			{
			case TRollBlockItem.IRollBlockItemBreakableObstacle:
				tRollBlockItemUnion.Value = (this.Items<IRollBlockItemBreakableObstacle>(i).HasValue ? this.Items<IRollBlockItemBreakableObstacle>(i).Value.UnPack() : null);
				break;
			case TRollBlockItem.IRollBlockItemLaserEmitter:
				tRollBlockItemUnion.Value = (this.Items<IRollBlockItemLaserEmitter>(i).HasValue ? this.Items<IRollBlockItemLaserEmitter>(i).Value.UnPack() : null);
				break;
			case TRollBlockItem.IRollBlockItemQuantumObstacle:
				tRollBlockItemUnion.Value = (this.Items<IRollBlockItemQuantumObstacle>(i).HasValue ? this.Items<IRollBlockItemQuantumObstacle>(i).Value.UnPack() : null);
				break;
			}
			_o.Items.Add(tRollBlockItemUnion);
		}
		_o.Direction = Direction;
		_o.Length = Length;
		_o.Height = Height;
		_o.NullMask = NullMask;
	}

	public static Offset<IRollBlockGridLaser> Pack(FlatBufferBuilder builder, IRollBlockGridLaserT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TRollBlock block_type = ((_o.Block != null) ? _o.Block.Type : TRollBlock.NONE);
		int blockOffset = ((_o.Block != null) ? TRollBlockUnion.Pack(builder, _o.Block) : 0);
		VectorOffset items_typeOffset = default;
		if (_o.Items != null)
		{
			TRollBlockItem[] array = new TRollBlockItem[_o.Items.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _o.Items[i].Type;
			}
			items_typeOffset = CreateItemsTypeVector(builder, array);
		}
		VectorOffset itemsOffset = default;
		if (_o.Items != null)
		{
			int[] array2 = new int[_o.Items.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = TRollBlockItemUnion.Pack(builder, _o.Items[j]);
			}
			itemsOffset = CreateItemsVector(builder, array2);
		}
		return CreateIRollBlockGridLaser(builder, _o.Type, block_type, blockOffset, items_typeOffset, itemsOffset, _o.Direction, _o.Length, _o.Height, _o.NullMask);
	}
}
