using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IConnectorPathAdvanceVisual_UnionUnion
{
	public IConnectorPathAdvanceVisual_Union Type { get; set; }

	public object Value { get; set; }

	public IConnectorPathAdvanceVisual_UnionUnion()
	{
		Type = IConnectorPathAdvanceVisual_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IConnectorPathAdvanceVisualT AsIConnectorPathAdvanceVisual()
	{
		return As<IConnectorPathAdvanceVisualT>();
	}

	public static IConnectorPathAdvanceVisual_UnionUnion FromIConnectorPathAdvanceVisual(IConnectorPathAdvanceVisualT _iconnectorpathadvancevisual)
	{
		return new IConnectorPathAdvanceVisual_UnionUnion
		{
			Type = IConnectorPathAdvanceVisual_Union.IConnectorPathAdvanceVisual,
			Value = _iconnectorpathadvancevisual
		};
	}

	public IConnectorPathAdvanceVasePlantVisualT AsIConnectorPathAdvanceVasePlantVisual()
	{
		return As<IConnectorPathAdvanceVasePlantVisualT>();
	}

	public static IConnectorPathAdvanceVisual_UnionUnion FromIConnectorPathAdvanceVasePlantVisual(IConnectorPathAdvanceVasePlantVisualT _iconnectorpathadvancevaseplantvisual)
	{
		return new IConnectorPathAdvanceVisual_UnionUnion
		{
			Type = IConnectorPathAdvanceVisual_Union.IConnectorPathAdvanceVasePlantVisual,
			Value = _iconnectorpathadvancevaseplantvisual
		};
	}

	public static int Pack(FlatBufferBuilder builder, IConnectorPathAdvanceVisual_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IConnectorPathAdvanceVisual_Union.IConnectorPathAdvanceVisual => IConnectorPathAdvanceVisual.Pack(builder, _o.AsIConnectorPathAdvanceVisual()).Value, 
			IConnectorPathAdvanceVisual_Union.IConnectorPathAdvanceVasePlantVisual => IConnectorPathAdvanceVasePlantVisual.Pack(builder, _o.AsIConnectorPathAdvanceVasePlantVisual()).Value, 
			_ => 0, 
		};
	}
}
