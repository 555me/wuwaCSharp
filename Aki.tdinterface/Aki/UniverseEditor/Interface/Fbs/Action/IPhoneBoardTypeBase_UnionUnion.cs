using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPhoneBoardTypeBase_UnionUnion
{
	public IPhoneBoardTypeBase_Union Type { get; set; }

	public object Value { get; set; }

	public IPhoneBoardTypeBase_UnionUnion()
	{
		Type = IPhoneBoardTypeBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPhoneBoardTypeBaseT AsIPhoneBoardTypeBase()
	{
		return As<IPhoneBoardTypeBaseT>();
	}

	public static IPhoneBoardTypeBase_UnionUnion FromIPhoneBoardTypeBase(IPhoneBoardTypeBaseT _iphoneboardtypebase)
	{
		return new IPhoneBoardTypeBase_UnionUnion
		{
			Type = IPhoneBoardTypeBase_Union.IPhoneBoardTypeBase,
			Value = _iphoneboardtypebase
		};
	}

	public IMessageBoardT AsIMessageBoard()
	{
		return As<IMessageBoardT>();
	}

	public static IPhoneBoardTypeBase_UnionUnion FromIMessageBoard(IMessageBoardT _imessageboard)
	{
		return new IPhoneBoardTypeBase_UnionUnion
		{
			Type = IPhoneBoardTypeBase_Union.IMessageBoard,
			Value = _imessageboard
		};
	}

	public static int Pack(FlatBufferBuilder builder, IPhoneBoardTypeBase_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IPhoneBoardTypeBase_Union.IPhoneBoardTypeBase => IPhoneBoardTypeBase.Pack(builder, _o.AsIPhoneBoardTypeBase()).Value, 
			IPhoneBoardTypeBase_Union.IMessageBoard => IMessageBoard.Pack(builder, _o.AsIMessageBoard()).Value, 
			_ => 0, 
		};
	}
}
