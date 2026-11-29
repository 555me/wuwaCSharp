using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ICircuitConnectStraightLayout : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECircuitConnectElementType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECircuitConnectElementType.Straight;
			}
			return (ECircuitConnectElementType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ETurntableConnectorDisk Disk
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ETurntableConnectorDisk.Disk0;
			}
			return (ETurntableConnectorDisk)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICircuitConnectStraightLayout GetRootAsICircuitConnectStraightLayout(ByteBuffer _bb)
	{
		return GetRootAsICircuitConnectStraightLayout(_bb, default);
	}

	public static ICircuitConnectStraightLayout GetRootAsICircuitConnectStraightLayout(ByteBuffer _bb, ICircuitConnectStraightLayout obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICircuitConnectStraightLayout __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICircuitConnectStraightLayout> CreateICircuitConnectStraightLayout(FlatBufferBuilder builder, ECircuitConnectElementType Type = ECircuitConnectElementType.Straight, ETurntableConnectorDisk Disk = ETurntableConnectorDisk.Disk0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddDisk(builder, Disk);
		AddType(builder, Type);
		return EndICircuitConnectStraightLayout(builder);
	}

	public static void StartICircuitConnectStraightLayout(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ECircuitConnectElementType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddDisk(FlatBufferBuilder builder, ETurntableConnectorDisk disk)
	{
		builder.AddByte(1, (byte)disk, (byte)0);
	}

	public static Offset<ICircuitConnectStraightLayout> EndICircuitConnectStraightLayout(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICircuitConnectStraightLayout>(builder.EndTable());
	}

	public ICircuitConnectStraightLayoutT UnPack()
	{
		ICircuitConnectStraightLayoutT circuitConnectStraightLayoutT = new ICircuitConnectStraightLayoutT();
		UnPackTo(circuitConnectStraightLayoutT);
		return circuitConnectStraightLayoutT;
	}

	public void UnPackTo(ICircuitConnectStraightLayoutT _o)
	{
		_o.Type = Type;
		_o.Disk = Disk;
	}

	public static Offset<ICircuitConnectStraightLayout> Pack(FlatBufferBuilder builder, ICircuitConnectStraightLayoutT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICircuitConnectStraightLayout(builder, _o.Type, _o.Disk);
	}
}
