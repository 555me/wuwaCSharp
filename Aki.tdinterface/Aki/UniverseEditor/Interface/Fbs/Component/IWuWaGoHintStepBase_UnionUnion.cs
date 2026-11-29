using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IWuWaGoHintStepBase_UnionUnion
{
	public IWuWaGoHintStepBase_Union Type { get; set; }

	public object Value { get; set; }

	public IWuWaGoHintStepBase_UnionUnion()
	{
		Type = IWuWaGoHintStepBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IWuWaGoHintStepBaseT AsIWuWaGoHintStepBase()
	{
		return As<IWuWaGoHintStepBaseT>();
	}

	public static IWuWaGoHintStepBase_UnionUnion FromIWuWaGoHintStepBase(IWuWaGoHintStepBaseT _iwuwagohintstepbase)
	{
		return new IWuWaGoHintStepBase_UnionUnion
		{
			Type = IWuWaGoHintStepBase_Union.IWuWaGoHintStepBase,
			Value = _iwuwagohintstepbase
		};
	}

	public IWuWaGoHintStepMoveT AsIWuWaGoHintStepMove()
	{
		return As<IWuWaGoHintStepMoveT>();
	}

	public static IWuWaGoHintStepBase_UnionUnion FromIWuWaGoHintStepMove(IWuWaGoHintStepMoveT _iwuwagohintstepmove)
	{
		return new IWuWaGoHintStepBase_UnionUnion
		{
			Type = IWuWaGoHintStepBase_Union.IWuWaGoHintStepMove,
			Value = _iwuwagohintstepmove
		};
	}

	public IWuWaGoHintStepInteractT AsIWuWaGoHintStepInteract()
	{
		return As<IWuWaGoHintStepInteractT>();
	}

	public static IWuWaGoHintStepBase_UnionUnion FromIWuWaGoHintStepInteract(IWuWaGoHintStepInteractT _iwuwagohintstepinteract)
	{
		return new IWuWaGoHintStepBase_UnionUnion
		{
			Type = IWuWaGoHintStepBase_Union.IWuWaGoHintStepInteract,
			Value = _iwuwagohintstepinteract
		};
	}

	public static int Pack(FlatBufferBuilder builder, IWuWaGoHintStepBase_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IWuWaGoHintStepBase_Union.IWuWaGoHintStepBase => IWuWaGoHintStepBase.Pack(builder, _o.AsIWuWaGoHintStepBase()).Value, 
			IWuWaGoHintStepBase_Union.IWuWaGoHintStepMove => IWuWaGoHintStepMove.Pack(builder, _o.AsIWuWaGoHintStepMove()).Value, 
			IWuWaGoHintStepBase_Union.IWuWaGoHintStepInteract => IWuWaGoHintStepInteract.Pack(builder, _o.AsIWuWaGoHintStepInteract()).Value, 
			_ => 0, 
		};
	}
}
