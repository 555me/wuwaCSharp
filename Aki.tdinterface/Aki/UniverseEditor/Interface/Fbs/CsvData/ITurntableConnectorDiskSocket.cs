using System;
using Aki.UniverseEditor.Interface.Fbs.Component;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public struct ITurntableConnectorDiskSocket : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETurntableConnectorDisk Disk
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETurntableConnectorDisk.Disk0;
			}
			return (ETurntableConnectorDisk)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Socket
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

	public static ITurntableConnectorDiskSocket GetRootAsITurntableConnectorDiskSocket(ByteBuffer _bb)
	{
		return GetRootAsITurntableConnectorDiskSocket(_bb, default);
	}

	public static ITurntableConnectorDiskSocket GetRootAsITurntableConnectorDiskSocket(ByteBuffer _bb, ITurntableConnectorDiskSocket obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITurntableConnectorDiskSocket __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetSocketBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetSocketArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<ITurntableConnectorDiskSocket> CreateITurntableConnectorDiskSocket(FlatBufferBuilder builder, ETurntableConnectorDisk Disk = ETurntableConnectorDisk.Disk0, StringOffset SocketOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddSocket(builder, SocketOffset);
		AddDisk(builder, Disk);
		return EndITurntableConnectorDiskSocket(builder);
	}

	public static void StartITurntableConnectorDiskSocket(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddDisk(FlatBufferBuilder builder, ETurntableConnectorDisk disk)
	{
		builder.AddByte(0, (byte)disk, (byte)0);
	}

	public static void AddSocket(FlatBufferBuilder builder, StringOffset socketOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, socketOffset.Value, 0);
	}

	public static Offset<ITurntableConnectorDiskSocket> EndITurntableConnectorDiskSocket(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITurntableConnectorDiskSocket>(builder.EndTable());
	}

	public ITurntableConnectorDiskSocketT UnPack()
	{
		ITurntableConnectorDiskSocketT turntableConnectorDiskSocketT = new ITurntableConnectorDiskSocketT();
		UnPackTo(turntableConnectorDiskSocketT);
		return turntableConnectorDiskSocketT;
	}

	public void UnPackTo(ITurntableConnectorDiskSocketT _o)
	{
		_o.Disk = Disk;
		_o.Socket = Socket;
	}

	public static Offset<ITurntableConnectorDiskSocket> Pack(FlatBufferBuilder builder, ITurntableConnectorDiskSocketT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset socketOffset = ((_o.Socket == null) ? default(StringOffset) : builder.CreateString(_o.Socket));
		return CreateITurntableConnectorDiskSocket(builder, _o.Disk, socketOffset);
	}
}
