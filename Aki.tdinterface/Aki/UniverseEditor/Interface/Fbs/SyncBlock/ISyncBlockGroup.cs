using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.SyncBlock;

public struct ISyncBlockGroup : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Name
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int SyncBlocksLength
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

	public static ISyncBlockGroup GetRootAsISyncBlockGroup(ByteBuffer _bb)
	{
		return GetRootAsISyncBlockGroup(_bb, default);
	}

	public static ISyncBlockGroup GetRootAsISyncBlockGroup(ByteBuffer _bb, ISyncBlockGroup obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISyncBlockGroup __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public ISyncBlock? SyncBlocks(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(ISyncBlock).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ISyncBlockGroup> CreateISyncBlockGroup(FlatBufferBuilder builder, StringOffset NameOffset = default(StringOffset), VectorOffset SyncBlocksOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddSyncBlocks(builder, SyncBlocksOffset);
		AddName(builder, NameOffset);
		return EndISyncBlockGroup(builder);
	}

	public static void StartISyncBlockGroup(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddName(FlatBufferBuilder builder, StringOffset nameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, nameOffset.Value, 0);
	}

	public static void AddSyncBlocks(FlatBufferBuilder builder, VectorOffset syncBlocksOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, syncBlocksOffset.Value, 0);
	}

	public static VectorOffset CreateSyncBlocksVector(FlatBufferBuilder builder, Offset<ISyncBlock>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateSyncBlocksVectorBlock(FlatBufferBuilder builder, Offset<ISyncBlock>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ISyncBlock>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSyncBlocksVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ISyncBlock>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ISyncBlock>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSyncBlocksVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ISyncBlock>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartSyncBlocksVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<ISyncBlockGroup> EndISyncBlockGroup(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISyncBlockGroup>(builder.EndTable());
	}

	public ISyncBlockGroupT UnPack()
	{
		ISyncBlockGroupT syncBlockGroupT = new ISyncBlockGroupT();
		UnPackTo(syncBlockGroupT);
		return syncBlockGroupT;
	}

	public void UnPackTo(ISyncBlockGroupT _o)
	{
		_o.Name = Name;
		_o.SyncBlocks = new List<ISyncBlockT>();
		for (int i = 0; i < SyncBlocksLength; i++)
		{
			_o.SyncBlocks.Add(SyncBlocks(i).HasValue ? SyncBlocks(i).Value.UnPack() : null);
		}
	}

	public static Offset<ISyncBlockGroup> Pack(FlatBufferBuilder builder, ISyncBlockGroupT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset nameOffset = ((_o.Name == null) ? default(StringOffset) : builder.CreateString(_o.Name));
		VectorOffset syncBlocksOffset = default;
		if (_o.SyncBlocks != null)
		{
			Offset<ISyncBlock>[] array = new Offset<ISyncBlock>[_o.SyncBlocks.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ISyncBlock.Pack(builder, _o.SyncBlocks[i]);
			}
			syncBlocksOffset = CreateSyncBlocksVector(builder, array);
		}
		return CreateISyncBlockGroup(builder, nameOffset, syncBlocksOffset);
	}
}
