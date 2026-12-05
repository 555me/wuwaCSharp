using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public struct IP4ClientInfo : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Client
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

	public string Owner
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

	public string Root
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

	public string Stream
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IP4ClientInfo GetRootAsIP4ClientInfo(ByteBuffer _bb)
	{
		return GetRootAsIP4ClientInfo(_bb, default);
	}

	public static IP4ClientInfo GetRootAsIP4ClientInfo(ByteBuffer _bb, IP4ClientInfo obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IP4ClientInfo __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetClientBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetClientArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public Span<byte> GetOwnerBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetOwnerArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public Span<byte> GetRootBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetRootArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public Span<byte> GetStreamBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetStreamArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public static Offset<IP4ClientInfo> CreateIP4ClientInfo(FlatBufferBuilder builder, StringOffset ClientOffset = default(StringOffset), StringOffset OwnerOffset = default(StringOffset), StringOffset RootOffset = default(StringOffset), StringOffset StreamOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddStream(builder, StreamOffset);
		AddRoot(builder, RootOffset);
		AddOwner(builder, OwnerOffset);
		AddClient(builder, ClientOffset);
		return EndIP4ClientInfo(builder);
	}

	public static void StartIP4ClientInfo(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddClient(FlatBufferBuilder builder, StringOffset clientOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, clientOffset.Value, 0);
	}

	public static void AddOwner(FlatBufferBuilder builder, StringOffset ownerOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, ownerOffset.Value, 0);
	}

	public static void AddRoot(FlatBufferBuilder builder, StringOffset rootOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, rootOffset.Value, 0);
	}

	public static void AddStream(FlatBufferBuilder builder, StringOffset streamOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, streamOffset.Value, 0);
	}

	public static Offset<IP4ClientInfo> EndIP4ClientInfo(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IP4ClientInfo>(builder.EndTable());
	}

	public IP4ClientInfoT UnPack()
	{
		IP4ClientInfoT iP4ClientInfoT = new IP4ClientInfoT();
		UnPackTo(iP4ClientInfoT);
		return iP4ClientInfoT;
	}

	public void UnPackTo(IP4ClientInfoT _o)
	{
		_o.Client = Client;
		_o.Owner = Owner;
		_o.Root = Root;
		_o.Stream = Stream;
	}

	public static Offset<IP4ClientInfo> Pack(FlatBufferBuilder builder, IP4ClientInfoT _o)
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
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset clientOffset = ((_o.Client == null) ? default(StringOffset) : builder.CreateString(_o.Client));
		StringOffset ownerOffset = ((_o.Owner == null) ? default(StringOffset) : builder.CreateString(_o.Owner));
		StringOffset rootOffset = ((_o.Root == null) ? default(StringOffset) : builder.CreateString(_o.Root));
		StringOffset streamOffset = ((_o.Stream == null) ? default(StringOffset) : builder.CreateString(_o.Stream));
		return CreateIP4ClientInfo(builder, clientOffset, ownerOffset, rootOffset, streamOffset);
	}
}
