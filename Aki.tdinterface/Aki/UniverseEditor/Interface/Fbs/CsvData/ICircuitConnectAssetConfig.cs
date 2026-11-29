using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public struct ICircuitConnectAssetConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string AssetPath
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

	public TCircuitConnectAssetType AssetTypeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TCircuitConnectAssetType.NONE;
			}
			return (TCircuitConnectAssetType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICircuitConnectAssetConfig GetRootAsICircuitConnectAssetConfig(ByteBuffer _bb)
	{
		return GetRootAsICircuitConnectAssetConfig(_bb, default);
	}

	public static ICircuitConnectAssetConfig GetRootAsICircuitConnectAssetConfig(ByteBuffer _bb, ICircuitConnectAssetConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICircuitConnectAssetConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetAssetPathBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetAssetPathArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public TTable? AssetType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ICircuitConnectCurveAsset AssetTypeAsICircuitConnectCurveAsset()
	{
		return this.AssetType<ICircuitConnectCurveAsset>().Value;
	}

	public ICircuitConnectOutputPortAsset AssetTypeAsICircuitConnectOutputPortAsset()
	{
		return this.AssetType<ICircuitConnectOutputPortAsset>().Value;
	}

	public ICircuitConnectPowerPortAsset AssetTypeAsICircuitConnectPowerPortAsset()
	{
		return this.AssetType<ICircuitConnectPowerPortAsset>().Value;
	}

	public ICircuitConnectStraightAsset AssetTypeAsICircuitConnectStraightAsset()
	{
		return this.AssetType<ICircuitConnectStraightAsset>().Value;
	}

	public static Offset<ICircuitConnectAssetConfig> CreateICircuitConnectAssetConfig(FlatBufferBuilder builder, StringOffset AssetPathOffset = default(StringOffset), TCircuitConnectAssetType AssetType_type = TCircuitConnectAssetType.NONE, int AssetTypeOffset = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddAssetType(builder, AssetTypeOffset);
		AddAssetPath(builder, AssetPathOffset);
		AddAssetTypeType(builder, AssetType_type);
		return EndICircuitConnectAssetConfig(builder);
	}

	public static void StartICircuitConnectAssetConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddAssetPath(FlatBufferBuilder builder, StringOffset assetPathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, assetPathOffset.Value, 0);
	}

	public static void AddAssetTypeType(FlatBufferBuilder builder, TCircuitConnectAssetType assetTypeType)
	{
		builder.AddByte(1, (byte)assetTypeType, (byte)0);
	}

	public static void AddAssetType(FlatBufferBuilder builder, int assetTypeOffset)
	{
		builder.AddOffset(2, assetTypeOffset, 0);
	}

	public static Offset<ICircuitConnectAssetConfig> EndICircuitConnectAssetConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICircuitConnectAssetConfig>(builder.EndTable());
	}

	public ICircuitConnectAssetConfigT UnPack()
	{
		ICircuitConnectAssetConfigT circuitConnectAssetConfigT = new ICircuitConnectAssetConfigT();
		UnPackTo(circuitConnectAssetConfigT);
		return circuitConnectAssetConfigT;
	}

	public void UnPackTo(ICircuitConnectAssetConfigT _o)
	{
		_o.AssetPath = AssetPath;
		_o.AssetType = new TCircuitConnectAssetTypeUnion();
		_o.AssetType.Type = AssetTypeType;
		switch (AssetTypeType)
		{
		case TCircuitConnectAssetType.ICircuitConnectCurveAsset:
			_o.AssetType.Value = (this.AssetType<ICircuitConnectCurveAsset>().HasValue ? this.AssetType<ICircuitConnectCurveAsset>().Value.UnPack() : null);
			break;
		case TCircuitConnectAssetType.ICircuitConnectOutputPortAsset:
			_o.AssetType.Value = (this.AssetType<ICircuitConnectOutputPortAsset>().HasValue ? this.AssetType<ICircuitConnectOutputPortAsset>().Value.UnPack() : null);
			break;
		case TCircuitConnectAssetType.ICircuitConnectPowerPortAsset:
			_o.AssetType.Value = (this.AssetType<ICircuitConnectPowerPortAsset>().HasValue ? this.AssetType<ICircuitConnectPowerPortAsset>().Value.UnPack() : null);
			break;
		case TCircuitConnectAssetType.ICircuitConnectStraightAsset:
			_o.AssetType.Value = (this.AssetType<ICircuitConnectStraightAsset>().HasValue ? this.AssetType<ICircuitConnectStraightAsset>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<ICircuitConnectAssetConfig> Pack(FlatBufferBuilder builder, ICircuitConnectAssetConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset assetPathOffset = ((_o.AssetPath == null) ? default(StringOffset) : builder.CreateString(_o.AssetPath));
		TCircuitConnectAssetType assetType_type = ((_o.AssetType != null) ? _o.AssetType.Type : TCircuitConnectAssetType.NONE);
		int assetTypeOffset = ((_o.AssetType != null) ? TCircuitConnectAssetTypeUnion.Pack(builder, _o.AssetType) : 0);
		return CreateICircuitConnectAssetConfig(builder, assetPathOffset, assetType_type, assetTypeOffset);
	}
}
