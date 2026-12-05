using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public struct IConnectionIpEndPoint : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Address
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

	public int Port
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IConnectionIpEndPoint GetRootAsIConnectionIpEndPoint(ByteBuffer _bb)
	{
		return GetRootAsIConnectionIpEndPoint(_bb, default);
	}

	public static IConnectionIpEndPoint GetRootAsIConnectionIpEndPoint(ByteBuffer _bb, IConnectionIpEndPoint obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IConnectionIpEndPoint __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetAddressBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetAddressArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<IConnectionIpEndPoint> CreateIConnectionIpEndPoint(FlatBufferBuilder builder, StringOffset AddressOffset = default(StringOffset), int Port = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddPort(builder, Port);
		AddAddress(builder, AddressOffset);
		return EndIConnectionIpEndPoint(builder);
	}

	public static void StartIConnectionIpEndPoint(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddAddress(FlatBufferBuilder builder, StringOffset addressOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, addressOffset.Value, 0);
	}

	public static void AddPort(FlatBufferBuilder builder, int port)
	{
		builder.AddInt(1, port, 0);
	}

	public static Offset<IConnectionIpEndPoint> EndIConnectionIpEndPoint(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IConnectionIpEndPoint>(builder.EndTable());
	}

	public IConnectionIpEndPointT UnPack()
	{
		IConnectionIpEndPointT connectionIpEndPointT = new IConnectionIpEndPointT();
		UnPackTo(connectionIpEndPointT);
		return connectionIpEndPointT;
	}

	public void UnPackTo(IConnectionIpEndPointT _o)
	{
		_o.Address = Address;
		_o.Port = Port;
	}

	public static Offset<IConnectionIpEndPoint> Pack(FlatBufferBuilder builder, IConnectionIpEndPointT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset addressOffset = ((_o.Address == null) ? default(StringOffset) : builder.CreateString(_o.Address));
		return CreateIConnectionIpEndPoint(builder, addressOffset, _o.Port);
	}
}
