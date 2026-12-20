using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhantomBattleDiscardCardResponse)]
public sealed class PhantomBattleDiscardCardResponse : IMessage<PhantomBattleDiscardCardResponse>, IMessage, IEquatable<PhantomBattleDiscardCardResponse>, IDeepCloneable<PhantomBattleDiscardCardResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 10;

	private ErrorCode errorCode_;

	public const int DiscardCardIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_discardCardIds_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> discardCardIds_ = new RepeatedField<int>();

	public const int HandCardNumFieldNumber = 8;

	private int handCardNum_;

	public const int CurCardLibraryNumFieldNumber = 14;

	private int curCardLibraryNum_;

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
	public RepeatedField<int> DiscardCardIds => discardCardIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HandCardNum
	{
		get
		{
			return handCardNum_;
		}
		set
		{
			handCardNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurCardLibraryNum
	{
		get
		{
			return curCardLibraryNum_;
		}
		set
		{
			curCardLibraryNum_ = value;
		}
	}

	public static PhantomBattleDiscardCardResponse Create()
	{
		return new PhantomBattleDiscardCardResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleDiscardCardResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleDiscardCardResponse(PhantomBattleDiscardCardResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		discardCardIds_ = other.discardCardIds_.Clone();
		handCardNum_ = other.handCardNum_;
		curCardLibraryNum_ = other.curCardLibraryNum_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleDiscardCardResponse Clone()
	{
		return new PhantomBattleDiscardCardResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleDiscardCardResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleDiscardCardResponse other)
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
		if (!discardCardIds_.Equals(other.discardCardIds_))
		{
			return false;
		}
		if (HandCardNum != other.HandCardNum)
		{
			return false;
		}
		if (CurCardLibraryNum != other.CurCardLibraryNum)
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
		num ^= ((object)discardCardIds_).GetHashCode();
		if (HandCardNum != 0)
		{
			num ^= HandCardNum.GetHashCode();
		}
		if (CurCardLibraryNum != 0)
		{
			num ^= CurCardLibraryNum.GetHashCode();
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
		discardCardIds_.WriteTo(ref output, _repeated_discardCardIds_codec);
		if (HandCardNum != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(HandCardNum);
		}
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)80);
			output.WriteEnum((int)ErrorCode);
		}
		if (CurCardLibraryNum != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(CurCardLibraryNum);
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
		num += discardCardIds_.CalculateSize(_repeated_discardCardIds_codec);
		if (HandCardNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HandCardNum);
		}
		if (CurCardLibraryNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurCardLibraryNum);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomBattleDiscardCardResponse other)
	{
		if (other != null)
		{
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
			discardCardIds_.Add((IEnumerable<int>)other.discardCardIds_);
			if (other.HandCardNum != 0)
			{
				HandCardNum = other.HandCardNum;
			}
			if (other.CurCardLibraryNum != 0)
			{
				CurCardLibraryNum = other.CurCardLibraryNum;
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
			case 32u:
			case 34u:
				discardCardIds_.AddEntriesFrom(ref input, _repeated_discardCardIds_codec);
				break;
			case 64u:
				HandCardNum = input.ReadInt32();
				break;
			case 80u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 112u:
				CurCardLibraryNum = input.ReadInt32();
				break;
			}
		}
	}
}
