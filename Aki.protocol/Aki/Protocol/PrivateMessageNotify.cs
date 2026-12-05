using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PrivateMessageNotify)]
public sealed class PrivateMessageNotify : IMessage<PrivateMessageNotify>, IMessage, IEquatable<PrivateMessageNotify>, IDeepCloneable<PrivateMessageNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ChatContentFieldNumber = 13;

	private ChatContentProto chatContent_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChatContentProto ChatContent
	{
		get
		{
			return chatContent_;
		}
		set
		{
			chatContent_ = value;
		}
	}

	public static PrivateMessageNotify Create()
	{
		return new PrivateMessageNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PrivateMessageNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PrivateMessageNotify(PrivateMessageNotify other)
		: this()
	{
		chatContent_ = ((other.chatContent_ != null) ? other.chatContent_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PrivateMessageNotify Clone()
	{
		return new PrivateMessageNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PrivateMessageNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PrivateMessageNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(ChatContent, other.ChatContent))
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
		if (chatContent_ != null)
		{
			num ^= ChatContent.GetHashCode();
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
		if (chatContent_ != null)
		{
			output.WriteRawTag((byte)106);
			output.WriteMessage((IMessage)(object)ChatContent);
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
		if (chatContent_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ChatContent);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PrivateMessageNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.chatContent_ != null)
		{
			if (chatContent_ == null)
			{
				ChatContent = new ChatContentProto();
			}
			ChatContent.MergeFrom(other.ChatContent);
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
			if (num != 106)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			if (chatContent_ == null)
			{
				ChatContent = new ChatContentProto();
			}
			input.ReadMessage((IMessage)(object)ChatContent);
		}
	}
}
