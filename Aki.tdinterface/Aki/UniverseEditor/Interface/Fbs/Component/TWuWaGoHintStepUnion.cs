using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TWuWaGoHintStepUnion
{
	public TWuWaGoHintStep Type { get; set; }

	public object Value { get; set; }

	public TWuWaGoHintStepUnion()
	{
		Type = TWuWaGoHintStep.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IWuWaGoHintStepInteractT AsIWuWaGoHintStepInteract()
	{
		return As<IWuWaGoHintStepInteractT>();
	}

	public static TWuWaGoHintStepUnion FromIWuWaGoHintStepInteract(IWuWaGoHintStepInteractT _iwuwagohintstepinteract)
	{
		return new TWuWaGoHintStepUnion
		{
			Type = TWuWaGoHintStep.IWuWaGoHintStepInteract,
			Value = _iwuwagohintstepinteract
		};
	}

	public IWuWaGoHintStepMoveT AsIWuWaGoHintStepMove()
	{
		return As<IWuWaGoHintStepMoveT>();
	}

	public static TWuWaGoHintStepUnion FromIWuWaGoHintStepMove(IWuWaGoHintStepMoveT _iwuwagohintstepmove)
	{
		return new TWuWaGoHintStepUnion
		{
			Type = TWuWaGoHintStep.IWuWaGoHintStepMove,
			Value = _iwuwagohintstepmove
		};
	}

	public static int Pack(FlatBufferBuilder builder, TWuWaGoHintStepUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TWuWaGoHintStep.IWuWaGoHintStepInteract => IWuWaGoHintStepInteract.Pack(builder, _o.AsIWuWaGoHintStepInteract()).Value, 
			TWuWaGoHintStep.IWuWaGoHintStepMove => IWuWaGoHintStepMove.Pack(builder, _o.AsIWuWaGoHintStepMove()).Value, 
			_ => 0, 
		};
	}
}
