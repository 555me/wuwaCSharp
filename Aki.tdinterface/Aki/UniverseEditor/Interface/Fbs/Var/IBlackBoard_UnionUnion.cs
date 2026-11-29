using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IBlackBoard_UnionUnion
{
	public IBlackBoard_Union Type { get; set; }

	public object Value { get; set; }

	public IBlackBoard_UnionUnion()
	{
		Type = IBlackBoard_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IBlackBoardT AsIBlackBoard()
	{
		return As<IBlackBoardT>();
	}

	public static IBlackBoard_UnionUnion FromIBlackBoard(IBlackBoardT _iblackboard)
	{
		return new IBlackBoard_UnionUnion
		{
			Type = IBlackBoard_Union.IBlackBoard,
			Value = _iblackboard
		};
	}

	public IBlackBoardBooleanT AsIBlackBoardBoolean()
	{
		return As<IBlackBoardBooleanT>();
	}

	public static IBlackBoard_UnionUnion FromIBlackBoardBoolean(IBlackBoardBooleanT _iblackboardboolean)
	{
		return new IBlackBoard_UnionUnion
		{
			Type = IBlackBoard_Union.IBlackBoardBoolean,
			Value = _iblackboardboolean
		};
	}

	public IBlackBoardIntT AsIBlackBoardInt()
	{
		return As<IBlackBoardIntT>();
	}

	public static IBlackBoard_UnionUnion FromIBlackBoardInt(IBlackBoardIntT _iblackboardint)
	{
		return new IBlackBoard_UnionUnion
		{
			Type = IBlackBoard_Union.IBlackBoardInt,
			Value = _iblackboardint
		};
	}

	public IBlackBoardEntityIdT AsIBlackBoardEntityId()
	{
		return As<IBlackBoardEntityIdT>();
	}

	public static IBlackBoard_UnionUnion FromIBlackBoardEntityId(IBlackBoardEntityIdT _iblackboardentityid)
	{
		return new IBlackBoard_UnionUnion
		{
			Type = IBlackBoard_Union.IBlackBoardEntityId,
			Value = _iblackboardentityid
		};
	}

	public IBlackBoardFloatT AsIBlackBoardFloat()
	{
		return As<IBlackBoardFloatT>();
	}

	public static IBlackBoard_UnionUnion FromIBlackBoardFloat(IBlackBoardFloatT _iblackboardfloat)
	{
		return new IBlackBoard_UnionUnion
		{
			Type = IBlackBoard_Union.IBlackBoardFloat,
			Value = _iblackboardfloat
		};
	}

	public IBlackBoardStringT AsIBlackBoardString()
	{
		return As<IBlackBoardStringT>();
	}

	public static IBlackBoard_UnionUnion FromIBlackBoardString(IBlackBoardStringT _iblackboardstring)
	{
		return new IBlackBoard_UnionUnion
		{
			Type = IBlackBoard_Union.IBlackBoardString,
			Value = _iblackboardstring
		};
	}

	public IBlackBoardVectorT AsIBlackBoardVector()
	{
		return As<IBlackBoardVectorT>();
	}

	public static IBlackBoard_UnionUnion FromIBlackBoardVector(IBlackBoardVectorT _iblackboardvector)
	{
		return new IBlackBoard_UnionUnion
		{
			Type = IBlackBoard_Union.IBlackBoardVector,
			Value = _iblackboardvector
		};
	}

	public IBlackBoardEntityPosT AsIBlackBoardEntityPos()
	{
		return As<IBlackBoardEntityPosT>();
	}

	public static IBlackBoard_UnionUnion FromIBlackBoardEntityPos(IBlackBoardEntityPosT _iblackboardentitypos)
	{
		return new IBlackBoard_UnionUnion
		{
			Type = IBlackBoard_Union.IBlackBoardEntityPos,
			Value = _iblackboardentitypos
		};
	}

	public static int Pack(FlatBufferBuilder builder, IBlackBoard_UnionUnion _o)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IBlackBoard_Union.IBlackBoard => IBlackBoard.Pack(builder, _o.AsIBlackBoard()).Value, 
			IBlackBoard_Union.IBlackBoardBoolean => IBlackBoardBoolean.Pack(builder, _o.AsIBlackBoardBoolean()).Value, 
			IBlackBoard_Union.IBlackBoardInt => IBlackBoardInt.Pack(builder, _o.AsIBlackBoardInt()).Value, 
			IBlackBoard_Union.IBlackBoardEntityId => IBlackBoardEntityId.Pack(builder, _o.AsIBlackBoardEntityId()).Value, 
			IBlackBoard_Union.IBlackBoardFloat => IBlackBoardFloat.Pack(builder, _o.AsIBlackBoardFloat()).Value, 
			IBlackBoard_Union.IBlackBoardString => IBlackBoardString.Pack(builder, _o.AsIBlackBoardString()).Value, 
			IBlackBoard_Union.IBlackBoardVector => IBlackBoardVector.Pack(builder, _o.AsIBlackBoardVector()).Value, 
			IBlackBoard_Union.IBlackBoardEntityPos => IBlackBoardEntityPos.Pack(builder, _o.AsIBlackBoardEntityPos()).Value, 
			_ => 0, 
		};
	}
}
