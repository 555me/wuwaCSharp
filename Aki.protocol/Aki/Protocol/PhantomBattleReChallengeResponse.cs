using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhantomBattleReChallengeResponse)]
public sealed class PhantomBattleReChallengeResponse : IMessage<PhantomBattleReChallengeResponse>, IMessage, IEquatable<PhantomBattleReChallengeResponse>, IDeepCloneable<PhantomBattleReChallengeResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 13;

	private ErrorCode errorCode_;

	public const int ChallengeIdFieldNumber = 8;

	private int challengeId_;

	public const int PhantomBattleNPCIdFieldNumber = 2;

	private int phantomBattleNPCId_;

	public const int CardGroupIdFieldNumber = 11;

	private int cardGroupId_;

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
	public int ChallengeId
	{
		get
		{
			return challengeId_;
		}
		set
		{
			challengeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PhantomBattleNPCId
	{
		get
		{
			return phantomBattleNPCId_;
		}
		set
		{
			phantomBattleNPCId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CardGroupId
	{
		get
		{
			return cardGroupId_;
		}
		set
		{
			cardGroupId_ = value;
		}
	}

	public static PhantomBattleReChallengeResponse Create()
	{
		return new PhantomBattleReChallengeResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleReChallengeResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleReChallengeResponse(PhantomBattleReChallengeResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		challengeId_ = other.challengeId_;
		phantomBattleNPCId_ = other.phantomBattleNPCId_;
		cardGroupId_ = other.cardGroupId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleReChallengeResponse Clone()
	{
		return new PhantomBattleReChallengeResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleReChallengeResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleReChallengeResponse other)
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
		if (ChallengeId != other.ChallengeId)
		{
			return false;
		}
		if (PhantomBattleNPCId != other.PhantomBattleNPCId)
		{
			return false;
		}
		if (CardGroupId != other.CardGroupId)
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
		if (ChallengeId != 0)
		{
			num ^= ChallengeId.GetHashCode();
		}
		if (PhantomBattleNPCId != 0)
		{
			num ^= PhantomBattleNPCId.GetHashCode();
		}
		if (CardGroupId != 0)
		{
			num ^= CardGroupId.GetHashCode();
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
		if (PhantomBattleNPCId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(PhantomBattleNPCId);
		}
		if (ChallengeId != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(ChallengeId);
		}
		if (CardGroupId != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(CardGroupId);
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
		if (ChallengeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChallengeId);
		}
		if (PhantomBattleNPCId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PhantomBattleNPCId);
		}
		if (CardGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardGroupId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomBattleReChallengeResponse other)
	{
		if (other != null)
		{
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
			if (other.ChallengeId != 0)
			{
				ChallengeId = other.ChallengeId;
			}
			if (other.PhantomBattleNPCId != 0)
			{
				PhantomBattleNPCId = other.PhantomBattleNPCId;
			}
			if (other.CardGroupId != 0)
			{
				CardGroupId = other.CardGroupId;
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
			case 16u:
				PhantomBattleNPCId = input.ReadInt32();
				break;
			case 64u:
				ChallengeId = input.ReadInt32();
				break;
			case 88u:
				CardGroupId = input.ReadInt32();
				break;
			case 104u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			}
		}
	}
}
