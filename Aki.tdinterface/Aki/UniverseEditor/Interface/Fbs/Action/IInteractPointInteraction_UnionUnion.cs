using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IInteractPointInteraction_UnionUnion
{
	public IInteractPointInteraction_Union Type { get; set; }

	public object Value { get; set; }

	public IInteractPointInteraction_UnionUnion()
	{
		Type = IInteractPointInteraction_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IInteractPointInteractionT AsIInteractPointInteraction()
	{
		return As<IInteractPointInteractionT>();
	}

	public static IInteractPointInteraction_UnionUnion FromIInteractPointInteraction(IInteractPointInteractionT _iinteractpointinteraction)
	{
		return new IInteractPointInteraction_UnionUnion
		{
			Type = IInteractPointInteraction_Union.IInteractPointInteraction,
			Value = _iinteractpointinteraction
		};
	}

	public IDragInteractPointInteractionT AsIDragInteractPointInteraction()
	{
		return As<IDragInteractPointInteractionT>();
	}

	public static IInteractPointInteraction_UnionUnion FromIDragInteractPointInteraction(IDragInteractPointInteractionT _idraginteractpointinteraction)
	{
		return new IInteractPointInteraction_UnionUnion
		{
			Type = IInteractPointInteraction_Union.IDragInteractPointInteraction,
			Value = _idraginteractpointinteraction
		};
	}

	public static int Pack(FlatBufferBuilder builder, IInteractPointInteraction_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IInteractPointInteraction_Union.IInteractPointInteraction => IInteractPointInteraction.Pack(builder, _o.AsIInteractPointInteraction()).Value, 
			IInteractPointInteraction_Union.IDragInteractPointInteraction => IDragInteractPointInteraction.Pack(builder, _o.AsIDragInteractPointInteraction()).Value, 
			_ => 0, 
		};
	}
}
