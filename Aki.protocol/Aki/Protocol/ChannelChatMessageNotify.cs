using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ChannelChatMessageNotify)]
public sealed class ChannelChatMessageNotify : IMessage<ChannelChatMessageNotify>, IMessage, IEquatable<ChannelChatMessageNotify>, IDeepCloneable<ChannelChatMessageNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ChannelTypeFieldNumber = 15;

	private ChatChannelType channelType_;

	public const int SubChannelTypeFieldNumber = 4;

	private SubChatChannelType subChannelType_;

	public const int MessageInfoFieldNumber = 3;

	private ChannelChatMessageInfo messageInfo_;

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
	public ChannelChatMessageInfo MessageInfo
	{
		get
		{
			return messageInfo_;
		}
		set
		{
			messageInfo_ = value;
		}
	}

	public static ChannelChatMessageNotify Create()
	{
		return new ChannelChatMessageNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChannelChatMessageNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChannelChatMessageNotify(ChannelChatMessageNotify other)
		: this()
	{
		channelType_ = other.channelType_;
		subChannelType_ = other.subChannelType_;
		messageInfo_ = ((other.messageInfo_ != null) ? other.messageInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChannelChatMessageNotify Clone()
	{
		return new ChannelChatMessageNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ChannelChatMessageNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ChannelChatMessageNotify other)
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
		if (!object.Equals(MessageInfo, other.MessageInfo))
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
		if (messageInfo_ != null)
		{
			num ^= MessageInfo.GetHashCode();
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
		if (messageInfo_ != null)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)MessageInfo);
		}
		if (SubChannelType != SubChatChannelType.WorldTeam)
		{
			output.WriteRawTag((byte)32);
			output.WriteEnum((int)SubChannelType);
		}
		if (ChannelType != ChatChannelType.Default)
		{
			output.WriteRawTag((byte)120);
			output.WriteEnum((int)ChannelType);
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
		if (ChannelType != ChatChannelType.Default)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ChannelType);
		}
		if (SubChannelType != SubChatChannelType.WorldTeam)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)SubChannelType);
		}
		if (messageInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MessageInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ChannelChatMessageNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ChannelType != ChatChannelType.Default)
		{
			ChannelType = other.ChannelType;
		}
		if (other.SubChannelType != SubChatChannelType.WorldTeam)
		{
			SubChannelType = other.SubChannelType;
		}
		if (other.messageInfo_ != null)
		{
			if (messageInfo_ == null)
			{
				MessageInfo = new ChannelChatMessageInfo();
			}
			MessageInfo.MergeFrom(other.MessageInfo);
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
			case 26u:
				if (messageInfo_ == null)
				{
					MessageInfo = new ChannelChatMessageInfo();
				}
				input.ReadMessage((IMessage)(object)MessageInfo);
				break;
			case 32u:
				SubChannelType = (SubChatChannelType)input.ReadEnum();
				break;
			case 120u:
				ChannelType = (ChatChannelType)input.ReadEnum();
				break;
			}
		}
	}
}
