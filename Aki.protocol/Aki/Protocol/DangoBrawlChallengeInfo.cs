using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DangoBrawlChallengeInfo : IMessage<DangoBrawlChallengeInfo>, IMessage, IEquatable<DangoBrawlChallengeInfo>, IDeepCloneable<DangoBrawlChallengeInfo>, IBufferMessage
{
	private static readonly MessageParser<DangoBrawlChallengeInfo> _parser = new MessageParser<DangoBrawlChallengeInfo>((Func<DangoBrawlChallengeInfo>)(() => new DangoBrawlChallengeInfo()));

	private UnknownFieldSet _unknownFields;

	public const int ChallengeIdFieldNumber = 1;

	private int challengeId_;

	public const int StateFieldNumber = 2;

	private DangoBrawlChallengeState state_;

	public const int RetryCountFieldNumber = 3;

	private int retryCount_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DangoBrawlChallengeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public DangoBrawlChallengeState State
	{
		get
		{
			return state_;
		}
		set
		{
			state_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RetryCount
	{
		get
		{
			return retryCount_;
		}
		set
		{
			retryCount_ = value;
		}
	}

	public static DangoBrawlChallengeInfo Create()
	{
		return new DangoBrawlChallengeInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlChallengeInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlChallengeInfo(DangoBrawlChallengeInfo other)
		: this()
	{
		challengeId_ = other.challengeId_;
		state_ = other.state_;
		retryCount_ = other.retryCount_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlChallengeInfo Clone()
	{
		return new DangoBrawlChallengeInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DangoBrawlChallengeInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DangoBrawlChallengeInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ChallengeId != other.ChallengeId)
		{
			return false;
		}
		if (State != other.State)
		{
			return false;
		}
		if (RetryCount != other.RetryCount)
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
		if (ChallengeId != 0)
		{
			num ^= ChallengeId.GetHashCode();
		}
		if (State != DangoBrawlChallengeState.Locked)
		{
			num ^= State.GetHashCode();
		}
		if (RetryCount != 0)
		{
			num ^= RetryCount.GetHashCode();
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
		if (ChallengeId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ChallengeId);
		}
		if (State != DangoBrawlChallengeState.Locked)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)State);
		}
		if (RetryCount != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(RetryCount);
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
		if (ChallengeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChallengeId);
		}
		if (State != DangoBrawlChallengeState.Locked)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)State);
		}
		if (RetryCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RetryCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DangoBrawlChallengeInfo other)
	{
		if (other != null)
		{
			if (other.ChallengeId != 0)
			{
				ChallengeId = other.ChallengeId;
			}
			if (other.State != DangoBrawlChallengeState.Locked)
			{
				State = other.State;
			}
			if (other.RetryCount != 0)
			{
				RetryCount = other.RetryCount;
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
			case 8u:
				ChallengeId = input.ReadInt32();
				break;
			case 16u:
				State = (DangoBrawlChallengeState)input.ReadEnum();
				break;
			case 24u:
				RetryCount = input.ReadInt32();
				break;
			}
		}
	}
}
