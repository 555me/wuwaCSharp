using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ITurntableConnectorGameplayBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETurntableConnectorGameplayType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETurntableConnectorGameplayType.CircuitConnect;
			}
			return (ETurntableConnectorGameplayType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITurntableConnectorGameplayBase GetRootAsITurntableConnectorGameplayBase(ByteBuffer _bb)
	{
		return GetRootAsITurntableConnectorGameplayBase(_bb, default);
	}

	public static ITurntableConnectorGameplayBase GetRootAsITurntableConnectorGameplayBase(ByteBuffer _bb, ITurntableConnectorGameplayBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITurntableConnectorGameplayBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITurntableConnectorGameplayBase> CreateITurntableConnectorGameplayBase(FlatBufferBuilder builder, ETurntableConnectorGameplayType Type = ETurntableConnectorGameplayType.CircuitConnect)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndITurntableConnectorGameplayBase(builder);
	}

	public static void StartITurntableConnectorGameplayBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ETurntableConnectorGameplayType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ITurntableConnectorGameplayBase> EndITurntableConnectorGameplayBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITurntableConnectorGameplayBase>(builder.EndTable());
	}

	public ITurntableConnectorGameplayBaseT UnPack()
	{
		ITurntableConnectorGameplayBaseT turntableConnectorGameplayBaseT = new ITurntableConnectorGameplayBaseT();
		UnPackTo(turntableConnectorGameplayBaseT);
		return turntableConnectorGameplayBaseT;
	}

	public void UnPackTo(ITurntableConnectorGameplayBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ITurntableConnectorGameplayBase> Pack(FlatBufferBuilder builder, ITurntableConnectorGameplayBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITurntableConnectorGameplayBase(builder, _o.Type);
	}
}
