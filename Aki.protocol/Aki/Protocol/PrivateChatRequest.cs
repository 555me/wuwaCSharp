using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PrivateChatRequest)]
public sealed class PrivateChatRequest : IMessage<PrivateChatRequest>, IMessage, IEquatable<PrivateChatRequest>, IDeepCloneable<PrivateChatRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TargetUIDFieldNumber = 3;

	private int targetUID_;

	public const int ChatContentTypeFieldNumber = 13;

	private ChatContentType chatContentType_;

	public const int ContentFieldNumber = 14;

	private string content_ = "";

	public const int XboxBlockedPlayerIdsFieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_xboxBlockedPlayerIds_codec = FieldCodec.ForInt32(90u);

	private readonly RepeatedField<int> xboxBlockedPlayerIds_ = new RepeatedField<int>();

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

	public static PrivateChatRequest Create()
	{
		return new PrivateChatRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PrivateChatRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PrivateChatRequest(PrivateChatRequest other)
		: this()
	{
		targetUID_ = other.targetUID_;
		chatContentType_ = other.chatContentType_;
		content_ = other.content_;
		xboxBlockedPlayerIds_ = other.xboxBlockedPlayerIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PrivateChatRequest Clone()
	{
		return new PrivateChatRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PrivateChatRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PrivateChatRequest other)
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
		if (TargetUID != 0)
		{
			num ^= TargetUID.GetHashCode();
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
		if (TargetUID != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(TargetUID);
		}
		xboxBlockedPlayerIds_.WriteTo(ref output, _repeated_xboxBlockedPlayerIds_codec);
		if (ChatContentType != ChatContentType.Text)
		{
			output.WriteRawTag((byte)104);
			output.WriteEnum((int)ChatContentType);
		}
		if (Content.Length != 0)
		{
			output.WriteRawTag((byte)114);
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
		if (TargetUID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TargetUID);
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
	public void MergeFrom(PrivateChatRequest other)
	{
		if (other != null)
		{
			if (other.TargetUID != 0)
			{
				TargetUID = other.TargetUID;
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
			case 24u:
				TargetUID = input.ReadInt32();
				break;
			case 88u:
			case 90u:
				xboxBlockedPlayerIds_.AddEntriesFrom(ref input, _repeated_xboxBlockedPlayerIds_codec);
				break;
			case 104u:
				ChatContentType = (ChatContentType)input.ReadEnum();
				break;
			case 114u:
				Content = input.ReadString();
				break;
			}
		}
	}
}
