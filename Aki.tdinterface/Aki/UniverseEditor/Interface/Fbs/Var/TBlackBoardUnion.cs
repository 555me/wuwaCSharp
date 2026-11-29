using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class TBlackBoardUnion
{
	public TBlackBoard Type { get; set; }

	public object Value { get; set; }

	public TBlackBoardUnion()
	{
		Type = TBlackBoard.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IBlackBoardBooleanT AsIBlackBoardBoolean()
	{
		return As<IBlackBoardBooleanT>();
	}

	public static TBlackBoardUnion FromIBlackBoardBoolean(IBlackBoardBooleanT _iblackboardboolean)
	{
		return new TBlackBoardUnion
		{
			Type = TBlackBoard.IBlackBoardBoolean,
			Value = _iblackboardboolean
		};
	}

	public IBlackBoardEntityIdT AsIBlackBoardEntityId()
	{
		return As<IBlackBoardEntityIdT>();
	}

	public static TBlackBoardUnion FromIBlackBoardEntityId(IBlackBoardEntityIdT _iblackboardentityid)
	{
		return new TBlackBoardUnion
		{
			Type = TBlackBoard.IBlackBoardEntityId,
			Value = _iblackboardentityid
		};
	}

	public IBlackBoardEntityPosT AsIBlackBoardEntityPos()
	{
		return As<IBlackBoardEntityPosT>();
	}

	public static TBlackBoardUnion FromIBlackBoardEntityPos(IBlackBoardEntityPosT _iblackboardentitypos)
	{
		return new TBlackBoardUnion
		{
			Type = TBlackBoard.IBlackBoardEntityPos,
			Value = _iblackboardentitypos
		};
	}

	public IBlackBoardFloatT AsIBlackBoardFloat()
	{
		return As<IBlackBoardFloatT>();
	}

	public static TBlackBoardUnion FromIBlackBoardFloat(IBlackBoardFloatT _iblackboardfloat)
	{
		return new TBlackBoardUnion
		{
			Type = TBlackBoard.IBlackBoardFloat,
			Value = _iblackboardfloat
		};
	}

	public IBlackBoardIntT AsIBlackBoardInt()
	{
		return As<IBlackBoardIntT>();
	}

	public static TBlackBoardUnion FromIBlackBoardInt(IBlackBoardIntT _iblackboardint)
	{
		return new TBlackBoardUnion
		{
			Type = TBlackBoard.IBlackBoardInt,
			Value = _iblackboardint
		};
	}

	public IBlackBoardStringT AsIBlackBoardString()
	{
		return As<IBlackBoardStringT>();
	}

	public static TBlackBoardUnion FromIBlackBoardString(IBlackBoardStringT _iblackboardstring)
	{
		return new TBlackBoardUnion
		{
			Type = TBlackBoard.IBlackBoardString,
			Value = _iblackboardstring
		};
	}

	public IBlackBoardVectorT AsIBlackBoardVector()
	{
		return As<IBlackBoardVectorT>();
	}

	public static TBlackBoardUnion FromIBlackBoardVector(IBlackBoardVectorT _iblackboardvector)
	{
		return new TBlackBoardUnion
		{
			Type = TBlackBoard.IBlackBoardVector,
			Value = _iblackboardvector
		};
	}

	public static int Pack(FlatBufferBuilder builder, TBlackBoardUnion _o)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TBlackBoard.IBlackBoardBoolean => IBlackBoardBoolean.Pack(builder, _o.AsIBlackBoardBoolean()).Value, 
			TBlackBoard.IBlackBoardEntityId => IBlackBoardEntityId.Pack(builder, _o.AsIBlackBoardEntityId()).Value, 
			TBlackBoard.IBlackBoardEntityPos => IBlackBoardEntityPos.Pack(builder, _o.AsIBlackBoardEntityPos()).Value, 
			TBlackBoard.IBlackBoardFloat => IBlackBoardFloat.Pack(builder, _o.AsIBlackBoardFloat()).Value, 
			TBlackBoard.IBlackBoardInt => IBlackBoardInt.Pack(builder, _o.AsIBlackBoardInt()).Value, 
			TBlackBoard.IBlackBoardString => IBlackBoardString.Pack(builder, _o.AsIBlackBoardString()).Value, 
			TBlackBoard.IBlackBoardVector => IBlackBoardVector.Pack(builder, _o.AsIBlackBoardVector()).Value, 
			_ => 0, 
		};
	}
}
