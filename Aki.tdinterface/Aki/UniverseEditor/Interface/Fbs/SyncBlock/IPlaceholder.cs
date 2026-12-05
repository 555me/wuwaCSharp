using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.SyncBlock;

public struct IPlaceholder : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TPlaceholderType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TPlaceholderType.BuffIdList;
			}
			return (TPlaceholderType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Name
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

	public int NodeId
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

	public int Segment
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

	public string Data
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string Path
	{
		get
		{
			int num = __p.__offset(14);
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

	public static IPlaceholder GetRootAsIPlaceholder(ByteBuffer _bb)
	{
		return GetRootAsIPlaceholder(_bb, default);
	}

	public static IPlaceholder GetRootAsIPlaceholder(ByteBuffer _bb, IPlaceholder obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPlaceholder __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public Span<byte> GetDataBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetDataArray()
	{
		return __p.__vector_as_array<byte>(12);
	}

	public Span<byte> GetPathBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetPathArray()
	{
		return __p.__vector_as_array<byte>(14);
	}

	public static Offset<IPlaceholder> CreateIPlaceholder(FlatBufferBuilder builder, TPlaceholderType Type = TPlaceholderType.BuffIdList, StringOffset NameOffset = default(StringOffset), int NodeId = 0, int Segment = 0, StringOffset DataOffset = default(StringOffset), StringOffset PathOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddPath(builder, PathOffset);
		AddData(builder, DataOffset);
		AddSegment(builder, Segment);
		AddNodeId(builder, NodeId);
		AddName(builder, NameOffset);
		AddType(builder, Type);
		return EndIPlaceholder(builder);
	}

	public static void StartIPlaceholder(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddType(FlatBufferBuilder builder, TPlaceholderType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddName(FlatBufferBuilder builder, StringOffset nameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, nameOffset.Value, 0);
	}

	public static void AddNodeId(FlatBufferBuilder builder, int nodeId)
	{
		builder.AddInt(2, nodeId, 0);
	}

	public static void AddSegment(FlatBufferBuilder builder, int segment)
	{
		builder.AddInt(3, segment, 0);
	}

	public static void AddData(FlatBufferBuilder builder, StringOffset dataOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, dataOffset.Value, 0);
	}

	public static void AddPath(FlatBufferBuilder builder, StringOffset pathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, pathOffset.Value, 0);
	}

	public static Offset<IPlaceholder> EndIPlaceholder(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPlaceholder>(builder.EndTable());
	}

	public IPlaceholderT UnPack()
	{
		IPlaceholderT placeholderT = new IPlaceholderT();
		UnPackTo(placeholderT);
		return placeholderT;
	}

	public void UnPackTo(IPlaceholderT _o)
	{
		_o.Type = Type;
		_o.Name = Name;
		_o.NodeId = NodeId;
		_o.Segment = Segment;
		_o.Data = Data;
		_o.Path = Path;
	}

	public static Offset<IPlaceholder> Pack(FlatBufferBuilder builder, IPlaceholderT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset nameOffset = ((_o.Name == null) ? default(StringOffset) : builder.CreateString(_o.Name));
		StringOffset dataOffset = ((_o.Data == null) ? default(StringOffset) : builder.CreateString(_o.Data));
		StringOffset pathOffset = ((_o.Path == null) ? default(StringOffset) : builder.CreateString(_o.Path));
		return CreateIPlaceholder(builder, _o.Type, nameOffset, _o.NodeId, _o.Segment, dataOffset, pathOffset);
	}
}
