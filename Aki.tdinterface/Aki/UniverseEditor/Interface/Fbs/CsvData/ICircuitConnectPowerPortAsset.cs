using Aki.UniverseEditor.Interface.Fbs.Component;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public struct ICircuitConnectPowerPortAsset : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICircuitConnectPowerPortAsset GetRootAsICircuitConnectPowerPortAsset(ByteBuffer _bb)
	{
		return GetRootAsICircuitConnectPowerPortAsset(_bb, default);
	}

	public static ICircuitConnectPowerPortAsset GetRootAsICircuitConnectPowerPortAsset(ByteBuffer _bb, ICircuitConnectPowerPortAsset obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICircuitConnectPowerPortAsset __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICircuitConnectPowerPortAsset> CreateICircuitConnectPowerPortAsset(FlatBufferBuilder builder, ECircuitConnectElementType Type = ECircuitConnectElementType.Straight)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndICircuitConnectPowerPortAsset(builder);
	}

	public static void StartICircuitConnectPowerPortAsset(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ECircuitConnectElementType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ICircuitConnectPowerPortAsset> EndICircuitConnectPowerPortAsset(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICircuitConnectPowerPortAsset>(builder.EndTable());
	}

	public ICircuitConnectPowerPortAssetT UnPack()
	{
		ICircuitConnectPowerPortAssetT circuitConnectPowerPortAssetT = new ICircuitConnectPowerPortAssetT();
		UnPackTo(circuitConnectPowerPortAssetT);
		return circuitConnectPowerPortAssetT;
	}

	public void UnPackTo(ICircuitConnectPowerPortAssetT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ICircuitConnectPowerPortAsset> Pack(FlatBufferBuilder builder, ICircuitConnectPowerPortAssetT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICircuitConnectPowerPortAsset(builder, _o.Type);
	}
}
