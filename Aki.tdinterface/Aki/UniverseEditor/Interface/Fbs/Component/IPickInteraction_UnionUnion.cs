using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPickInteraction_UnionUnion
{
	public IPickInteraction_Union Type { get; set; }

	public object Value { get; set; }

	public IPickInteraction_UnionUnion()
	{
		Type = IPickInteraction_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPickInteractionT AsIPickInteraction()
	{
		return As<IPickInteractionT>();
	}

	public static IPickInteraction_UnionUnion FromIPickInteraction(IPickInteractionT _ipickinteraction)
	{
		return new IPickInteraction_UnionUnion
		{
			Type = IPickInteraction_Union.IPickInteraction,
			Value = _ipickinteraction
		};
	}

	public IChessmanPickInteractionT AsIChessmanPickInteraction()
	{
		return As<IChessmanPickInteractionT>();
	}

	public static IPickInteraction_UnionUnion FromIChessmanPickInteraction(IChessmanPickInteractionT _ichessmanpickinteraction)
	{
		return new IPickInteraction_UnionUnion
		{
			Type = IPickInteraction_Union.IChessmanPickInteraction,
			Value = _ichessmanpickinteraction
		};
	}

	public static int Pack(FlatBufferBuilder builder, IPickInteraction_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IPickInteraction_Union.IPickInteraction => IPickInteraction.Pack(builder, _o.AsIPickInteraction()).Value, 
			IPickInteraction_Union.IChessmanPickInteraction => IChessmanPickInteraction.Pack(builder, _o.AsIChessmanPickInteraction()).Value, 
			_ => 0, 
		};
	}
}
