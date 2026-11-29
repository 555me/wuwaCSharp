using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public struct ITurntableConnectorDiskSocketsBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETurntableConnectorDiskLayout Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETurntableConnectorDiskLayout.Normal;
			}
			return (ETurntableConnectorDiskLayout)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITurntableConnectorDiskSocketsBase GetRootAsITurntableConnectorDiskSocketsBase(ByteBuffer _bb)
	{
		return GetRootAsITurntableConnectorDiskSocketsBase(_bb, default);
	}

	public static ITurntableConnectorDiskSocketsBase GetRootAsITurntableConnectorDiskSocketsBase(ByteBuffer _bb, ITurntableConnectorDiskSocketsBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITurntableConnectorDiskSocketsBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITurntableConnectorDiskSocketsBase> CreateITurntableConnectorDiskSocketsBase(FlatBufferBuilder builder, ETurntableConnectorDiskLayout Type = ETurntableConnectorDiskLayout.Normal)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndITurntableConnectorDiskSocketsBase(builder);
	}

	public static void StartITurntableConnectorDiskSocketsBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ETurntableConnectorDiskLayout type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ITurntableConnectorDiskSocketsBase> EndITurntableConnectorDiskSocketsBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITurntableConnectorDiskSocketsBase>(builder.EndTable());
	}

	public ITurntableConnectorDiskSocketsBaseT UnPack()
	{
		ITurntableConnectorDiskSocketsBaseT turntableConnectorDiskSocketsBaseT = new ITurntableConnectorDiskSocketsBaseT();
		UnPackTo(turntableConnectorDiskSocketsBaseT);
		return turntableConnectorDiskSocketsBaseT;
	}

	public void UnPackTo(ITurntableConnectorDiskSocketsBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ITurntableConnectorDiskSocketsBase> Pack(FlatBufferBuilder builder, ITurntableConnectorDiskSocketsBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITurntableConnectorDiskSocketsBase(builder, _o.Type);
	}
}
