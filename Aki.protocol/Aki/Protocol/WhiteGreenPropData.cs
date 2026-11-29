using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class WhiteGreenPropData : IMessage<WhiteGreenPropData>, IMessage, IEquatable<WhiteGreenPropData>, IDeepCloneable<WhiteGreenPropData>, IBufferMessage
{
	private static readonly MessageParser<WhiteGreenPropData> _parser = new MessageParser<WhiteGreenPropData>((Func<WhiteGreenPropData>)(() => new WhiteGreenPropData()));

	private UnknownFieldSet _unknownFields;

	public const int AttributeTypeFieldNumber = 1;

	private int attributeType_;

	public const int WhiteValueFieldNumber = 2;

	private int whiteValue_;

	public const int GreenValueFieldNumber = 3;

	private int greenValue_;

	public const int CurrentValueFieldNumber = 4;

	private int currentValue_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<WhiteGreenPropData> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AttributeType
	{
		get
		{
			return attributeType_;
		}
		set
		{
			attributeType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int WhiteValue
	{
		get
		{
			return whiteValue_;
		}
		set
		{
			whiteValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GreenValue
	{
		get
		{
			return greenValue_;
		}
		set
		{
			greenValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurrentValue
	{
		get
		{
			return currentValue_;
		}
		set
		{
			currentValue_ = value;
		}
	}

	public static WhiteGreenPropData Create()
	{
		return new WhiteGreenPropData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WhiteGreenPropData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WhiteGreenPropData(WhiteGreenPropData other)
		: this()
	{
		attributeType_ = other.attributeType_;
		whiteValue_ = other.whiteValue_;
		greenValue_ = other.greenValue_;
		currentValue_ = other.currentValue_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WhiteGreenPropData Clone()
	{
		return new WhiteGreenPropData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as WhiteGreenPropData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(WhiteGreenPropData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (AttributeType != other.AttributeType)
		{
			return false;
		}
		if (WhiteValue != other.WhiteValue)
		{
			return false;
		}
		if (GreenValue != other.GreenValue)
		{
			return false;
		}
		if (CurrentValue != other.CurrentValue)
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
		if (AttributeType != 0)
		{
			num ^= AttributeType.GetHashCode();
		}
		if (WhiteValue != 0)
		{
			num ^= WhiteValue.GetHashCode();
		}
		if (GreenValue != 0)
		{
			num ^= GreenValue.GetHashCode();
		}
		if (CurrentValue != 0)
		{
			num ^= CurrentValue.GetHashCode();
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
		if (AttributeType != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(AttributeType);
		}
		if (WhiteValue != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(WhiteValue);
		}
		if (GreenValue != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(GreenValue);
		}
		if (CurrentValue != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(CurrentValue);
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
		if (AttributeType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AttributeType);
		}
		if (WhiteValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WhiteValue);
		}
		if (GreenValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GreenValue);
		}
		if (CurrentValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurrentValue);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(WhiteGreenPropData other)
	{
		if (other != null)
		{
			if (other.AttributeType != 0)
			{
				AttributeType = other.AttributeType;
			}
			if (other.WhiteValue != 0)
			{
				WhiteValue = other.WhiteValue;
			}
			if (other.GreenValue != 0)
			{
				GreenValue = other.GreenValue;
			}
			if (other.CurrentValue != 0)
			{
				CurrentValue = other.CurrentValue;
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
			case 8u:
				AttributeType = input.ReadInt32();
				break;
			case 16u:
				WhiteValue = input.ReadInt32();
				break;
			case 24u:
				GreenValue = input.ReadInt32();
				break;
			case 32u:
				CurrentValue = input.ReadInt32();
				break;
			}
		}
	}
}
