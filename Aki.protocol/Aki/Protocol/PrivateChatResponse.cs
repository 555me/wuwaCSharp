using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PrivateChatResponse)]
public sealed class PrivateChatResponse : IMessage<PrivateChatResponse>, IMessage, IEquatable<PrivateChatResponse>, IDeepCloneable<PrivateChatResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TargetUIDFieldNumber = 12;

	private int targetUID_;

	public const int ErrorCodeFieldNumber = 14;

	private ErrorCode errorCode_;

	public const int MsgIdFieldNumber = 6;

	private string msgId_ = "";

	public const int FilterMsgFieldNumber = 5;

	private string filterMsg_ = "";

	public const int BanEndTimeFieldNumber = 9;

	private long banEndTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TargetUID
	{
		get
		{
			return targetUID_;
		}
		set
		{
			targetUID_ = value;
		}
	}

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
	public string MsgId
	{
		get
		{
			return msgId_;
		}
		set
		{
			msgId_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string FilterMsg
	{
		get
		{
			return filterMsg_;
		}
		set
		{
			filterMsg_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long BanEndTime
	{
		get
		{
			return banEndTime_;
		}
		set
		{
			banEndTime_ = value;
		}
	}

	public static PrivateChatResponse Create()
	{
		return new PrivateChatResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PrivateChatResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PrivateChatResponse(PrivateChatResponse other)
		: this()
	{
		targetUID_ = other.targetUID_;
		errorCode_ = other.errorCode_;
		msgId_ = other.msgId_;
		filterMsg_ = other.filterMsg_;
		banEndTime_ = other.banEndTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PrivateChatResponse Clone()
	{
		return new PrivateChatResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PrivateChatResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PrivateChatResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TargetUID != other.TargetUID)
		{
			return false;
		}
		if (ErrorCode != other.ErrorCode)
		{
			return false;
		}
		if (MsgId != other.MsgId)
		{
			return false;
		}
		if (FilterMsg != other.FilterMsg)
		{
			return false;
		}
		if (BanEndTime != other.BanEndTime)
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
		if (TargetUID != 0)
		{
			num ^= TargetUID.GetHashCode();
		}
		if (ErrorCode != ErrorCode.Success)
		{
			num ^= ErrorCode.GetHashCode();
		}
		if (MsgId.Length != 0)
		{
			num ^= MsgId.GetHashCode();
		}
		if (FilterMsg.Length != 0)
		{
			num ^= FilterMsg.GetHashCode();
		}
		if (BanEndTime != 0L)
		{
			num ^= BanEndTime.GetHashCode();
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
		if (FilterMsg.Length != 0)
		{
			output.WriteRawTag((byte)42);
			output.WriteString(FilterMsg);
		}
		if (MsgId.Length != 0)
		{
			output.WriteRawTag((byte)50);
			output.WriteString(MsgId);
		}
		if (BanEndTime != 0L)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt64(BanEndTime);
		}
		if (TargetUID != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(TargetUID);
		}
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)112);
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
		if (TargetUID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TargetUID);
		}
		if (ErrorCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ErrorCode);
		}
		if (MsgId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MsgId);
		}
		if (FilterMsg.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FilterMsg);
		}
		if (BanEndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BanEndTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PrivateChatResponse other)
	{
		if (other != null)
		{
			if (other.TargetUID != 0)
			{
				TargetUID = other.TargetUID;
			}
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
			if (other.MsgId.Length != 0)
			{
				MsgId = other.MsgId;
			}
			if (other.FilterMsg.Length != 0)
			{
				FilterMsg = other.FilterMsg;
			}
			if (other.BanEndTime != 0L)
			{
				BanEndTime = other.BanEndTime;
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
			case 42u:
				FilterMsg = input.ReadString();
				break;
			case 50u:
				MsgId = input.ReadString();
				break;
			case 72u:
				BanEndTime = input.ReadInt64();
				break;
			case 96u:
				TargetUID = input.ReadInt32();
				break;
			case 112u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			}
		}
	}
}
