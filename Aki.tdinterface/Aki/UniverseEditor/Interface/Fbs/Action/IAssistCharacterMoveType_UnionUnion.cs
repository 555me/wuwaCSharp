using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IAssistCharacterMoveType_UnionUnion
{
	public IAssistCharacterMoveType_Union Type { get; set; }

	public object Value { get; set; }

	public IAssistCharacterMoveType_UnionUnion()
	{
		Type = IAssistCharacterMoveType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IAssistCharacterMoveTypeT AsIAssistCharacterMoveType()
	{
		return As<IAssistCharacterMoveTypeT>();
	}

	public static IAssistCharacterMoveType_UnionUnion FromIAssistCharacterMoveType(IAssistCharacterMoveTypeT _iassistcharactermovetype)
	{
		return new IAssistCharacterMoveType_UnionUnion
		{
			Type = IAssistCharacterMoveType_Union.IAssistCharacterMoveType,
			Value = _iassistcharactermovetype
		};
	}

	public IAssistCharacterNavigationMoveT AsIAssistCharacterNavigationMove()
	{
		return As<IAssistCharacterNavigationMoveT>();
	}

	public static IAssistCharacterMoveType_UnionUnion FromIAssistCharacterNavigationMove(IAssistCharacterNavigationMoveT _iassistcharacternavigationmove)
	{
		return new IAssistCharacterMoveType_UnionUnion
		{
			Type = IAssistCharacterMoveType_Union.IAssistCharacterNavigationMove,
			Value = _iassistcharacternavigationmove
		};
	}

	public IAssistCharacterSplineMoveT AsIAssistCharacterSplineMove()
	{
		return As<IAssistCharacterSplineMoveT>();
	}

	public static IAssistCharacterMoveType_UnionUnion FromIAssistCharacterSplineMove(IAssistCharacterSplineMoveT _iassistcharactersplinemove)
	{
		return new IAssistCharacterMoveType_UnionUnion
		{
			Type = IAssistCharacterMoveType_Union.IAssistCharacterSplineMove,
			Value = _iassistcharactersplinemove
		};
	}

	public static int Pack(FlatBufferBuilder builder, IAssistCharacterMoveType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IAssistCharacterMoveType_Union.IAssistCharacterMoveType => IAssistCharacterMoveType.Pack(builder, _o.AsIAssistCharacterMoveType()).Value, 
			IAssistCharacterMoveType_Union.IAssistCharacterNavigationMove => IAssistCharacterNavigationMove.Pack(builder, _o.AsIAssistCharacterNavigationMove()).Value, 
			IAssistCharacterMoveType_Union.IAssistCharacterSplineMove => IAssistCharacterSplineMove.Pack(builder, _o.AsIAssistCharacterSplineMove()).Value, 
			_ => 0, 
		};
	}
}
