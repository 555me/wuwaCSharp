using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ChannelChatHistoryNotify)]
public sealed class ChannelChatHistoryNotify : IMessage<ChannelChatHistoryNotify>, IMessage, IEquatable<ChannelChatHistoryNotify>, IDeepCloneable<ChannelChatHistoryNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ChannelTypeFieldNumber = 6;

	private ChatChannelType channelType_;

	public const int SubChannelTypeFieldNumber = 4;

	private SubChatChannelType subChannelType_;

	public const int MessageInfosFieldNumber = 11;

	private static readonly FieldCodec<ChannelChatMessageInfo> _repeated_messageInfos_codec = FieldCodec.ForMessage<ChannelChatMessageInfo>(90u, ChannelChatMessageInfo.Parser);

	private readonly RepeatedField<ChannelChatMessageInfo> messageInfos_ = new RepeatedField<ChannelChatMessageInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChatChannelType ChannelType
	{
		get
		{
			return channelType_;
		}
		set
		{
			channelType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SubChatChannelType SubChannelType
	{
		get
		{
			return subChannelType_;
		}
		set
		{
			subChannelType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ChannelChatMessageInfo> MessageInfos => messageInfos_;

	public static ChannelChatHistoryNotify Create()
	{
		return new ChannelChatHistoryNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChannelChatHistoryNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChannelChatHistoryNotify(ChannelChatHistoryNotify other)
		: this()
	{
		channelType_ = other.channelType_;
		subChannelType_ = other.subChannelType_;
		messageInfos_ = other.messageInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChannelChatHistoryNotify Clone()
	{
		return new ChannelChatHistoryNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ChannelChatHistoryNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ChannelChatHistoryNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ChannelType != other.ChannelType)
		{
			return false;
		}
		if (SubChannelType != other.SubChannelType)
		{
			return false;
		}
		if (!messageInfos_.Equals(other.messageInfos_))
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
		if (ChannelType != ChatChannelType.Default)
		{
			num ^= ChannelType.GetHashCode();
		}
		if (SubChannelType != SubChatChannelType.WorldTeam)
		{
			num ^= SubChannelType.GetHashCode();
		}
		num ^= ((object)messageInfos_).GetHashCode();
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
		if (SubChannelType != SubChatChannelType.WorldTeam)
		{
			output.WriteRawTag((byte)32);
			output.WriteEnum((int)SubChannelType);
		}
		if (ChannelType != ChatChannelType.Default)
		{
			output.WriteRawTag((byte)48);
			output.WriteEnum((int)ChannelType);
		}
		messageInfos_.WriteTo(ref output, _repeated_messageInfos_codec);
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
		if (ChannelType != ChatChannelType.Default)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ChannelType);
		}
		if (SubChannelType != SubChatChannelType.WorldTeam)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)SubChannelType);
		}
		num += messageInfos_.CalculateSize(_repeated_messageInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ChannelChatHistoryNotify other)
	{
		if (other != null)
		{
			if (other.ChannelType != ChatChannelType.Default)
			{
				ChannelType = other.ChannelType;
			}
			if (other.SubChannelType != SubChatChannelType.WorldTeam)
			{
				SubChannelType = other.SubChannelType;
			}
			messageInfos_.Add((IEnumerable<ChannelChatMessageInfo>)other.messageInfos_);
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
				SubChannelType = (SubChatChannelType)input.ReadEnum();
				break;
			case 48u:
				ChannelType = (ChatChannelType)input.ReadEnum();
				break;
			case 90u:
				messageInfos_.AddEntriesFrom(ref input, _repeated_messageInfos_codec);
				break;
			}
		}
	}
}
