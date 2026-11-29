using Aki.UniverseEditor.Interface.Fbs.Component;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public struct ITurntableConnectorAssetsBase : IFlatbufferObject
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

	public static ITurntableConnectorAssetsBase GetRootAsITurntableConnectorAssetsBase(ByteBuffer _bb)
	{
		return GetRootAsITurntableConnectorAssetsBase(_bb, default);
	}

	public static ITurntableConnectorAssetsBase GetRootAsITurntableConnectorAssetsBase(ByteBuffer _bb, ITurntableConnectorAssetsBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITurntableConnectorAssetsBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITurntableConnectorAssetsBase> CreateITurntableConnectorAssetsBase(FlatBufferBuilder builder, ETurntableConnectorGameplayType Type = ETurntableConnectorGameplayType.CircuitConnect)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndITurntableConnectorAssetsBase(builder);
	}

	public static void StartITurntableConnectorAssetsBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ETurntableConnectorGameplayType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ITurntableConnectorAssetsBase> EndITurntableConnectorAssetsBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITurntableConnectorAssetsBase>(builder.EndTable());
	}

	public ITurntableConnectorAssetsBaseT UnPack()
	{
		ITurntableConnectorAssetsBaseT turntableConnectorAssetsBaseT = new ITurntableConnectorAssetsBaseT();
		UnPackTo(turntableConnectorAssetsBaseT);
		return turntableConnectorAssetsBaseT;
	}

	public void UnPackTo(ITurntableConnectorAssetsBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ITurntableConnectorAssetsBase> Pack(FlatBufferBuilder builder, ITurntableConnectorAssetsBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITurntableConnectorAssetsBase(builder, _o.Type);
	}
}
