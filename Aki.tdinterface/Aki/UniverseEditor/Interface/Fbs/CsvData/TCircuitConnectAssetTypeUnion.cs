using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public class TCircuitConnectAssetTypeUnion
{
	public TCircuitConnectAssetType Type { get; set; }

	public object Value { get; set; }

	public TCircuitConnectAssetTypeUnion()
	{
		Type = TCircuitConnectAssetType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICircuitConnectCurveAssetT AsICircuitConnectCurveAsset()
	{
		return As<ICircuitConnectCurveAssetT>();
	}

	public static TCircuitConnectAssetTypeUnion FromICircuitConnectCurveAsset(ICircuitConnectCurveAssetT _icircuitconnectcurveasset)
	{
		return new TCircuitConnectAssetTypeUnion
		{
			Type = TCircuitConnectAssetType.ICircuitConnectCurveAsset,
			Value = _icircuitconnectcurveasset
		};
	}

	public ICircuitConnectOutputPortAssetT AsICircuitConnectOutputPortAsset()
	{
		return As<ICircuitConnectOutputPortAssetT>();
	}

	public static TCircuitConnectAssetTypeUnion FromICircuitConnectOutputPortAsset(ICircuitConnectOutputPortAssetT _icircuitconnectoutputportasset)
	{
		return new TCircuitConnectAssetTypeUnion
		{
			Type = TCircuitConnectAssetType.ICircuitConnectOutputPortAsset,
			Value = _icircuitconnectoutputportasset
		};
	}

	public ICircuitConnectPowerPortAssetT AsICircuitConnectPowerPortAsset()
	{
		return As<ICircuitConnectPowerPortAssetT>();
	}

	public static TCircuitConnectAssetTypeUnion FromICircuitConnectPowerPortAsset(ICircuitConnectPowerPortAssetT _icircuitconnectpowerportasset)
	{
		return new TCircuitConnectAssetTypeUnion
		{
			Type = TCircuitConnectAssetType.ICircuitConnectPowerPortAsset,
			Value = _icircuitconnectpowerportasset
		};
	}

	public ICircuitConnectStraightAssetT AsICircuitConnectStraightAsset()
	{
		return As<ICircuitConnectStraightAssetT>();
	}

	public static TCircuitConnectAssetTypeUnion FromICircuitConnectStraightAsset(ICircuitConnectStraightAssetT _icircuitconnectstraightasset)
	{
		return new TCircuitConnectAssetTypeUnion
		{
			Type = TCircuitConnectAssetType.ICircuitConnectStraightAsset,
			Value = _icircuitconnectstraightasset
		};
	}

	public static int Pack(FlatBufferBuilder builder, TCircuitConnectAssetTypeUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TCircuitConnectAssetType.ICircuitConnectCurveAsset => ICircuitConnectCurveAsset.Pack(builder, _o.AsICircuitConnectCurveAsset()).Value, 
			TCircuitConnectAssetType.ICircuitConnectOutputPortAsset => ICircuitConnectOutputPortAsset.Pack(builder, _o.AsICircuitConnectOutputPortAsset()).Value, 
			TCircuitConnectAssetType.ICircuitConnectPowerPortAsset => ICircuitConnectPowerPortAsset.Pack(builder, _o.AsICircuitConnectPowerPortAsset()).Value, 
			TCircuitConnectAssetType.ICircuitConnectStraightAsset => ICircuitConnectStraightAsset.Pack(builder, _o.AsICircuitConnectStraightAsset()).Value, 
			_ => 0, 
		};
	}
}
