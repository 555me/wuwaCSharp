using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PinballInGameStateChangeNotify)]
public sealed class PinballInGameStateChangeNotify : IMessage<PinballInGameStateChangeNotify>, IMessage, IEquatable<PinballInGameStateChangeNotify>, IDeepCloneable<PinballInGameStateChangeNotify>, IBufferMessage
{
	public enum StateInfoPbOneofCase
	{
		None = 0,
		InProgressPb = 5,
		SettlePreSubmitPb = 6
	}

	private UnknownFieldSet _unknownFields;

	public const int InGameStateFieldNumber = 10;

	private PinballInGameStatePb inGameState_;

	public const int ChangeReasonFieldNumber = 15;

	private PinballStateChangeReasonPb changeReason_;

	public const int InProgressPbFieldNumber = 5;

	public const int SettlePreSubmitPbFieldNumber = 6;

	private object stateInfoPb_;

	private StateInfoPbOneofCase stateInfoPbCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballInGameStatePb InGameState
	{
		get
		{
			return inGameState_;
		}
		set
		{
			inGameState_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballStateChangeReasonPb ChangeReason
	{
		get
		{
			return changeReason_;
		}
		set
		{
			changeReason_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballInProgressPb InProgressPb
	{
		get
		{
			if (stateInfoPbCase_ != StateInfoPbOneofCase.InProgressPb)
			{
				return null;
			}
			return (PinballInProgressPb)stateInfoPb_;
		}
		set
		{
			stateInfoPb_ = value;
			stateInfoPbCase_ = ((value != null) ? StateInfoPbOneofCase.InProgressPb : StateInfoPbOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballSettlePreSubmitPb SettlePreSubmitPb
	{
		get
		{
			if (stateInfoPbCase_ != StateInfoPbOneofCase.SettlePreSubmitPb)
			{
				return null;
			}
			return (PinballSettlePreSubmitPb)stateInfoPb_;
		}
		set
		{
			stateInfoPb_ = value;
			stateInfoPbCase_ = ((value != null) ? StateInfoPbOneofCase.SettlePreSubmitPb : StateInfoPbOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public StateInfoPbOneofCase StateInfoPbCase => stateInfoPbCase_;

	public static PinballInGameStateChangeNotify Create()
	{
		return new PinballInGameStateChangeNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballInGameStateChangeNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballInGameStateChangeNotify(PinballInGameStateChangeNotify other)
		: this()
	{
		inGameState_ = other.inGameState_;
		changeReason_ = other.changeReason_;
		switch (other.StateInfoPbCase)
		{
		case StateInfoPbOneofCase.InProgressPb:
			InProgressPb = other.InProgressPb.Clone();
			break;
		case StateInfoPbOneofCase.SettlePreSubmitPb:
			SettlePreSubmitPb = other.SettlePreSubmitPb.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PinballInGameStateChangeNotify Clone()
	{
		return new PinballInGameStateChangeNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearStateInfoPb()
	{
		stateInfoPbCase_ = StateInfoPbOneofCase.None;
		stateInfoPb_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PinballInGameStateChangeNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PinballInGameStateChangeNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (InGameState != other.InGameState)
		{
			return false;
		}
		if (ChangeReason != other.ChangeReason)
		{
			return false;
		}
		if (!object.Equals(InProgressPb, other.InProgressPb))
		{
			return false;
		}
		if (!object.Equals(SettlePreSubmitPb, other.SettlePreSubmitPb))
		{
			return false;
		}
		if (StateInfoPbCase != other.StateInfoPbCase)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (InGameState != PinballInGameStatePb.NotInitiated)
		{
			num ^= InGameState.GetHashCode();
		}
		if (ChangeReason != PinballStateChangeReasonPb.SettlePreSubmitAllTeamDeadNoRevive)
		{
			num ^= ChangeReason.GetHashCode();
		}
		if (stateInfoPbCase_ == StateInfoPbOneofCase.InProgressPb)
		{
			num ^= InProgressPb.GetHashCode();
		}
		if (stateInfoPbCase_ == StateInfoPbOneofCase.SettlePreSubmitPb)
		{
			num ^= SettlePreSubmitPb.GetHashCode();
		}
		num ^= (int)stateInfoPbCase_;
		if (_unknownFields != null)
		{
			num ^= ((object)_unknownFields).GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return GetType().Name;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream output)
	{
		output.WriteRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
		if (stateInfoPbCase_ == StateInfoPbOneofCase.InProgressPb)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)InProgressPb);
		}
		if (stateInfoPbCase_ == StateInfoPbOneofCase.SettlePreSubmitPb)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)SettlePreSubmitPb);
		}
		if (InGameState != PinballInGameStatePb.NotInitiated)
		{
			output.WriteRawTag((byte)80);
			output.WriteEnum((int)InGameState);
		}
		if (ChangeReason != PinballStateChangeReasonPb.SettlePreSubmitAllTeamDeadNoRevive)
		{
			output.WriteRawTag((byte)120);
			output.WriteEnum((int)ChangeReason);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(ref output);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (InGameState != PinballInGameStatePb.NotInitiated)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)InGameState);
		}
		if (ChangeReason != PinballStateChangeReasonPb.SettlePreSubmitAllTeamDeadNoRevive)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ChangeReason);
		}
		if (stateInfoPbCase_ == StateInfoPbOneofCase.InProgressPb)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)InProgressPb);
		}
		if (stateInfoPbCase_ == StateInfoPbOneofCase.SettlePreSubmitPb)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SettlePreSubmitPb);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PinballInGameStateChangeNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.InGameState != PinballInGameStatePb.NotInitiated)
		{
			InGameState = other.InGameState;
		}
		if (other.ChangeReason != PinballStateChangeReasonPb.SettlePreSubmitAllTeamDeadNoRevive)
		{
			ChangeReason = other.ChangeReason;
		}
		switch (other.StateInfoPbCase)
		{
		case StateInfoPbOneofCase.InProgressPb:
			if (InProgressPb == null)
			{
				InProgressPb = new PinballInProgressPb();
			}
			InProgressPb.MergeFrom(other.InProgressPb);
			break;
		case StateInfoPbOneofCase.SettlePreSubmitPb:
			if (SettlePreSubmitPb == null)
			{
				SettlePreSubmitPb = new PinballSettlePreSubmitPb();
			}
			SettlePreSubmitPb.MergeFrom(other.SettlePreSubmitPb);
			break;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream input)
	{
		input.ReadRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0 && (num & 7) != 4)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 42u:
			{
				PinballInProgressPb pinballInProgressPb = new PinballInProgressPb();
				if (stateInfoPbCase_ == StateInfoPbOneofCase.InProgressPb)
				{
					pinballInProgressPb.MergeFrom(InProgressPb);
				}
				input.ReadMessage((IMessage)(object)pinballInProgressPb);
				InProgressPb = pinballInProgressPb;
				break;
			}
			case 50u:
			{
				PinballSettlePreSubmitPb pinballSettlePreSubmitPb = new PinballSettlePreSubmitPb();
				if (stateInfoPbCase_ == StateInfoPbOneofCase.SettlePreSubmitPb)
				{
					pinballSettlePreSubmitPb.MergeFrom(SettlePreSubmitPb);
				}
				input.ReadMessage((IMessage)(object)pinballSettlePreSubmitPb);
				SettlePreSubmitPb = pinballSettlePreSubmitPb;
				break;
			}
			case 80u:
				InGameState = (PinballInGameStatePb)input.ReadEnum();
				break;
			case 120u:
				ChangeReason = (PinballStateChangeReasonPb)input.ReadEnum();
				break;
			}
		}
	}
}
