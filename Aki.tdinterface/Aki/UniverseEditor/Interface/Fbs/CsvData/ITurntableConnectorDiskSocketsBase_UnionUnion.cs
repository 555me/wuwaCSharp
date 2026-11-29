using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public class ITurntableConnectorDiskSocketsBase_UnionUnion
{
	public ITurntableConnectorDiskSocketsBase_Union Type { get; set; }

	public object Value { get; set; }

	public ITurntableConnectorDiskSocketsBase_UnionUnion()
	{
		Type = ITurntableConnectorDiskSocketsBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITurntableConnectorDiskSocketsBaseT AsITurntableConnectorDiskSocketsBase()
	{
		return As<ITurntableConnectorDiskSocketsBaseT>();
	}

	public static ITurntableConnectorDiskSocketsBase_UnionUnion FromITurntableConnectorDiskSocketsBase(ITurntableConnectorDiskSocketsBaseT _iturntableconnectordisksocketsbase)
	{
		return new ITurntableConnectorDiskSocketsBase_UnionUnion
		{
			Type = ITurntableConnectorDiskSocketsBase_Union.ITurntableConnectorDiskSocketsBase,
			Value = _iturntableconnectordisksocketsbase
		};
	}

	public ITurntableConnectorNormalDiskSocketsT AsITurntableConnectorNormalDiskSockets()
	{
		return As<ITurntableConnectorNormalDiskSocketsT>();
	}

	public static ITurntableConnectorDiskSocketsBase_UnionUnion FromITurntableConnectorNormalDiskSockets(ITurntableConnectorNormalDiskSocketsT _iturntableconnectornormaldisksockets)
	{
		return new ITurntableConnectorDiskSocketsBase_UnionUnion
		{
			Type = ITurntableConnectorDiskSocketsBase_Union.ITurntableConnectorNormalDiskSockets,
			Value = _iturntableconnectornormaldisksockets
		};
	}

	public static int Pack(FlatBufferBuilder builder, ITurntableConnectorDiskSocketsBase_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ITurntableConnectorDiskSocketsBase_Union.ITurntableConnectorDiskSocketsBase => ITurntableConnectorDiskSocketsBase.Pack(builder, _o.AsITurntableConnectorDiskSocketsBase()).Value, 
			ITurntableConnectorDiskSocketsBase_Union.ITurntableConnectorNormalDiskSockets => ITurntableConnectorNormalDiskSockets.Pack(builder, _o.AsITurntableConnectorNormalDiskSockets()).Value, 
			_ => 0, 
		};
	}
}
