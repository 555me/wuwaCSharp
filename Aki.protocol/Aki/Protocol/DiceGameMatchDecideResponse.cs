using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.DiceGameMatchDecideResponse)]
public sealed class DiceGameMatchDecideResponse : IMessage<DiceGameMatchDecideResponse>, IMessage, IEquatable<DiceGameMatchDecideResponse>, IDeepCloneable<DiceGameMatchDecideResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 13;

	private ErrorCode errorCode_;

	public const int ActionsFieldNumber = 9;

	private static readonly FieldCodec<DiceGameMatchActionMsg> _repeated_actions_codec = FieldCodec.ForMessage<DiceGameMatchActionMsg>(74u, DiceGameMatchActionMsg.Parser);

	private readonly RepeatedField<DiceGameMatchActionMsg> actions_ = new RepeatedField<DiceGameMatchActionMsg>();

	public const int RoundBankFieldNumber = 10;

	private int roundBank_;

	public const int TurnEndedFieldNumber = 3;

	private bool turnEnded_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode ErrorCode
	{
		get
		{
			return errorCode_;
		}
		set
		{
			errorCode_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DiceGameMatchActionMsg> Actions => actions_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoundBank
	{
		get
		{
			return roundBank_;
		}
		set
		{
			roundBank_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool TurnEnded
	{
		get
		{
			return turnEnded_;
		}
		set
		{
			turnEnded_ = value;
		}
	}

	public static DiceGameMatchDecideResponse Create()
	{
		return new DiceGameMatchDecideResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchDecideResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchDecideResponse(DiceGameMatchDecideResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		actions_ = other.actions_.Clone();
		roundBank_ = other.roundBank_;
		turnEnded_ = other.turnEnded_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchDecideResponse Clone()
	{
		return new DiceGameMatchDecideResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DiceGameMatchDecideResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DiceGameMatchDecideResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ErrorCode != other.ErrorCode)
		{
			return false;
		}
		if (!actions_.Equals(other.actions_))
		{
			return false;
		}
		if (RoundBank != other.RoundBank)
		{
			return false;
		}
		if (TurnEnded != other.TurnEnded)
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
		if (ErrorCode != ErrorCode.Success)
		{
			num ^= ErrorCode.GetHashCode();
		}
		num ^= ((object)actions_).GetHashCode();
		if (RoundBank != 0)
		{
			num ^= RoundBank.GetHashCode();
		}
		if (TurnEnded)
		{
			num ^= TurnEnded.GetHashCode();
		}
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
		if (TurnEnded)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(TurnEnded);
		}
		actions_.WriteTo(ref output, _repeated_actions_codec);
		if (RoundBank != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(RoundBank);
		}
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)104);
			output.WriteEnum((int)ErrorCode);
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
		if (ErrorCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ErrorCode);
		}
		num += actions_.CalculateSize(_repeated_actions_codec);
		if (RoundBank != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoundBank);
		}
		if (TurnEnded)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DiceGameMatchDecideResponse other)
	{
		if (other != null)
		{
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
			actions_.Add((IEnumerable<DiceGameMatchActionMsg>)other.actions_);
			if (other.RoundBank != 0)
			{
				RoundBank = other.RoundBank;
			}
			if (other.TurnEnded)
			{
				TurnEnded = other.TurnEnded;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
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
			case 24u:
				TurnEnded = input.ReadBool();
				break;
			case 74u:
				actions_.AddEntriesFrom(ref input, _repeated_actions_codec);
				break;
			case 80u:
				RoundBank = input.ReadInt32();
				break;
			case 104u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			}
		}
	}
}
