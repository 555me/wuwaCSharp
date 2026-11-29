using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class INpcLeisureInteractType_UnionUnion
{
	public INpcLeisureInteractType_Union Type { get; set; }

	public object Value { get; set; }

	public INpcLeisureInteractType_UnionUnion()
	{
		Type = INpcLeisureInteractType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public INpcLeisureInteractTypeT AsINpcLeisureInteractType()
	{
		return As<INpcLeisureInteractTypeT>();
	}

	public static INpcLeisureInteractType_UnionUnion FromINpcLeisureInteractType(INpcLeisureInteractTypeT _inpcleisureinteracttype)
	{
		return new INpcLeisureInteractType_UnionUnion
		{
			Type = INpcLeisureInteractType_Union.INpcLeisureInteractType,
			Value = _inpcleisureinteracttype
		};
	}

	public INpcSitDownT AsINpcSitDown()
	{
		return As<INpcSitDownT>();
	}

	public static INpcLeisureInteractType_UnionUnion FromINpcSitDown(INpcSitDownT _inpcsitdown)
	{
		return new INpcLeisureInteractType_UnionUnion
		{
			Type = INpcLeisureInteractType_Union.INpcSitDown,
			Value = _inpcsitdown
		};
	}

	public INpcSwingT AsINpcSwing()
	{
		return As<INpcSwingT>();
	}

	public static INpcLeisureInteractType_UnionUnion FromINpcSwing(INpcSwingT _inpcswing)
	{
		return new INpcLeisureInteractType_UnionUnion
		{
			Type = INpcLeisureInteractType_Union.INpcSwing,
			Value = _inpcswing
		};
	}

	public INpcSwingGetUpT AsINpcSwingGetUp()
	{
		return As<INpcSwingGetUpT>();
	}

	public static INpcLeisureInteractType_UnionUnion FromINpcSwingGetUp(INpcSwingGetUpT _inpcswinggetup)
	{
		return new INpcLeisureInteractType_UnionUnion
		{
			Type = INpcLeisureInteractType_Union.INpcSwingGetUp,
			Value = _inpcswinggetup
		};
	}

	public INpcExitCurrentInteractT AsINpcExitCurrentInteract()
	{
		return As<INpcExitCurrentInteractT>();
	}

	public static INpcLeisureInteractType_UnionUnion FromINpcExitCurrentInteract(INpcExitCurrentInteractT _inpcexitcurrentinteract)
	{
		return new INpcLeisureInteractType_UnionUnion
		{
			Type = INpcLeisureInteractType_Union.INpcExitCurrentInteract,
			Value = _inpcexitcurrentinteract
		};
	}

	public static int Pack(FlatBufferBuilder builder, INpcLeisureInteractType_UnionUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			INpcLeisureInteractType_Union.INpcLeisureInteractType => INpcLeisureInteractType.Pack(builder, _o.AsINpcLeisureInteractType()).Value, 
			INpcLeisureInteractType_Union.INpcSitDown => INpcSitDown.Pack(builder, _o.AsINpcSitDown()).Value, 
			INpcLeisureInteractType_Union.INpcSwing => INpcSwing.Pack(builder, _o.AsINpcSwing()).Value, 
			INpcLeisureInteractType_Union.INpcSwingGetUp => INpcSwingGetUp.Pack(builder, _o.AsINpcSwingGetUp()).Value, 
			INpcLeisureInteractType_Union.INpcExitCurrentInteract => INpcExitCurrentInteract.Pack(builder, _o.AsINpcExitCurrentInteract()).Value, 
			_ => 0, 
		};
	}
}
