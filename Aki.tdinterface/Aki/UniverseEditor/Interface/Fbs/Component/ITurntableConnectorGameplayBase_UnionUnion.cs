using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITurntableConnectorGameplayBase_UnionUnion
{
	public ITurntableConnectorGameplayBase_Union Type { get; set; }

	public object Value { get; set; }

	public ITurntableConnectorGameplayBase_UnionUnion()
	{
		Type = ITurntableConnectorGameplayBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITurntableConnectorGameplayBaseT AsITurntableConnectorGameplayBase()
	{
		return As<ITurntableConnectorGameplayBaseT>();
	}

	public static ITurntableConnectorGameplayBase_UnionUnion FromITurntableConnectorGameplayBase(ITurntableConnectorGameplayBaseT _iturntableconnectorgameplaybase)
	{
		return new ITurntableConnectorGameplayBase_UnionUnion
		{
			Type = ITurntableConnectorGameplayBase_Union.ITurntableConnectorGameplayBase,
			Value = _iturntableconnectorgameplaybase
		};
	}

	public ICircuitConnectT AsICircuitConnect()
	{
		return As<ICircuitConnectT>();
	}

	public static ITurntableConnectorGameplayBase_UnionUnion FromICircuitConnect(ICircuitConnectT _icircuitconnect)
	{
		return new ITurntableConnectorGameplayBase_UnionUnion
		{
			Type = ITurntableConnectorGameplayBase_Union.ICircuitConnect,
			Value = _icircuitconnect
		};
	}

	public static int Pack(FlatBufferBuilder builder, ITurntableConnectorGameplayBase_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ITurntableConnectorGameplayBase_Union.ITurntableConnectorGameplayBase => ITurntableConnectorGameplayBase.Pack(builder, _o.AsITurntableConnectorGameplayBase()).Value, 
			ITurntableConnectorGameplayBase_Union.ICircuitConnect => ICircuitConnect.Pack(builder, _o.AsICircuitConnect()).Value, 
			_ => 0, 
		};
	}
}
