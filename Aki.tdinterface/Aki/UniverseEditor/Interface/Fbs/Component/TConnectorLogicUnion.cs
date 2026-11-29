using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TConnectorLogicUnion
{
	public TConnectorLogic Type { get; set; }

	public object Value { get; set; }

	public TConnectorLogicUnion()
	{
		Type = TConnectorLogic.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IConnectorPointToPointPathAdvanceT AsIConnectorPointToPointPathAdvance()
	{
		return As<IConnectorPointToPointPathAdvanceT>();
	}

	public static TConnectorLogicUnion FromIConnectorPointToPointPathAdvance(IConnectorPointToPointPathAdvanceT _iconnectorpointtopointpathadvance)
	{
		return new TConnectorLogicUnion
		{
			Type = TConnectorLogic.IConnectorPointToPointPathAdvance,
			Value = _iconnectorpointtopointpathadvance
		};
	}

	public IConnectorRangeT AsIConnectorRange()
	{
		return As<IConnectorRangeT>();
	}

	public static TConnectorLogicUnion FromIConnectorRange(IConnectorRangeT _iconnectorrange)
	{
		return new TConnectorLogicUnion
		{
			Type = TConnectorLogic.IConnectorRange,
			Value = _iconnectorrange
		};
	}

	public static int Pack(FlatBufferBuilder builder, TConnectorLogicUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TConnectorLogic.IConnectorPointToPointPathAdvance => IConnectorPointToPointPathAdvance.Pack(builder, _o.AsIConnectorPointToPointPathAdvance()).Value, 
			TConnectorLogic.IConnectorRange => IConnectorRange.Pack(builder, _o.AsIConnectorRange()).Value, 
			_ => 0, 
		};
	}
}
