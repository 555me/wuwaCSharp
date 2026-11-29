using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RoleTowerChallengeSettleResponse)]
public sealed class RoleTowerChallengeSettleResponse : IMessage<RoleTowerChallengeSettleResponse>, IMessage, IEquatable<RoleTowerChallengeSettleResponse>, IDeepCloneable<RoleTowerChallengeSettleResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 7;

	private ErrorCode errorCode_;

	public const int ChallengeSettleInfoFieldNumber = 11;

	private RoleTowerChallengeSettleInfo challengeSettleInfo_;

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
	public RoleTowerChallengeSettleInfo ChallengeSettleInfo
	{
		get
		{
			return challengeSettleInfo_;
		}
		set
		{
			challengeSettleInfo_ = value;
		}
	}

	public static RoleTowerChallengeSettleResponse Create()
	{
		return new RoleTowerChallengeSettleResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerChallengeSettleResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerChallengeSettleResponse(RoleTowerChallengeSettleResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		challengeSettleInfo_ = ((other.challengeSettleInfo_ != null) ? other.challengeSettleInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerChallengeSettleResponse Clone()
	{
		return new RoleTowerChallengeSettleResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleTowerChallengeSettleResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleTowerChallengeSettleResponse other)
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
		if (!object.Equals(ChallengeSettleInfo, other.ChallengeSettleInfo))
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
		if (challengeSettleInfo_ != null)
		{
			num ^= ChallengeSettleInfo.GetHashCode();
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
			output.WriteRawTag((byte)56);
			output.WriteEnum((int)ErrorCode);
		}
		if (challengeSettleInfo_ != null)
		{
			output.WriteRawTag((byte)90);
			output.WriteMessage((IMessage)(object)ChallengeSettleInfo);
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
		if (challengeSettleInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ChallengeSettleInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleTowerChallengeSettleResponse other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ErrorCode != ErrorCode.Success)
		{
			ErrorCode = other.ErrorCode;
		}
		if (other.challengeSettleInfo_ != null)
		{
			if (challengeSettleInfo_ == null)
			{
				ChallengeSettleInfo = new RoleTowerChallengeSettleInfo();
			}
			ChallengeSettleInfo.MergeFrom(other.ChallengeSettleInfo);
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
			case 56u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 90u:
				if (challengeSettleInfo_ == null)
				{
					ChallengeSettleInfo = new RoleTowerChallengeSettleInfo();
				}
				input.ReadMessage((IMessage)(object)ChallengeSettleInfo);
				break;
			}
		}
	}
}
