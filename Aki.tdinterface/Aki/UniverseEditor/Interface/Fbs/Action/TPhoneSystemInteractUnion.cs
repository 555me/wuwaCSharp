using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TPhoneSystemInteractUnion
{
	public TPhoneSystemInteract Type { get; set; }

	public object Value { get; set; }

	public TPhoneSystemInteractUnion()
	{
		Type = TPhoneSystemInteract.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IDeletePhoneMessageT AsIDeletePhoneMessage()
	{
		return As<IDeletePhoneMessageT>();
	}

	public static TPhoneSystemInteractUnion FromIDeletePhoneMessage(IDeletePhoneMessageT _ideletephonemessage)
	{
		return new TPhoneSystemInteractUnion
		{
			Type = TPhoneSystemInteract.IDeletePhoneMessage,
			Value = _ideletephonemessage
		};
	}

	public IFlowOpenPhoneMessageT AsIFlowOpenPhoneMessage()
	{
		return As<IFlowOpenPhoneMessageT>();
	}

	public static TPhoneSystemInteractUnion FromIFlowOpenPhoneMessage(IFlowOpenPhoneMessageT _iflowopenphonemessage)
	{
		return new TPhoneSystemInteractUnion
		{
			Type = TPhoneSystemInteract.IFlowOpenPhoneMessage,
			Value = _iflowopenphonemessage
		};
	}

	public IOpenPhoneMessageBoardT AsIOpenPhoneMessageBoard()
	{
		return As<IOpenPhoneMessageBoardT>();
	}

	public static TPhoneSystemInteractUnion FromIOpenPhoneMessageBoard(IOpenPhoneMessageBoardT _iopenphonemessageboard)
	{
		return new TPhoneSystemInteractUnion
		{
			Type = TPhoneSystemInteract.IOpenPhoneMessageBoard,
			Value = _iopenphonemessageboard
		};
	}

	public ISendPhoneMessageT AsISendPhoneMessage()
	{
		return As<ISendPhoneMessageT>();
	}

	public static TPhoneSystemInteractUnion FromISendPhoneMessage(ISendPhoneMessageT _isendphonemessage)
	{
		return new TPhoneSystemInteractUnion
		{
			Type = TPhoneSystemInteract.ISendPhoneMessage,
			Value = _isendphonemessage
		};
	}

	public static int Pack(FlatBufferBuilder builder, TPhoneSystemInteractUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TPhoneSystemInteract.IDeletePhoneMessage => IDeletePhoneMessage.Pack(builder, _o.AsIDeletePhoneMessage()).Value, 
			TPhoneSystemInteract.IFlowOpenPhoneMessage => IFlowOpenPhoneMessage.Pack(builder, _o.AsIFlowOpenPhoneMessage()).Value, 
			TPhoneSystemInteract.IOpenPhoneMessageBoard => IOpenPhoneMessageBoard.Pack(builder, _o.AsIOpenPhoneMessageBoard()).Value, 
			TPhoneSystemInteract.ISendPhoneMessage => ISendPhoneMessage.Pack(builder, _o.AsISendPhoneMessage()).Value, 
			_ => 0, 
		};
	}
}
