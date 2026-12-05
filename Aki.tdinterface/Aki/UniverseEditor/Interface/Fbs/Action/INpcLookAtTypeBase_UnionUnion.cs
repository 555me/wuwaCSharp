using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class INpcLookAtTypeBase_UnionUnion
{
	public INpcLookAtTypeBase_Union Type { get; set; }

	public object Value { get; set; }

	public INpcLookAtTypeBase_UnionUnion()
	{
		Type = INpcLookAtTypeBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public INpcLookAtTypeBaseT AsINpcLookAtTypeBase()
	{
		return As<INpcLookAtTypeBaseT>();
	}

	public static INpcLookAtTypeBase_UnionUnion FromINpcLookAtTypeBase(INpcLookAtTypeBaseT _inpclookattypebase)
	{
		return new INpcLookAtTypeBase_UnionUnion
		{
			Type = INpcLookAtTypeBase_Union.INpcLookAtTypeBase,
			Value = _inpclookattypebase
		};
	}

	public INpcLookAtPlayerT AsINpcLookAtPlayer()
	{
		return As<INpcLookAtPlayerT>();
	}

	public static INpcLookAtTypeBase_UnionUnion FromINpcLookAtPlayer(INpcLookAtPlayerT _inpclookatplayer)
	{
		return new INpcLookAtTypeBase_UnionUnion
		{
			Type = INpcLookAtTypeBase_Union.INpcLookAtPlayer,
			Value = _inpclookatplayer
		};
	}

	public INpcLookAtEntityT AsINpcLookAtEntity()
	{
		return As<INpcLookAtEntityT>();
	}

	public static INpcLookAtTypeBase_UnionUnion FromINpcLookAtEntity(INpcLookAtEntityT _inpclookatentity)
	{
		return new INpcLookAtTypeBase_UnionUnion
		{
			Type = INpcLookAtTypeBase_Union.INpcLookAtEntity,
			Value = _inpclookatentity
		};
	}

	public INpcLookAtPositionT AsINpcLookAtPosition()
	{
		return As<INpcLookAtPositionT>();
	}

	public static INpcLookAtTypeBase_UnionUnion FromINpcLookAtPosition(INpcLookAtPositionT _inpclookatposition)
	{
		return new INpcLookAtTypeBase_UnionUnion
		{
			Type = INpcLookAtTypeBase_Union.INpcLookAtPosition,
			Value = _inpclookatposition
		};
	}

	public static int Pack(FlatBufferBuilder builder, INpcLookAtTypeBase_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			INpcLookAtTypeBase_Union.INpcLookAtTypeBase => INpcLookAtTypeBase.Pack(builder, _o.AsINpcLookAtTypeBase()).Value, 
			INpcLookAtTypeBase_Union.INpcLookAtPlayer => INpcLookAtPlayer.Pack(builder, _o.AsINpcLookAtPlayer()).Value, 
			INpcLookAtTypeBase_Union.INpcLookAtEntity => INpcLookAtEntity.Pack(builder, _o.AsINpcLookAtEntity()).Value, 
			INpcLookAtTypeBase_Union.INpcLookAtPosition => INpcLookAtPosition.Pack(builder, _o.AsINpcLookAtPosition()).Value, 
			_ => 0, 
		};
	}
}
