using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.InvalidItemResponse)]
public sealed class InvalidItemResponse : IMessage<InvalidItemResponse>, IMessage, IEquatable<InvalidItemResponse>, IDeepCloneable<InvalidItemResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int HasInvalidItemFieldNumber = 12;

	private bool hasInvalidItem_;

	public const int HasExpireConvertItemFieldNumber = 14;

	private bool hasExpireConvertItem_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasInvalidItem
	{
		get
		{
			return hasInvalidItem_;
		}
		set
		{
			hasInvalidItem_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasExpireConvertItem
	{
		get
		{
			return hasExpireConvertItem_;
		}
		set
		{
			hasExpireConvertItem_ = value;
		}
	}

	public static InvalidItemResponse Create()
	{
		return new InvalidItemResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InvalidItemResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InvalidItemResponse(InvalidItemResponse other)
		: this()
	{
		hasInvalidItem_ = other.hasInvalidItem_;
		hasExpireConvertItem_ = other.hasExpireConvertItem_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InvalidItemResponse Clone()
	{
		return new InvalidItemResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as InvalidItemResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(InvalidItemResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (HasInvalidItem != other.HasInvalidItem)
		{
			return false;
		}
		if (HasExpireConvertItem != other.HasExpireConvertItem)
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
		if (HasInvalidItem)
		{
			num ^= HasInvalidItem.GetHashCode();
		}
		if (HasExpireConvertItem)
		{
			num ^= HasExpireConvertItem.GetHashCode();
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
		if (HasInvalidItem)
		{
			output.WriteRawTag((byte)96);
			output.WriteBool(HasInvalidItem);
		}
		if (HasExpireConvertItem)
		{
			output.WriteRawTag((byte)112);
			output.WriteBool(HasExpireConvertItem);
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
		if (HasInvalidItem)
		{
			num += 2;
		}
		if (HasExpireConvertItem)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(InvalidItemResponse other)
	{
		if (other != null)
		{
			if (other.HasInvalidItem)
			{
				HasInvalidItem = other.HasInvalidItem;
			}
			if (other.HasExpireConvertItem)
			{
				HasExpireConvertItem = other.HasExpireConvertItem;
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
			case 96u:
				HasInvalidItem = input.ReadBool();
				break;
			case 112u:
				HasExpireConvertItem = input.ReadBool();
				break;
			}
		}
	}
}
