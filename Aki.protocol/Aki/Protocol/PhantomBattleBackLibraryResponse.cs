using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhantomBattleBackLibraryResponse)]
public sealed class PhantomBattleBackLibraryResponse : IMessage<PhantomBattleBackLibraryResponse>, IMessage, IEquatable<PhantomBattleBackLibraryResponse>, IDeepCloneable<PhantomBattleBackLibraryResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 12;

	private ErrorCode errorCode_;

	public const int CardUidFieldNumber = 14;

	private int cardUid_;

	public const int CurCardLibraryNumFieldNumber = 15;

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
	public int CardUid
	{
		get
		{
			return cardUid_;
		}
		set
		{
			cardUid_ = value;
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

	public static PhantomBattleBackLibraryResponse Create()
	{
		return new PhantomBattleBackLibraryResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleBackLibraryResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleBackLibraryResponse(PhantomBattleBackLibraryResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		cardUid_ = other.cardUid_;
		curCardLibraryNum_ = other.curCardLibraryNum_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleBackLibraryResponse Clone()
	{
		return new PhantomBattleBackLibraryResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleBackLibraryResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleBackLibraryResponse other)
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
		if (CardUid != other.CardUid)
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
		if (CardUid != 0)
		{
			num ^= CardUid.GetHashCode();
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
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)96);
			output.WriteEnum((int)ErrorCode);
		}
		if (CardUid != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(CardUid);
		}
		if (CurCardLibraryNum != 0)
		{
			output.WriteRawTag((byte)120);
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
		if (CardUid != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardUid);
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
	public void MergeFrom(PhantomBattleBackLibraryResponse other)
	{
		if (other != null)
		{
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
			if (other.CardUid != 0)
			{
				CardUid = other.CardUid;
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
			case 96u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 112u:
				CardUid = input.ReadInt32();
				break;
			case 120u:
				CurCardLibraryNum = input.ReadInt32();
				break;
			}
		}
	}
}
