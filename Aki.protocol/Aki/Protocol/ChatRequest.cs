using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ChatRequest)]
public sealed class ChatRequest : IMessage<ChatRequest>, IMessage, IEquatable<ChatRequest>, IDeepCloneable<ChatRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ChannelIdFieldNumber = 5;

	private int channelId_;

	public const int ContentFieldNumber = 15;

	private string content_ = "";

	public const int ChatParamsFieldNumber = 13;

	private static readonly FieldCodec<string> _repeated_chatParams_codec = FieldCodec.ForString(106u);

	private readonly RepeatedField<string> chatParams_ = new RepeatedField<string>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ChannelId
	{
		get
		{
			return channelId_;
		}
		set
		{
			channelId_ = value;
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
	public RepeatedField<string> ChatParams => chatParams_;

	public static ChatRequest Create()
	{
		return new ChatRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChatRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChatRequest(ChatRequest other)
		: this()
	{
		channelId_ = other.channelId_;
		content_ = other.content_;
		chatParams_ = other.chatParams_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChatRequest Clone()
	{
		return new ChatRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ChatRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ChatRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ChannelId != other.ChannelId)
		{
			return false;
		}
		if (Content != other.Content)
		{
			return false;
		}
		if (!chatParams_.Equals(other.chatParams_))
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
		if (ChannelId != 0)
		{
			num ^= ChannelId.GetHashCode();
		}
		if (Content.Length != 0)
		{
			num ^= Content.GetHashCode();
		}
		num ^= ((object)chatParams_).GetHashCode();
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
		if (ChannelId != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(ChannelId);
		}
		chatParams_.WriteTo(ref output, _repeated_chatParams_codec);
		if (Content.Length != 0)
		{
			output.WriteRawTag((byte)122);
			output.WriteString(Content);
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
		if (ChannelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChannelId);
		}
		if (Content.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Content);
		}
		num += chatParams_.CalculateSize(_repeated_chatParams_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ChatRequest other)
	{
		if (other != null)
		{
			if (other.ChannelId != 0)
			{
				ChannelId = other.ChannelId;
			}
			if (other.Content.Length != 0)
			{
				Content = other.Content;
			}
			chatParams_.Add((IEnumerable<string>)other.chatParams_);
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
				ChannelId = input.ReadInt32();
				break;
			case 106u:
				chatParams_.AddEntriesFrom(ref input, _repeated_chatParams_codec);
				break;
			case 122u:
				Content = input.ReadString();
				break;
			}
		}
	}
}
