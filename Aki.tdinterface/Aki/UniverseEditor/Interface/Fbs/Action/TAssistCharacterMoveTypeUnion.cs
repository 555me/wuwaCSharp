using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TAssistCharacterMoveTypeUnion
{
	public TAssistCharacterMoveType Type { get; set; }

	public object Value { get; set; }

	public TAssistCharacterMoveTypeUnion()
	{
		Type = TAssistCharacterMoveType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IAssistCharacterNavigationMoveT AsIAssistCharacterNavigationMove()
	{
		return As<IAssistCharacterNavigationMoveT>();
	}

	public static TAssistCharacterMoveTypeUnion FromIAssistCharacterNavigationMove(IAssistCharacterNavigationMoveT _iassistcharacternavigationmove)
	{
		return new TAssistCharacterMoveTypeUnion
		{
			Type = TAssistCharacterMoveType.IAssistCharacterNavigationMove,
			Value = _iassistcharacternavigationmove
		};
	}

	public IAssistCharacterSplineMoveT AsIAssistCharacterSplineMove()
	{
		return As<IAssistCharacterSplineMoveT>();
	}

	public static TAssistCharacterMoveTypeUnion FromIAssistCharacterSplineMove(IAssistCharacterSplineMoveT _iassistcharactersplinemove)
	{
		return new TAssistCharacterMoveTypeUnion
		{
			Type = TAssistCharacterMoveType.IAssistCharacterSplineMove,
			Value = _iassistcharactersplinemove
		};
	}

	public static int Pack(FlatBufferBuilder builder, TAssistCharacterMoveTypeUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TAssistCharacterMoveType.IAssistCharacterNavigationMove => IAssistCharacterNavigationMove.Pack(builder, _o.AsIAssistCharacterNavigationMove()).Value, 
			TAssistCharacterMoveType.IAssistCharacterSplineMove => IAssistCharacterSplineMove.Pack(builder, _o.AsIAssistCharacterSplineMove()).Value, 
			_ => 0, 
		};
	}
}
