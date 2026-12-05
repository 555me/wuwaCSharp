using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPhoneSystemInteractBase_UnionUnion
{
	public IPhoneSystemInteractBase_Union Type { get; set; }

	public object Value { get; set; }

	public IPhoneSystemInteractBase_UnionUnion()
	{
		Type = IPhoneSystemInteractBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPhoneSystemInteractBaseT AsIPhoneSystemInteractBase()
	{
		return As<IPhoneSystemInteractBaseT>();
	}

	public static IPhoneSystemInteractBase_UnionUnion FromIPhoneSystemInteractBase(IPhoneSystemInteractBaseT _iphonesysteminteractbase)
	{
		return new IPhoneSystemInteractBase_UnionUnion
		{
			Type = IPhoneSystemInteractBase_Union.IPhoneSystemInteractBase,
			Value = _iphonesysteminteractbase
		};
	}

	public ISendPhoneMessageT AsISendPhoneMessage()
	{
		return As<ISendPhoneMessageT>();
	}

	public static IPhoneSystemInteractBase_UnionUnion FromISendPhoneMessage(ISendPhoneMessageT _isendphonemessage)
	{
		return new IPhoneSystemInteractBase_UnionUnion
		{
			Type = IPhoneSystemInteractBase_Union.ISendPhoneMessage,
			Value = _isendphonemessage
		};
	}

	public IDeletePhoneMessageT AsIDeletePhoneMessage()
	{
		return As<IDeletePhoneMessageT>();
	}

	public static IPhoneSystemInteractBase_UnionUnion FromIDeletePhoneMessage(IDeletePhoneMessageT _ideletephonemessage)
	{
		return new IPhoneSystemInteractBase_UnionUnion
		{
			Type = IPhoneSystemInteractBase_Union.IDeletePhoneMessage,
			Value = _ideletephonemessage
		};
	}

	public IOpenPhoneMessageBoardT AsIOpenPhoneMessageBoard()
	{
		return As<IOpenPhoneMessageBoardT>();
	}

	public static IPhoneSystemInteractBase_UnionUnion FromIOpenPhoneMessageBoard(IOpenPhoneMessageBoardT _iopenphonemessageboard)
	{
		return new IPhoneSystemInteractBase_UnionUnion
		{
			Type = IPhoneSystemInteractBase_Union.IOpenPhoneMessageBoard,
			Value = _iopenphonemessageboard
		};
	}

	public IFlowOpenPhoneMessageT AsIFlowOpenPhoneMessage()
	{
		return As<IFlowOpenPhoneMessageT>();
	}

	public static IPhoneSystemInteractBase_UnionUnion FromIFlowOpenPhoneMessage(IFlowOpenPhoneMessageT _iflowopenphonemessage)
	{
		return new IPhoneSystemInteractBase_UnionUnion
		{
			Type = IPhoneSystemInteractBase_Union.IFlowOpenPhoneMessage,
			Value = _iflowopenphonemessage
		};
	}

	public static int Pack(FlatBufferBuilder builder, IPhoneSystemInteractBase_UnionUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IPhoneSystemInteractBase_Union.IPhoneSystemInteractBase => IPhoneSystemInteractBase.Pack(builder, _o.AsIPhoneSystemInteractBase()).Value, 
			IPhoneSystemInteractBase_Union.ISendPhoneMessage => ISendPhoneMessage.Pack(builder, _o.AsISendPhoneMessage()).Value, 
			IPhoneSystemInteractBase_Union.IDeletePhoneMessage => IDeletePhoneMessage.Pack(builder, _o.AsIDeletePhoneMessage()).Value, 
			IPhoneSystemInteractBase_Union.IOpenPhoneMessageBoard => IOpenPhoneMessageBoard.Pack(builder, _o.AsIOpenPhoneMessageBoard()).Value, 
			IPhoneSystemInteractBase_Union.IFlowOpenPhoneMessage => IFlowOpenPhoneMessage.Pack(builder, _o.AsIFlowOpenPhoneMessage()).Value, 
			_ => 0, 
		};
	}
}
