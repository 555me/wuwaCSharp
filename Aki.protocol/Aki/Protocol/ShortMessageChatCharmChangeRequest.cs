using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ShortMessageChatCharmChangeRequest)]
public sealed class ShortMessageChatCharmChangeRequest : IMessage<ShortMessageChatCharmChangeRequest>, IMessage, IEquatable<ShortMessageChatCharmChangeRequest>, IDeepCloneable<ShortMessageChatCharmChangeRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ChatCharmIdFieldNumber = 10;

	private int chatCharmId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ChatCharmId
	{
		get
		{
			return chatCharmId_;
		}
		set
		{
			chatCharmId_ = value;
		}
	}

	public static ShortMessageChatCharmChangeRequest Create()
	{
		return new ShortMessageChatCharmChangeRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ShortMessageChatCharmChangeRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ShortMessageChatCharmChangeRequest(ShortMessageChatCharmChangeRequest other)
		: this()
	{
		chatCharmId_ = other.chatCharmId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ShortMessageChatCharmChangeRequest Clone()
	{
		return new ShortMessageChatCharmChangeRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ShortMessageChatCharmChangeRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ShortMessageChatCharmChangeRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ChatCharmId != other.ChatCharmId)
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
		if (ChatCharmId != 0)
		{
			num ^= ChatCharmId.GetHashCode();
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
		if (ChatCharmId != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(ChatCharmId);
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
		if (ChatCharmId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChatCharmId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ShortMessageChatCharmChangeRequest other)
	{
		if (other != null)
		{
			if (other.ChatCharmId != 0)
			{
				ChatCharmId = other.ChatCharmId;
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
			if (num != 80)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				ChatCharmId = input.ReadInt32();
			}
		}
	}
}
