using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MessageDecodeFailNotify)]
public sealed class MessageDecodeFailNotify : IMessage<MessageDecodeFailNotify>, IMessage, IEquatable<MessageDecodeFailNotify>, IDeepCloneable<MessageDecodeFailNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CodeFieldNumber = 15;

	private ErrorCode code_;

	public const int ConvFieldNumber = 14;

	private uint conv_;

	public const int ChannelIdFieldNumber = 2;

	private string channelId_ = "";

	public const int SeqNoFieldNumber = 1;

	private int seqNo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode Code
	{
		get
		{
			return code_;
		}
		set
		{
			code_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint Conv
	{
		get
		{
			return conv_;
		}
		set
		{
			conv_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string ChannelId
	{
		get
		{
			return channelId_;
		}
		set
		{
			channelId_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SeqNo
	{
		get
		{
			return seqNo_;
		}
		set
		{
			seqNo_ = value;
		}
	}

	public static MessageDecodeFailNotify Create()
	{
		return new MessageDecodeFailNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MessageDecodeFailNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MessageDecodeFailNotify(MessageDecodeFailNotify other)
		: this()
	{
		code_ = other.code_;
		conv_ = other.conv_;
		channelId_ = other.channelId_;
		seqNo_ = other.seqNo_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MessageDecodeFailNotify Clone()
	{
		return new MessageDecodeFailNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MessageDecodeFailNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MessageDecodeFailNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Code != other.Code)
		{
			return false;
		}
		if (Conv != other.Conv)
		{
			return false;
		}
		if (ChannelId != other.ChannelId)
		{
			return false;
		}
		if (SeqNo != other.SeqNo)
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
		if (Code != ErrorCode.Success)
		{
			num ^= Code.GetHashCode();
		}
		if (Conv != 0)
		{
			num ^= Conv.GetHashCode();
		}
		if (ChannelId.Length != 0)
		{
			num ^= ChannelId.GetHashCode();
		}
		if (SeqNo != 0)
		{
			num ^= SeqNo.GetHashCode();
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
		if (SeqNo != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(SeqNo);
		}
		if (ChannelId.Length != 0)
		{
			output.WriteRawTag((byte)18);
			output.WriteString(ChannelId);
		}
		if (Conv != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteUInt32(Conv);
		}
		if (Code != ErrorCode.Success)
		{
			output.WriteRawTag((byte)120);
			output.WriteEnum((int)Code);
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
		if (Code != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Code);
		}
		if (Conv != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Conv);
		}
		if (ChannelId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ChannelId);
		}
		if (SeqNo != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SeqNo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MessageDecodeFailNotify other)
	{
		if (other != null)
		{
			if (other.Code != ErrorCode.Success)
			{
				Code = other.Code;
			}
			if (other.Conv != 0)
			{
				Conv = other.Conv;
			}
			if (other.ChannelId.Length != 0)
			{
				ChannelId = other.ChannelId;
			}
			if (other.SeqNo != 0)
			{
				SeqNo = other.SeqNo;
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
				SeqNo = input.ReadInt32();
				break;
			case 18u:
				ChannelId = input.ReadString();
				break;
			case 112u:
				Conv = input.ReadUInt32();
				break;
			case 120u:
				Code = (ErrorCode)input.ReadEnum();
				break;
			}
		}
	}
}
