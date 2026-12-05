using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RogueWeeklyBlackFlowerResponse)]
public sealed class RogueWeeklyBlackFlowerResponse : IMessage<RogueWeeklyBlackFlowerResponse>, IMessage, IEquatable<RogueWeeklyBlackFlowerResponse>, IDeepCloneable<RogueWeeklyBlackFlowerResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 5;

	private ErrorCode errorCode_;

	public const int UseFreeCountFieldNumber = 14;

	private int useFreeCount_;

	public const int MaxFreeCountFieldNumber = 9;

	private int maxFreeCount_;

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
	public int UseFreeCount
	{
		get
		{
			return useFreeCount_;
		}
		set
		{
			useFreeCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxFreeCount
	{
		get
		{
			return maxFreeCount_;
		}
		set
		{
			maxFreeCount_ = value;
		}
	}

	public static RogueWeeklyBlackFlowerResponse Create()
	{
		return new RogueWeeklyBlackFlowerResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueWeeklyBlackFlowerResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueWeeklyBlackFlowerResponse(RogueWeeklyBlackFlowerResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		useFreeCount_ = other.useFreeCount_;
		maxFreeCount_ = other.maxFreeCount_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueWeeklyBlackFlowerResponse Clone()
	{
		return new RogueWeeklyBlackFlowerResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RogueWeeklyBlackFlowerResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RogueWeeklyBlackFlowerResponse other)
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
		if (UseFreeCount != other.UseFreeCount)
		{
			return false;
		}
		if (MaxFreeCount != other.MaxFreeCount)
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
		if (UseFreeCount != 0)
		{
			num ^= UseFreeCount.GetHashCode();
		}
		if (MaxFreeCount != 0)
		{
			num ^= MaxFreeCount.GetHashCode();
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
			output.WriteRawTag((byte)40);
			output.WriteEnum((int)ErrorCode);
		}
		if (MaxFreeCount != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(MaxFreeCount);
		}
		if (UseFreeCount != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(UseFreeCount);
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
		if (UseFreeCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UseFreeCount);
		}
		if (MaxFreeCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxFreeCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RogueWeeklyBlackFlowerResponse other)
	{
		if (other != null)
		{
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
			if (other.UseFreeCount != 0)
			{
				UseFreeCount = other.UseFreeCount;
			}
			if (other.MaxFreeCount != 0)
			{
				MaxFreeCount = other.MaxFreeCount;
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
			case 40u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 72u:
				MaxFreeCount = input.ReadInt32();
				break;
			case 112u:
				UseFreeCount = input.ReadInt32();
				break;
			}
		}
	}
}
