using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PlayerAttr : IMessage<PlayerAttr>, IMessage, IEquatable<PlayerAttr>, IDeepCloneable<PlayerAttr>, IBufferMessage
{
	public enum ValueOneofCase
	{
		None = 0,
		Int32Value = 3,
		StringValue = 4
	}

	private static readonly MessageParser<PlayerAttr> _parser = new MessageParser<PlayerAttr>((Func<PlayerAttr>)(() => new PlayerAttr()));

	private UnknownFieldSet _unknownFields;

	public const int KeyFieldNumber = 1;

	private PlayerAttrKey key_;

	public const int ValueTypeFieldNumber = 2;

	private PlayerAttrType valueType_;

	public const int Int32ValueFieldNumber = 3;

	public const int StringValueFieldNumber = 4;

	private object value_;

	private ValueOneofCase valueCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PlayerAttr> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerAttrKey Key
	{
		get
		{
			return key_;
		}
		set
		{
			key_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerAttrType ValueType
	{
		get
		{
			return valueType_;
		}
		set
		{
			valueType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Int32Value
	{
		get
		{
			if (!HasInt32Value)
			{
				return 0;
			}
			return (int)value_;
		}
		set
		{
			value_ = value;
			valueCase_ = ValueOneofCase.Int32Value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasInt32Value => valueCase_ == ValueOneofCase.Int32Value;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string StringValue
	{
		get
		{
			if (!HasStringValue)
			{
				return "";
			}
			return (string)value_;
		}
		set
		{
			value_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
			valueCase_ = ValueOneofCase.StringValue;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasStringValue => valueCase_ == ValueOneofCase.StringValue;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ValueOneofCase ValueCase => valueCase_;

	public static PlayerAttr Create()
	{
		return new PlayerAttr();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerAttr()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerAttr(PlayerAttr other)
		: this()
	{
		key_ = other.key_;
		valueType_ = other.valueType_;
		switch (other.ValueCase)
		{
		case ValueOneofCase.Int32Value:
			Int32Value = other.Int32Value;
			break;
		case ValueOneofCase.StringValue:
			StringValue = other.StringValue;
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerAttr Clone()
	{
		return new PlayerAttr(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearInt32Value()
	{
		if (HasInt32Value)
		{
			ClearValue();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearStringValue()
	{
		if (HasStringValue)
		{
			ClearValue();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearValue()
	{
		valueCase_ = ValueOneofCase.None;
		value_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PlayerAttr);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PlayerAttr other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Key != other.Key)
		{
			return false;
		}
		if (ValueType != other.ValueType)
		{
			return false;
		}
		if (Int32Value != other.Int32Value)
		{
			return false;
		}
		if (StringValue != other.StringValue)
		{
			return false;
		}
		if (ValueCase != other.ValueCase)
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
		if (Key != PlayerAttrKey.Level)
		{
			num ^= Key.GetHashCode();
		}
		if (ValueType != PlayerAttrType.Int32)
		{
			num ^= ValueType.GetHashCode();
		}
		if (HasInt32Value)
		{
			num ^= Int32Value.GetHashCode();
		}
		if (HasStringValue)
		{
			num ^= StringValue.GetHashCode();
		}
		num ^= (int)valueCase_;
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
		if (Key != PlayerAttrKey.Level)
		{
			output.WriteRawTag((byte)8);
			output.WriteEnum((int)Key);
		}
		if (ValueType != PlayerAttrType.Int32)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)ValueType);
		}
		if (HasInt32Value)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(Int32Value);
		}
		if (HasStringValue)
		{
			output.WriteRawTag((byte)34);
			output.WriteString(StringValue);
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
		if (Key != PlayerAttrKey.Level)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Key);
		}
		if (ValueType != PlayerAttrType.Int32)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ValueType);
		}
		if (HasInt32Value)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Int32Value);
		}
		if (HasStringValue)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(StringValue);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PlayerAttr other)
	{
		if (other != null)
		{
			if (other.Key != PlayerAttrKey.Level)
			{
				Key = other.Key;
			}
			if (other.ValueType != PlayerAttrType.Int32)
			{
				ValueType = other.ValueType;
			}
			switch (other.ValueCase)
			{
			case ValueOneofCase.Int32Value:
				Int32Value = other.Int32Value;
				break;
			case ValueOneofCase.StringValue:
				StringValue = other.StringValue;
				break;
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
				Key = (PlayerAttrKey)input.ReadEnum();
				break;
			case 16u:
				ValueType = (PlayerAttrType)input.ReadEnum();
				break;
			case 24u:
				Int32Value = input.ReadInt32();
				break;
			case 34u:
				StringValue = input.ReadString();
				break;
			}
		}
	}
}
