using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.SyncBlock;

public struct ISyncBlock : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Path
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

	public string Data
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISyncBlock GetRootAsISyncBlock(ByteBuffer _bb)
	{
		return GetRootAsISyncBlock(_bb, default);
	}

	public static ISyncBlock GetRootAsISyncBlock(ByteBuffer _bb, ISyncBlock obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISyncBlock __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetPathBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetPathArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public Span<byte> GetDataBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetDataArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<ISyncBlock> CreateISyncBlock(FlatBufferBuilder builder, StringOffset PathOffset = default(StringOffset), StringOffset DataOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddData(builder, DataOffset);
		AddPath(builder, PathOffset);
		return EndISyncBlock(builder);
	}

	public static void StartISyncBlock(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddPath(FlatBufferBuilder builder, StringOffset pathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, pathOffset.Value, 0);
	}

	public static void AddData(FlatBufferBuilder builder, StringOffset dataOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, dataOffset.Value, 0);
	}

	public static Offset<ISyncBlock> EndISyncBlock(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISyncBlock>(builder.EndTable());
	}

	public ISyncBlockT UnPack()
	{
		ISyncBlockT syncBlockT = new ISyncBlockT();
		UnPackTo(syncBlockT);
		return syncBlockT;
	}

	public void UnPackTo(ISyncBlockT _o)
	{
		_o.Path = Path;
		_o.Data = Data;
	}

	public static Offset<ISyncBlock> Pack(FlatBufferBuilder builder, ISyncBlockT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset pathOffset = ((_o.Path == null) ? default(StringOffset) : builder.CreateString(_o.Path));
		StringOffset dataOffset = ((_o.Data == null) ? default(StringOffset) : builder.CreateString(_o.Data));
		return CreateISyncBlock(builder, pathOffset, dataOffset);
	}
}
