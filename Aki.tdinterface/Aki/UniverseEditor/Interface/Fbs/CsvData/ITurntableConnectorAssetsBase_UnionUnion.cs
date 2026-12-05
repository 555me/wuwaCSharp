using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public class ITurntableConnectorAssetsBase_UnionUnion
{
	public ITurntableConnectorAssetsBase_Union Type { get; set; }

	public object Value { get; set; }

	public ITurntableConnectorAssetsBase_UnionUnion()
	{
		Type = ITurntableConnectorAssetsBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITurntableConnectorAssetsBaseT AsITurntableConnectorAssetsBase()
	{
		return As<ITurntableConnectorAssetsBaseT>();
	}

	public static ITurntableConnectorAssetsBase_UnionUnion FromITurntableConnectorAssetsBase(ITurntableConnectorAssetsBaseT _iturntableconnectorassetsbase)
	{
		return new ITurntableConnectorAssetsBase_UnionUnion
		{
			Type = ITurntableConnectorAssetsBase_Union.ITurntableConnectorAssetsBase,
			Value = _iturntableconnectorassetsbase
		};
	}

	public ICircuitConnectAssetsT AsICircuitConnectAssets()
	{
		return As<ICircuitConnectAssetsT>();
	}

	public static ITurntableConnectorAssetsBase_UnionUnion FromICircuitConnectAssets(ICircuitConnectAssetsT _icircuitconnectassets)
	{
		return new ITurntableConnectorAssetsBase_UnionUnion
		{
			Type = ITurntableConnectorAssetsBase_Union.ICircuitConnectAssets,
			Value = _icircuitconnectassets
		};
	}

	public static int Pack(FlatBufferBuilder builder, ITurntableConnectorAssetsBase_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ITurntableConnectorAssetsBase_Union.ITurntableConnectorAssetsBase => ITurntableConnectorAssetsBase.Pack(builder, _o.AsITurntableConnectorAssetsBase()).Value, 
			ITurntableConnectorAssetsBase_Union.ICircuitConnectAssets => ICircuitConnectAssets.Pack(builder, _o.AsICircuitConnectAssets()).Value, 
			_ => 0, 
		};
	}
}
