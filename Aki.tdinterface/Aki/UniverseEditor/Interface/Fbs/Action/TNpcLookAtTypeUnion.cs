using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TNpcLookAtTypeUnion
{
	public TNpcLookAtType Type { get; set; }

	public object Value { get; set; }

	public TNpcLookAtTypeUnion()
	{
		Type = TNpcLookAtType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public INpcLookAtEntityT AsINpcLookAtEntity()
	{
		return As<INpcLookAtEntityT>();
	}

	public static TNpcLookAtTypeUnion FromINpcLookAtEntity(INpcLookAtEntityT _inpclookatentity)
	{
		return new TNpcLookAtTypeUnion
		{
			Type = TNpcLookAtType.INpcLookAtEntity,
			Value = _inpclookatentity
		};
	}

	public INpcLookAtPlayerT AsINpcLookAtPlayer()
	{
		return As<INpcLookAtPlayerT>();
	}

	public static TNpcLookAtTypeUnion FromINpcLookAtPlayer(INpcLookAtPlayerT _inpclookatplayer)
	{
		return new TNpcLookAtTypeUnion
		{
			Type = TNpcLookAtType.INpcLookAtPlayer,
			Value = _inpclookatplayer
		};
	}

	public INpcLookAtPositionT AsINpcLookAtPosition()
	{
		return As<INpcLookAtPositionT>();
	}

	public static TNpcLookAtTypeUnion FromINpcLookAtPosition(INpcLookAtPositionT _inpclookatposition)
	{
		return new TNpcLookAtTypeUnion
		{
			Type = TNpcLookAtType.INpcLookAtPosition,
			Value = _inpclookatposition
		};
	}

	public static int Pack(FlatBufferBuilder builder, TNpcLookAtTypeUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TNpcLookAtType.INpcLookAtEntity => INpcLookAtEntity.Pack(builder, _o.AsINpcLookAtEntity()).Value, 
			TNpcLookAtType.INpcLookAtPlayer => INpcLookAtPlayer.Pack(builder, _o.AsINpcLookAtPlayer()).Value, 
			TNpcLookAtType.INpcLookAtPosition => INpcLookAtPosition.Pack(builder, _o.AsINpcLookAtPosition()).Value, 
			_ => 0, 
		};
	}
}
