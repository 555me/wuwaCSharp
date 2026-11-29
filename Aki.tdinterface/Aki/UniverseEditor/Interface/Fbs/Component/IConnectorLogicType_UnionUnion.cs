using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IConnectorLogicType_UnionUnion
{
	public IConnectorLogicType_Union Type { get; set; }

	public object Value { get; set; }

	public IConnectorLogicType_UnionUnion()
	{
		Type = IConnectorLogicType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IConnectorLogicTypeT AsIConnectorLogicType()
	{
		return As<IConnectorLogicTypeT>();
	}

	public static IConnectorLogicType_UnionUnion FromIConnectorLogicType(IConnectorLogicTypeT _iconnectorlogictype)
	{
		return new IConnectorLogicType_UnionUnion
		{
			Type = IConnectorLogicType_Union.IConnectorLogicType,
			Value = _iconnectorlogictype
		};
	}

	public IConnectorRangeT AsIConnectorRange()
	{
		return As<IConnectorRangeT>();
	}

	public static IConnectorLogicType_UnionUnion FromIConnectorRange(IConnectorRangeT _iconnectorrange)
	{
		return new IConnectorLogicType_UnionUnion
		{
			Type = IConnectorLogicType_Union.IConnectorRange,
			Value = _iconnectorrange
		};
	}

	public IConnectorPointToPointPathAdvanceT AsIConnectorPointToPointPathAdvance()
	{
		return As<IConnectorPointToPointPathAdvanceT>();
	}

	public static IConnectorLogicType_UnionUnion FromIConnectorPointToPointPathAdvance(IConnectorPointToPointPathAdvanceT _iconnectorpointtopointpathadvance)
	{
		return new IConnectorLogicType_UnionUnion
		{
			Type = IConnectorLogicType_Union.IConnectorPointToPointPathAdvance,
			Value = _iconnectorpointtopointpathadvance
		};
	}

	public static int Pack(FlatBufferBuilder builder, IConnectorLogicType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IConnectorLogicType_Union.IConnectorLogicType => IConnectorLogicType.Pack(builder, _o.AsIConnectorLogicType()).Value, 
			IConnectorLogicType_Union.IConnectorRange => IConnectorRange.Pack(builder, _o.AsIConnectorRange()).Value, 
			IConnectorLogicType_Union.IConnectorPointToPointPathAdvance => IConnectorPointToPointPathAdvance.Pack(builder, _o.AsIConnectorPointToPointPathAdvance()).Value, 
			_ => 0, 
		};
	}
}
