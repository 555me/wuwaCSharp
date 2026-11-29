using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ICircuitConnect : IFlatbufferObject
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

	public int AssetConfigId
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

	public ICircuitConnectLevelData? LevelData
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(ICircuitConnectLevelData).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICircuitConnect GetRootAsICircuitConnect(ByteBuffer _bb)
	{
		return GetRootAsICircuitConnect(_bb, default);
	}

	public static ICircuitConnect GetRootAsICircuitConnect(ByteBuffer _bb, ICircuitConnect obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICircuitConnect __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICircuitConnect> CreateICircuitConnect(FlatBufferBuilder builder, ETurntableConnectorGameplayType Type = ETurntableConnectorGameplayType.CircuitConnect, int AssetConfigId = 0, Offset<ICircuitConnectLevelData> LevelDataOffset = default(Offset<ICircuitConnectLevelData>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddLevelData(builder, LevelDataOffset);
		AddAssetConfigId(builder, AssetConfigId);
		AddType(builder, Type);
		return EndICircuitConnect(builder);
	}

	public static void StartICircuitConnect(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ETurntableConnectorGameplayType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddAssetConfigId(FlatBufferBuilder builder, int assetConfigId)
	{
		builder.AddInt(1, assetConfigId, 0);
	}

	public static void AddLevelData(FlatBufferBuilder builder, Offset<ICircuitConnectLevelData> levelDataOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, levelDataOffset.Value, 0);
	}

	public static Offset<ICircuitConnect> EndICircuitConnect(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICircuitConnect>(builder.EndTable());
	}

	public ICircuitConnectT UnPack()
	{
		ICircuitConnectT circuitConnectT = new ICircuitConnectT();
		UnPackTo(circuitConnectT);
		return circuitConnectT;
	}

	public void UnPackTo(ICircuitConnectT _o)
	{
		_o.Type = Type;
		_o.AssetConfigId = AssetConfigId;
		_o.LevelData = (LevelData.HasValue ? LevelData.Value.UnPack() : null);
	}

	public static Offset<ICircuitConnect> Pack(FlatBufferBuilder builder, ICircuitConnectT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ICircuitConnectLevelData> levelDataOffset = ((_o.LevelData == null) ? default(Offset<ICircuitConnectLevelData>) : ICircuitConnectLevelData.Pack(builder, _o.LevelData));
		return CreateICircuitConnect(builder, _o.Type, _o.AssetConfigId, levelDataOffset);
	}
}
