using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ShortMessageChatThemeChangeRequest)]
public sealed class ShortMessageChatThemeChangeRequest : IMessage<ShortMessageChatThemeChangeRequest>, IMessage, IEquatable<ShortMessageChatThemeChangeRequest>, IDeepCloneable<ShortMessageChatThemeChangeRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ChatThemeIdFieldNumber = 6;

	private int chatThemeId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ChatThemeId
	{
		get
		{
			return chatThemeId_;
		}
		set
		{
			chatThemeId_ = value;
		}
	}

	public static ShortMessageChatThemeChangeRequest Create()
	{
		return new ShortMessageChatThemeChangeRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ShortMessageChatThemeChangeRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ShortMessageChatThemeChangeRequest(ShortMessageChatThemeChangeRequest other)
		: this()
	{
		chatThemeId_ = other.chatThemeId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ShortMessageChatThemeChangeRequest Clone()
	{
		return new ShortMessageChatThemeChangeRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ShortMessageChatThemeChangeRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ShortMessageChatThemeChangeRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ChatThemeId != other.ChatThemeId)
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
		if (ChatThemeId != 0)
		{
			num ^= ChatThemeId.GetHashCode();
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
		if (ChatThemeId != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(ChatThemeId);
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
		if (ChatThemeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChatThemeId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ShortMessageChatThemeChangeRequest other)
	{
		if (other != null)
		{
			if (other.ChatThemeId != 0)
			{
				ChatThemeId = other.ChatThemeId;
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
			if (num != 48)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				ChatThemeId = input.ReadInt32();
			}
		}
	}
}
