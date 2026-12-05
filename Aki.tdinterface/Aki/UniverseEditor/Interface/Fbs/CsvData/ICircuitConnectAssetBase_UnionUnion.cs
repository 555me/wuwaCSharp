using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public class ICircuitConnectAssetBase_UnionUnion
{
	public ICircuitConnectAssetBase_Union Type { get; set; }

	public object Value { get; set; }

	public ICircuitConnectAssetBase_UnionUnion()
	{
		Type = ICircuitConnectAssetBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICircuitConnectAssetBaseT AsICircuitConnectAssetBase()
	{
		return As<ICircuitConnectAssetBaseT>();
	}

	public static ICircuitConnectAssetBase_UnionUnion FromICircuitConnectAssetBase(ICircuitConnectAssetBaseT _icircuitconnectassetbase)
	{
		return new ICircuitConnectAssetBase_UnionUnion
		{
			Type = ICircuitConnectAssetBase_Union.ICircuitConnectAssetBase,
			Value = _icircuitconnectassetbase
		};
	}

	public ICircuitConnectStraightAssetT AsICircuitConnectStraightAsset()
	{
		return As<ICircuitConnectStraightAssetT>();
	}

	public static ICircuitConnectAssetBase_UnionUnion FromICircuitConnectStraightAsset(ICircuitConnectStraightAssetT _icircuitconnectstraightasset)
	{
		return new ICircuitConnectAssetBase_UnionUnion
		{
			Type = ICircuitConnectAssetBase_Union.ICircuitConnectStraightAsset,
			Value = _icircuitconnectstraightasset
		};
	}

	public ICircuitConnectCurveAssetT AsICircuitConnectCurveAsset()
	{
		return As<ICircuitConnectCurveAssetT>();
	}

	public static ICircuitConnectAssetBase_UnionUnion FromICircuitConnectCurveAsset(ICircuitConnectCurveAssetT _icircuitconnectcurveasset)
	{
		return new ICircuitConnectAssetBase_UnionUnion
		{
			Type = ICircuitConnectAssetBase_Union.ICircuitConnectCurveAsset,
			Value = _icircuitconnectcurveasset
		};
	}

	public ICircuitConnectPowerPortAssetT AsICircuitConnectPowerPortAsset()
	{
		return As<ICircuitConnectPowerPortAssetT>();
	}

	public static ICircuitConnectAssetBase_UnionUnion FromICircuitConnectPowerPortAsset(ICircuitConnectPowerPortAssetT _icircuitconnectpowerportasset)
	{
		return new ICircuitConnectAssetBase_UnionUnion
		{
			Type = ICircuitConnectAssetBase_Union.ICircuitConnectPowerPortAsset,
			Value = _icircuitconnectpowerportasset
		};
	}

	public ICircuitConnectOutputPortAssetT AsICircuitConnectOutputPortAsset()
	{
		return As<ICircuitConnectOutputPortAssetT>();
	}

	public static ICircuitConnectAssetBase_UnionUnion FromICircuitConnectOutputPortAsset(ICircuitConnectOutputPortAssetT _icircuitconnectoutputportasset)
	{
		return new ICircuitConnectAssetBase_UnionUnion
		{
			Type = ICircuitConnectAssetBase_Union.ICircuitConnectOutputPortAsset,
			Value = _icircuitconnectoutputportasset
		};
	}

	public static int Pack(FlatBufferBuilder builder, ICircuitConnectAssetBase_UnionUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ICircuitConnectAssetBase_Union.ICircuitConnectAssetBase => ICircuitConnectAssetBase.Pack(builder, _o.AsICircuitConnectAssetBase()).Value, 
			ICircuitConnectAssetBase_Union.ICircuitConnectStraightAsset => ICircuitConnectStraightAsset.Pack(builder, _o.AsICircuitConnectStraightAsset()).Value, 
			ICircuitConnectAssetBase_Union.ICircuitConnectCurveAsset => ICircuitConnectCurveAsset.Pack(builder, _o.AsICircuitConnectCurveAsset()).Value, 
			ICircuitConnectAssetBase_Union.ICircuitConnectPowerPortAsset => ICircuitConnectPowerPortAsset.Pack(builder, _o.AsICircuitConnectPowerPortAsset()).Value, 
			ICircuitConnectAssetBase_Union.ICircuitConnectOutputPortAsset => ICircuitConnectOutputPortAsset.Pack(builder, _o.AsICircuitConnectOutputPortAsset()).Value, 
			_ => 0, 
		};
	}
}
