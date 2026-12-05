using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Google.Protobuf.WellKnownTypes;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class Value : IMessage<Value>, IMessage, IEquatable<Value>, IDeepCloneable<Value>, IBufferMessage
{
	public enum KindOneofCase
	{
		None,
		NullValue,
		NumberValue,
		StringValue,
		BoolValue,
		StructValue,
		ListValue
	}

	private static readonly MessageParser<Value> _parser = new MessageParser<Value>(() => new Value());

	private UnknownFieldSet _unknownFields;

	public const int NullValueFieldNumber = 1;

	public const int NumberValueFieldNumber = 2;

	public const int StringValueFieldNumber = 3;

	public const int BoolValueFieldNumber = 4;

	public const int StructValueFieldNumber = 5;

	public const int ListValueFieldNumber = 6;

	private object kind_;

	private KindOneofCase kindCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<Value> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => StructReflection.Descriptor.MessageTypes[1];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NullValue NullValue
	{
		get
		{
			if (!HasNullValue)
			{
				return NullValue.NullValue;
			}
			return (NullValue)kind_;
		}
		set
		{
			kind_ = value;
			kindCase_ = KindOneofCase.NullValue;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNullValue => kindCase_ == KindOneofCase.NullValue;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public double NumberValue
	{
		get
		{
			if (!HasNumberValue)
			{
				return 0.0;
			}
			return (double)kind_;
		}
		set
		{
			kind_ = value;
			kindCase_ = KindOneofCase.NumberValue;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNumberValue => kindCase_ == KindOneofCase.NumberValue;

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
			return (string)kind_;
		}
		set
		{
			kind_ = ProtoPreconditions.CheckNotNull(value, "value");
			kindCase_ = KindOneofCase.StringValue;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasStringValue => kindCase_ == KindOneofCase.StringValue;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool BoolValue
	{
		get
		{
			if (!HasBoolValue)
			{
				return false;
			}
			return (bool)kind_;
		}
		set
		{
			kind_ = value;
			kindCase_ = KindOneofCase.BoolValue;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasBoolValue => kindCase_ == KindOneofCase.BoolValue;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Struct StructValue
	{
		get
		{
			if (kindCase_ != KindOneofCase.StructValue)
			{
				return null;
			}
			return (Struct)kind_;
		}
		set
		{
			kind_ = value;
			kindCase_ = ((value != null) ? KindOneofCase.StructValue : KindOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ListValue ListValue
	{
		get
		{
			if (kindCase_ != KindOneofCase.ListValue)
			{
				return null;
			}
			return (ListValue)kind_;
		}
		set
		{
			kind_ = value;
			kindCase_ = ((value != null) ? KindOneofCase.ListValue : KindOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KindOneofCase KindCase => kindCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Value()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Value(Value other)
		: this()
	{
		switch (other.KindCase)
		{
		case KindOneofCase.NullValue:
			NullValue = other.NullValue;
			break;
		case KindOneofCase.NumberValue:
			NumberValue = other.NumberValue;
			break;
		case KindOneofCase.StringValue:
			StringValue = other.StringValue;
			break;
		case KindOneofCase.BoolValue:
			BoolValue = other.BoolValue;
			break;
		case KindOneofCase.StructValue:
			StructValue = other.StructValue.Clone();
			break;
		case KindOneofCase.ListValue:
			ListValue = other.ListValue.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Value Clone()
	{
		return new Value(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNullValue()
	{
		if (HasNullValue)
		{
			ClearKind();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNumberValue()
	{
		if (HasNumberValue)
		{
			ClearKind();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearStringValue()
	{
		if (HasStringValue)
		{
			ClearKind();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearBoolValue()
	{
		if (HasBoolValue)
		{
			ClearKind();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearKind()
	{
		kindCase_ = KindOneofCase.None;
		kind_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as Value);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(Value other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (NullValue != other.NullValue)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(NumberValue, other.NumberValue))
		{
			return false;
		}
		if (StringValue != other.StringValue)
		{
			return false;
		}
		if (BoolValue != other.BoolValue)
		{
			return false;
		}
		if (!object.Equals(StructValue, other.StructValue))
		{
			return false;
		}
		if (!object.Equals(ListValue, other.ListValue))
		{
			return false;
		}
		if (KindCase != other.KindCase)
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
		if (HasNullValue)
		{
			num ^= NullValue.GetHashCode();
		}
		if (HasNumberValue)
		{
			num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(NumberValue);
		}
		if (HasStringValue)
		{
			num ^= StringValue.GetHashCode();
		}
		if (HasBoolValue)
		{
			num ^= BoolValue.GetHashCode();
		}
		if (kindCase_ == KindOneofCase.StructValue)
		{
			num ^= StructValue.GetHashCode();
		}
		if (kindCase_ == KindOneofCase.ListValue)
		{
			num ^= ListValue.GetHashCode();
		}
		num ^= (int)kindCase_;
		if (_unknownFields != null)
		{
			num ^= _unknownFields.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return JsonFormatter.ToDiagnosticString(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream output)
	{
		output.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
		if (HasNullValue)
		{
			output.WriteRawTag(8);
			output.WriteEnum((int)NullValue);
		}
		if (HasNumberValue)
		{
			output.WriteRawTag(17);
			output.WriteDouble(NumberValue);
		}
		if (HasStringValue)
		{
			output.WriteRawTag(26);
			output.WriteString(StringValue);
		}
		if (HasBoolValue)
		{
			output.WriteRawTag(32);
			output.WriteBool(BoolValue);
		}
		if (kindCase_ == KindOneofCase.StructValue)
		{
			output.WriteRawTag(42);
			output.WriteMessage(StructValue);
		}
		if (kindCase_ == KindOneofCase.ListValue)
		{
			output.WriteRawTag(50);
			output.WriteMessage(ListValue);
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
		if (HasNullValue)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)NullValue);
		}
		if (HasNumberValue)
		{
			num += 9;
		}
		if (HasStringValue)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(StringValue);
		}
		if (HasBoolValue)
		{
			num += 2;
		}
		if (kindCase_ == KindOneofCase.StructValue)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(StructValue);
		}
		if (kindCase_ == KindOneofCase.ListValue)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ListValue);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(Value other)
	{
		if (other == null)
		{
			return;
		}
		switch (other.KindCase)
		{
		case KindOneofCase.NullValue:
			NullValue = other.NullValue;
			break;
		case KindOneofCase.NumberValue:
			NumberValue = other.NumberValue;
			break;
		case KindOneofCase.StringValue:
			StringValue = other.StringValue;
			break;
		case KindOneofCase.BoolValue:
			BoolValue = other.BoolValue;
			break;
		case KindOneofCase.StructValue:
			if (StructValue == null)
			{
				StructValue = new Struct();
			}
			StructValue.MergeFrom(other.StructValue);
			break;
		case KindOneofCase.ListValue:
			if (ListValue == null)
			{
				ListValue = new ListValue();
			}
			ListValue.MergeFrom(other.ListValue);
			break;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream input)
	{
		input.ReadRawMessage(this);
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
				kind_ = input.ReadEnum();
				kindCase_ = KindOneofCase.NullValue;
				break;
			case 17u:
				NumberValue = input.ReadDouble();
				break;
			case 26u:
				StringValue = input.ReadString();
				break;
			case 32u:
				BoolValue = input.ReadBool();
				break;
			case 42u:
			{
				Struct obj = new Struct();
				if (kindCase_ == KindOneofCase.StructValue)
				{
					obj.MergeFrom(StructValue);
				}
				input.ReadMessage(obj);
				StructValue = obj;
				break;
			}
			case 50u:
			{
				ListValue listValue = new ListValue();
				if (kindCase_ == KindOneofCase.ListValue)
				{
					listValue.MergeFrom(ListValue);
				}
				input.ReadMessage(listValue);
				ListValue = listValue;
				break;
			}
			}
		}
	}

	public static Value ForString(string value)
	{
		ProtoPreconditions.CheckNotNull(value, "value");
		return new Value
		{
			StringValue = value
		};
	}

	public static Value ForNumber(double value)
	{
		return new Value
		{
			NumberValue = value
		};
	}

	public static Value ForBool(bool value)
	{
		return new Value
		{
			BoolValue = value
		};
	}

	public static Value ForNull()
	{
		return new Value
		{
			NullValue = NullValue.NullValue
		};
	}

	public static Value ForList(params Value[] values)
	{
		ProtoPreconditions.CheckNotNull(values, "values");
		return new Value
		{
			ListValue = new ListValue
			{
				Values = { (IEnumerable<Value>)values }
			}
		};
	}

	public static Value ForStruct(Struct value)
	{
		ProtoPreconditions.CheckNotNull(value, "value");
		return new Value
		{
			StructValue = value
		};
	}
}
