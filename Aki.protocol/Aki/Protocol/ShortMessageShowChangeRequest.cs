using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ShortMessageShowChangeRequest)]
public sealed class ShortMessageShowChangeRequest : IMessage<ShortMessageShowChangeRequest>, IMessage, IEquatable<ShortMessageShowChangeRequest>, IDeepCloneable<ShortMessageShowChangeRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int BubbleIdFieldNumber = 12;

	private int bubbleId_;

	public const int ChatBgIdFieldNumber = 7;

	private int chatBgId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BubbleId
	{
		get
		{
			return bubbleId_;
		}
		set
		{
			bubbleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ChatBgId
	{
		get
		{
			return chatBgId_;
		}
		set
		{
			chatBgId_ = value;
		}
	}

	public static ShortMessageShowChangeRequest Create()
	{
		return new ShortMessageShowChangeRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ShortMessageShowChangeRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ShortMessageShowChangeRequest(ShortMessageShowChangeRequest other)
		: this()
	{
		bubbleId_ = other.bubbleId_;
		chatBgId_ = other.chatBgId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ShortMessageShowChangeRequest Clone()
	{
		return new ShortMessageShowChangeRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ShortMessageShowChangeRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ShortMessageShowChangeRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (BubbleId != other.BubbleId)
		{
			return false;
		}
		if (ChatBgId != other.ChatBgId)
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
		if (BubbleId != 0)
		{
			num ^= BubbleId.GetHashCode();
		}
		if (ChatBgId != 0)
		{
			num ^= ChatBgId.GetHashCode();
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
		if (ChatBgId != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(ChatBgId);
		}
		if (BubbleId != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(BubbleId);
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
		if (BubbleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BubbleId);
		}
		if (ChatBgId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChatBgId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ShortMessageShowChangeRequest other)
	{
		if (other != null)
		{
			if (other.BubbleId != 0)
			{
				BubbleId = other.BubbleId;
			}
			if (other.ChatBgId != 0)
			{
				ChatBgId = other.ChatBgId;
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
			case 56u:
				ChatBgId = input.ReadInt32();
				break;
			case 96u:
				BubbleId = input.ReadInt32();
				break;
			}
		}
	}
}
