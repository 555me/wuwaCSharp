using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TNpcLeisureInteractOpUnion
{
	public TNpcLeisureInteractOp Type { get; set; }

	public object Value { get; set; }

	public TNpcLeisureInteractOpUnion()
	{
		Type = TNpcLeisureInteractOp.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public INpcExitCurrentInteractT AsINpcExitCurrentInteract()
	{
		return As<INpcExitCurrentInteractT>();
	}

	public static TNpcLeisureInteractOpUnion FromINpcExitCurrentInteract(INpcExitCurrentInteractT _inpcexitcurrentinteract)
	{
		return new TNpcLeisureInteractOpUnion
		{
			Type = TNpcLeisureInteractOp.INpcExitCurrentInteract,
			Value = _inpcexitcurrentinteract
		};
	}

	public INpcSitDownT AsINpcSitDown()
	{
		return As<INpcSitDownT>();
	}

	public static TNpcLeisureInteractOpUnion FromINpcSitDown(INpcSitDownT _inpcsitdown)
	{
		return new TNpcLeisureInteractOpUnion
		{
			Type = TNpcLeisureInteractOp.INpcSitDown,
			Value = _inpcsitdown
		};
	}

	public INpcSwingT AsINpcSwing()
	{
		return As<INpcSwingT>();
	}

	public static TNpcLeisureInteractOpUnion FromINpcSwing(INpcSwingT _inpcswing)
	{
		return new TNpcLeisureInteractOpUnion
		{
			Type = TNpcLeisureInteractOp.INpcSwing,
			Value = _inpcswing
		};
	}

	public INpcSwingGetUpT AsINpcSwingGetUp()
	{
		return As<INpcSwingGetUpT>();
	}

	public static TNpcLeisureInteractOpUnion FromINpcSwingGetUp(INpcSwingGetUpT _inpcswinggetup)
	{
		return new TNpcLeisureInteractOpUnion
		{
			Type = TNpcLeisureInteractOp.INpcSwingGetUp,
			Value = _inpcswinggetup
		};
	}

	public static int Pack(FlatBufferBuilder builder, TNpcLeisureInteractOpUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TNpcLeisureInteractOp.INpcExitCurrentInteract => INpcExitCurrentInteract.Pack(builder, _o.AsINpcExitCurrentInteract()).Value, 
			TNpcLeisureInteractOp.INpcSitDown => INpcSitDown.Pack(builder, _o.AsINpcSitDown()).Value, 
			TNpcLeisureInteractOp.INpcSwing => INpcSwing.Pack(builder, _o.AsINpcSwing()).Value, 
			TNpcLeisureInteractOp.INpcSwingGetUp => INpcSwingGetUp.Pack(builder, _o.AsINpcSwingGetUp()).Value, 
			_ => 0, 
		};
	}
}
