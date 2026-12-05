using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ChannelChatRequest)]
public sealed class ChannelChatRequest : IMessage<ChannelChatRequest>, IMessage, IEquatable<ChannelChatRequest>, IDeepCloneable<ChannelChatRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ChannelTypeFieldNumber = 4;

	private ChatChannelType channelType_;

	public const int SubChannelTypeFieldNumber = 2;

	private SubChatChannelType subChannelType_;

	public const int ChatContentTypeFieldNumber = 5;

	private ChatContentType chatContentType_;

	public const int ContentFieldNumber = 12;

	private string content_ = "";

	public const int XboxBlockedPlayerIdsFieldNumber = 15;

	private static readonly FieldCodec<int> _repeated_xboxBlockedPlayerIds_codec = FieldCodec.ForInt32(122u);

	private readonly RepeatedField<int> xboxBlockedPlayerIds_ = new RepeatedField<int>();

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
	public ChatContentType ChatContentType
	{
		get
		{
			return chatContentType_;
		}
		set
		{
			chatContentType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Content
	{
		get
		{
			return content_;
		}
		set
		{
			content_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> XboxBlockedPlayerIds => xboxBlockedPlayerIds_;

	public static ChannelChatRequest Create()
	{
		return new ChannelChatRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChannelChatRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChannelChatRequest(ChannelChatRequest other)
		: this()
	{
		channelType_ = other.channelType_;
		subChannelType_ = other.subChannelType_;
		chatContentType_ = other.chatContentType_;
		content_ = other.content_;
		xboxBlockedPlayerIds_ = other.xboxBlockedPlayerIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChannelChatRequest Clone()
	{
		return new ChannelChatRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ChannelChatRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ChannelChatRequest other)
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
		if (ChatContentType != other.ChatContentType)
		{
			return false;
		}
		if (Content != other.Content)
		{
			return false;
		}
		if (!xboxBlockedPlayerIds_.Equals(other.xboxBlockedPlayerIds_))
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
		if (ChatContentType != ChatContentType.Text)
		{
			num ^= ChatContentType.GetHashCode();
		}
		if (Content.Length != 0)
		{
			num ^= Content.GetHashCode();
		}
		num ^= ((object)xboxBlockedPlayerIds_).GetHashCode();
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
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)SubChannelType);
		}
		if (ChannelType != ChatChannelType.Default)
		{
			output.WriteRawTag((byte)32);
			output.WriteEnum((int)ChannelType);
		}
		if (ChatContentType != ChatContentType.Text)
		{
			output.WriteRawTag((byte)40);
			output.WriteEnum((int)ChatContentType);
		}
		if (Content.Length != 0)
		{
			output.WriteRawTag((byte)98);
			output.WriteString(Content);
		}
		xboxBlockedPlayerIds_.WriteTo(ref output, _repeated_xboxBlockedPlayerIds_codec);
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
		if (ChatContentType != ChatContentType.Text)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ChatContentType);
		}
		if (Content.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Content);
		}
		num += xboxBlockedPlayerIds_.CalculateSize(_repeated_xboxBlockedPlayerIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ChannelChatRequest other)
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
			if (other.ChatContentType != ChatContentType.Text)
			{
				ChatContentType = other.ChatContentType;
			}
			if (other.Content.Length != 0)
			{
				Content = other.Content;
			}
			xboxBlockedPlayerIds_.Add((IEnumerable<int>)other.xboxBlockedPlayerIds_);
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
				SubChannelType = (SubChatChannelType)input.ReadEnum();
				break;
			case 32u:
				ChannelType = (ChatChannelType)input.ReadEnum();
				break;
			case 40u:
				ChatContentType = (ChatContentType)input.ReadEnum();
				break;
			case 98u:
				Content = input.ReadString();
				break;
			case 120u:
			case 122u:
				xboxBlockedPlayerIds_.AddEntriesFrom(ref input, _repeated_xboxBlockedPlayerIds_codec);
				break;
			}
		}
	}
}
