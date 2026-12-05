using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class BlackboardParam : IMessage<BlackboardParam>, IMessage, IEquatable<BlackboardParam>, IDeepCloneable<BlackboardParam>, IBufferMessage
{
	public enum ValueOneofCase
	{
		None = 0,
		IntValue = 3,
		IntValues = 4,
		LongValue = 5,
		LongValues = 6,
		BooleanValue = 7,
		StringValue = 8,
		StringValues = 9,
		FloatValue = 10,
		FloatValues = 11,
		VectorValue = 12,
		VectorValues = 13,
		RotatorValue = 14,
		RotatorValues = 15
	}

	private static readonly MessageParser<BlackboardParam> _parser = new MessageParser<BlackboardParam>((Func<BlackboardParam>)(() => new BlackboardParam()));

	private UnknownFieldSet _unknownFields;

	public const int KeyFieldNumber = 1;

	private string key_ = "";

	public const int TypeFieldNumber = 2;

	private BlackboardParamType type_;

	public const int IntValueFieldNumber = 3;

	public const int IntValuesFieldNumber = 4;

	public const int LongValueFieldNumber = 5;

	public const int LongValuesFieldNumber = 6;

	public const int BooleanValueFieldNumber = 7;

	public const int StringValueFieldNumber = 8;

	public const int StringValuesFieldNumber = 9;

	public const int FloatValueFieldNumber = 10;

	public const int FloatValuesFieldNumber = 11;

	public const int VectorValueFieldNumber = 12;

	public const int VectorValuesFieldNumber = 13;

	public const int RotatorValueFieldNumber = 14;

	public const int RotatorValuesFieldNumber = 15;

	private object value_;

	private ValueOneofCase valueCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BlackboardParam> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Key
	{
		get
		{
			return key_;
		}
		set
		{
			key_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BlackboardParamType Type
	{
		get
		{
			return type_;
		}
		set
		{
			type_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int IntValue
	{
		get
		{
			if (!HasIntValue)
			{
				return 0;
			}
			return (int)value_;
		}
		set
		{
			value_ = value;
			valueCase_ = ValueOneofCase.IntValue;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasIntValue => valueCase_ == ValueOneofCase.IntValue;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IntArrayBlackboard IntValues
	{
		get
		{
			if (valueCase_ != ValueOneofCase.IntValues)
			{
				return null;
			}
			return (IntArrayBlackboard)value_;
		}
		set
		{
			value_ = value;
			valueCase_ = ((value != null) ? ValueOneofCase.IntValues : ValueOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long LongValue
	{
		get
		{
			if (!HasLongValue)
			{
				return 0L;
			}
			return (long)value_;
		}
		set
		{
			value_ = value;
			valueCase_ = ValueOneofCase.LongValue;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLongValue => valueCase_ == ValueOneofCase.LongValue;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LongArrayBlackboard LongValues
	{
		get
		{
			if (valueCase_ != ValueOneofCase.LongValues)
			{
				return null;
			}
			return (LongArrayBlackboard)value_;
		}
		set
		{
			value_ = value;
			valueCase_ = ((value != null) ? ValueOneofCase.LongValues : ValueOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool BooleanValue
	{
		get
		{
			if (!HasBooleanValue)
			{
				return false;
			}
			return (bool)value_;
		}
		set
		{
			value_ = value;
			valueCase_ = ValueOneofCase.BooleanValue;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasBooleanValue => valueCase_ == ValueOneofCase.BooleanValue;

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
	public StringArrayBlackboard StringValues
	{
		get
		{
			if (valueCase_ != ValueOneofCase.StringValues)
			{
				return null;
			}
			return (StringArrayBlackboard)value_;
		}
		set
		{
			value_ = value;
			valueCase_ = ((value != null) ? ValueOneofCase.StringValues : ValueOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float FloatValue
	{
		get
		{
			if (!HasFloatValue)
			{
				return 0f;
			}
			return (float)value_;
		}
		set
		{
			value_ = value;
			valueCase_ = ValueOneofCase.FloatValue;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFloatValue => valueCase_ == ValueOneofCase.FloatValue;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloatArrayBlackboard FloatValues
	{
		get
		{
			if (valueCase_ != ValueOneofCase.FloatValues)
			{
				return null;
			}
			return (FloatArrayBlackboard)value_;
		}
		set
		{
			value_ = value;
			valueCase_ = ((value != null) ? ValueOneofCase.FloatValues : ValueOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector VectorValue
	{
		get
		{
			if (valueCase_ != ValueOneofCase.VectorValue)
			{
				return null;
			}
			return (Vector)value_;
		}
		set
		{
			value_ = value;
			valueCase_ = ((value != null) ? ValueOneofCase.VectorValue : ValueOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VectorArrayBlackboard VectorValues
	{
		get
		{
			if (valueCase_ != ValueOneofCase.VectorValues)
			{
				return null;
			}
			return (VectorArrayBlackboard)value_;
		}
		set
		{
			value_ = value;
			valueCase_ = ((value != null) ? ValueOneofCase.VectorValues : ValueOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Rotator RotatorValue
	{
		get
		{
			if (valueCase_ != ValueOneofCase.RotatorValue)
			{
				return null;
			}
			return (Rotator)value_;
		}
		set
		{
			value_ = value;
			valueCase_ = ((value != null) ? ValueOneofCase.RotatorValue : ValueOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RotatorArrayBlackboard RotatorValues
	{
		get
		{
			if (valueCase_ != ValueOneofCase.RotatorValues)
			{
				return null;
			}
			return (RotatorArrayBlackboard)value_;
		}
		set
		{
			value_ = value;
			valueCase_ = ((value != null) ? ValueOneofCase.RotatorValues : ValueOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ValueOneofCase ValueCase => valueCase_;

	public static BlackboardParam Create()
	{
		return new BlackboardParam();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BlackboardParam()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BlackboardParam(BlackboardParam other)
		: this()
	{
		key_ = other.key_;
		type_ = other.type_;
		switch (other.ValueCase)
		{
		case ValueOneofCase.IntValue:
			IntValue = other.IntValue;
			break;
		case ValueOneofCase.IntValues:
			IntValues = other.IntValues.Clone();
			break;
		case ValueOneofCase.LongValue:
			LongValue = other.LongValue;
			break;
		case ValueOneofCase.LongValues:
			LongValues = other.LongValues.Clone();
			break;
		case ValueOneofCase.BooleanValue:
			BooleanValue = other.BooleanValue;
			break;
		case ValueOneofCase.StringValue:
			StringValue = other.StringValue;
			break;
		case ValueOneofCase.StringValues:
			StringValues = other.StringValues.Clone();
			break;
		case ValueOneofCase.FloatValue:
			FloatValue = other.FloatValue;
			break;
		case ValueOneofCase.FloatValues:
			FloatValues = other.FloatValues.Clone();
			break;
		case ValueOneofCase.VectorValue:
			VectorValue = other.VectorValue.Clone();
			break;
		case ValueOneofCase.VectorValues:
			VectorValues = other.VectorValues.Clone();
			break;
		case ValueOneofCase.RotatorValue:
			RotatorValue = other.RotatorValue.Clone();
			break;
		case ValueOneofCase.RotatorValues:
			RotatorValues = other.RotatorValues.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BlackboardParam Clone()
	{
		return new BlackboardParam(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearIntValue()
	{
		if (HasIntValue)
		{
			ClearValue();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLongValue()
	{
		if (HasLongValue)
		{
			ClearValue();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearBooleanValue()
	{
		if (HasBooleanValue)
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
	public void ClearFloatValue()
	{
		if (HasFloatValue)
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
		return Equals(other as BlackboardParam);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BlackboardParam other)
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
		if (Type != other.Type)
		{
			return false;
		}
		if (IntValue != other.IntValue)
		{
			return false;
		}
		if (!object.Equals(IntValues, other.IntValues))
		{
			return false;
		}
		if (LongValue != other.LongValue)
		{
			return false;
		}
		if (!object.Equals(LongValues, other.LongValues))
		{
			return false;
		}
		if (BooleanValue != other.BooleanValue)
		{
			return false;
		}
		if (StringValue != other.StringValue)
		{
			return false;
		}
		if (!object.Equals(StringValues, other.StringValues))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(FloatValue, other.FloatValue))
		{
			return false;
		}
		if (!object.Equals(FloatValues, other.FloatValues))
		{
			return false;
		}
		if (!object.Equals(VectorValue, other.VectorValue))
		{
			return false;
		}
		if (!object.Equals(VectorValues, other.VectorValues))
		{
			return false;
		}
		if (!object.Equals(RotatorValue, other.RotatorValue))
		{
			return false;
		}
		if (!object.Equals(RotatorValues, other.RotatorValues))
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
		if (Key.Length != 0)
		{
			num ^= Key.GetHashCode();
		}
		if (Type != BlackboardParamType.None)
		{
			num ^= Type.GetHashCode();
		}
		if (HasIntValue)
		{
			num ^= IntValue.GetHashCode();
		}
		if (valueCase_ == ValueOneofCase.IntValues)
		{
			num ^= IntValues.GetHashCode();
		}
		if (HasLongValue)
		{
			num ^= LongValue.GetHashCode();
		}
		if (valueCase_ == ValueOneofCase.LongValues)
		{
			num ^= LongValues.GetHashCode();
		}
		if (HasBooleanValue)
		{
			num ^= BooleanValue.GetHashCode();
		}
		if (HasStringValue)
		{
			num ^= StringValue.GetHashCode();
		}
		if (valueCase_ == ValueOneofCase.StringValues)
		{
			num ^= StringValues.GetHashCode();
		}
		if (HasFloatValue)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(FloatValue);
		}
		if (valueCase_ == ValueOneofCase.FloatValues)
		{
			num ^= FloatValues.GetHashCode();
		}
		if (valueCase_ == ValueOneofCase.VectorValue)
		{
			num ^= VectorValue.GetHashCode();
		}
		if (valueCase_ == ValueOneofCase.VectorValues)
		{
			num ^= VectorValues.GetHashCode();
		}
		if (valueCase_ == ValueOneofCase.RotatorValue)
		{
			num ^= RotatorValue.GetHashCode();
		}
		if (valueCase_ == ValueOneofCase.RotatorValues)
		{
			num ^= RotatorValues.GetHashCode();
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
		if (Key.Length != 0)
		{
			output.WriteRawTag((byte)10);
			output.WriteString(Key);
		}
		if (Type != BlackboardParamType.None)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)Type);
		}
		if (HasIntValue)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(IntValue);
		}
		if (valueCase_ == ValueOneofCase.IntValues)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)IntValues);
		}
		if (HasLongValue)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt64(LongValue);
		}
		if (valueCase_ == ValueOneofCase.LongValues)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)LongValues);
		}
		if (HasBooleanValue)
		{
			output.WriteRawTag((byte)56);
			output.WriteBool(BooleanValue);
		}
		if (HasStringValue)
		{
			output.WriteRawTag((byte)66);
			output.WriteString(StringValue);
		}
		if (valueCase_ == ValueOneofCase.StringValues)
		{
			output.WriteRawTag((byte)74);
			output.WriteMessage((IMessage)(object)StringValues);
		}
		if (HasFloatValue)
		{
			output.WriteRawTag((byte)85);
			output.WriteFloat(FloatValue);
		}
		if (valueCase_ == ValueOneofCase.FloatValues)
		{
			output.WriteRawTag((byte)90);
			output.WriteMessage((IMessage)(object)FloatValues);
		}
		if (valueCase_ == ValueOneofCase.VectorValue)
		{
			output.WriteRawTag((byte)98);
			output.WriteMessage((IMessage)(object)VectorValue);
		}
		if (valueCase_ == ValueOneofCase.VectorValues)
		{
			output.WriteRawTag((byte)106);
			output.WriteMessage((IMessage)(object)VectorValues);
		}
		if (valueCase_ == ValueOneofCase.RotatorValue)
		{
			output.WriteRawTag((byte)114);
			output.WriteMessage((IMessage)(object)RotatorValue);
		}
		if (valueCase_ == ValueOneofCase.RotatorValues)
		{
			output.WriteRawTag((byte)122);
			output.WriteMessage((IMessage)(object)RotatorValues);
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
		if (Key.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Key);
		}
		if (Type != BlackboardParamType.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (HasIntValue)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IntValue);
		}
		if (valueCase_ == ValueOneofCase.IntValues)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)IntValues);
		}
		if (HasLongValue)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LongValue);
		}
		if (valueCase_ == ValueOneofCase.LongValues)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)LongValues);
		}
		if (HasBooleanValue)
		{
			num += 2;
		}
		if (HasStringValue)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(StringValue);
		}
		if (valueCase_ == ValueOneofCase.StringValues)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)StringValues);
		}
		if (HasFloatValue)
		{
			num += 5;
		}
		if (valueCase_ == ValueOneofCase.FloatValues)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FloatValues);
		}
		if (valueCase_ == ValueOneofCase.VectorValue)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)VectorValue);
		}
		if (valueCase_ == ValueOneofCase.VectorValues)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)VectorValues);
		}
		if (valueCase_ == ValueOneofCase.RotatorValue)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RotatorValue);
		}
		if (valueCase_ == ValueOneofCase.RotatorValues)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RotatorValues);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BlackboardParam other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Key.Length != 0)
		{
			Key = other.Key;
		}
		if (other.Type != BlackboardParamType.None)
		{
			Type = other.Type;
		}
		switch (other.ValueCase)
		{
		case ValueOneofCase.IntValue:
			IntValue = other.IntValue;
			break;
		case ValueOneofCase.IntValues:
			if (IntValues == null)
			{
				IntValues = new IntArrayBlackboard();
			}
			IntValues.MergeFrom(other.IntValues);
			break;
		case ValueOneofCase.LongValue:
			LongValue = other.LongValue;
			break;
		case ValueOneofCase.LongValues:
			if (LongValues == null)
			{
				LongValues = new LongArrayBlackboard();
			}
			LongValues.MergeFrom(other.LongValues);
			break;
		case ValueOneofCase.BooleanValue:
			BooleanValue = other.BooleanValue;
			break;
		case ValueOneofCase.StringValue:
			StringValue = other.StringValue;
			break;
		case ValueOneofCase.StringValues:
			if (StringValues == null)
			{
				StringValues = new StringArrayBlackboard();
			}
			StringValues.MergeFrom(other.StringValues);
			break;
		case ValueOneofCase.FloatValue:
			FloatValue = other.FloatValue;
			break;
		case ValueOneofCase.FloatValues:
			if (FloatValues == null)
			{
				FloatValues = new FloatArrayBlackboard();
			}
			FloatValues.MergeFrom(other.FloatValues);
			break;
		case ValueOneofCase.VectorValue:
			if (VectorValue == null)
			{
				VectorValue = new Vector();
			}
			VectorValue.MergeFrom(other.VectorValue);
			break;
		case ValueOneofCase.VectorValues:
			if (VectorValues == null)
			{
				VectorValues = new VectorArrayBlackboard();
			}
			VectorValues.MergeFrom(other.VectorValues);
			break;
		case ValueOneofCase.RotatorValue:
			if (RotatorValue == null)
			{
				RotatorValue = new Rotator();
			}
			RotatorValue.MergeFrom(other.RotatorValue);
			break;
		case ValueOneofCase.RotatorValues:
			if (RotatorValues == null)
			{
				RotatorValues = new RotatorArrayBlackboard();
			}
			RotatorValues.MergeFrom(other.RotatorValues);
			break;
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 10u:
				Key = input.ReadString();
				break;
			case 16u:
				Type = (BlackboardParamType)input.ReadEnum();
				break;
			case 24u:
				IntValue = input.ReadInt32();
				break;
			case 34u:
			{
				IntArrayBlackboard intArrayBlackboard = new IntArrayBlackboard();
				if (valueCase_ == ValueOneofCase.IntValues)
				{
					intArrayBlackboard.MergeFrom(IntValues);
				}
				input.ReadMessage((IMessage)(object)intArrayBlackboard);
				IntValues = intArrayBlackboard;
				break;
			}
			case 40u:
				LongValue = input.ReadInt64();
				break;
			case 50u:
			{
				LongArrayBlackboard longArrayBlackboard = new LongArrayBlackboard();
				if (valueCase_ == ValueOneofCase.LongValues)
				{
					longArrayBlackboard.MergeFrom(LongValues);
				}
				input.ReadMessage((IMessage)(object)longArrayBlackboard);
				LongValues = longArrayBlackboard;
				break;
			}
			case 56u:
				BooleanValue = input.ReadBool();
				break;
			case 66u:
				StringValue = input.ReadString();
				break;
			case 74u:
			{
				StringArrayBlackboard stringArrayBlackboard = new StringArrayBlackboard();
				if (valueCase_ == ValueOneofCase.StringValues)
				{
					stringArrayBlackboard.MergeFrom(StringValues);
				}
				input.ReadMessage((IMessage)(object)stringArrayBlackboard);
				StringValues = stringArrayBlackboard;
				break;
			}
			case 85u:
				FloatValue = input.ReadFloat();
				break;
			case 90u:
			{
				FloatArrayBlackboard floatArrayBlackboard = new FloatArrayBlackboard();
				if (valueCase_ == ValueOneofCase.FloatValues)
				{
					floatArrayBlackboard.MergeFrom(FloatValues);
				}
				input.ReadMessage((IMessage)(object)floatArrayBlackboard);
				FloatValues = floatArrayBlackboard;
				break;
			}
			case 98u:
			{
				Vector vector = new Vector();
				if (valueCase_ == ValueOneofCase.VectorValue)
				{
					vector.MergeFrom(VectorValue);
				}
				input.ReadMessage((IMessage)(object)vector);
				VectorValue = vector;
				break;
			}
			case 106u:
			{
				VectorArrayBlackboard vectorArrayBlackboard = new VectorArrayBlackboard();
				if (valueCase_ == ValueOneofCase.VectorValues)
				{
					vectorArrayBlackboard.MergeFrom(VectorValues);
				}
				input.ReadMessage((IMessage)(object)vectorArrayBlackboard);
				VectorValues = vectorArrayBlackboard;
				break;
			}
			case 114u:
			{
				Rotator rotator = new Rotator();
				if (valueCase_ == ValueOneofCase.RotatorValue)
				{
					rotator.MergeFrom(RotatorValue);
				}
				input.ReadMessage((IMessage)(object)rotator);
				RotatorValue = rotator;
				break;
			}
			case 122u:
			{
				RotatorArrayBlackboard rotatorArrayBlackboard = new RotatorArrayBlackboard();
				if (valueCase_ == ValueOneofCase.RotatorValues)
				{
					rotatorArrayBlackboard.MergeFrom(RotatorValues);
				}
				input.ReadMessage((IMessage)(object)rotatorArrayBlackboard);
				RotatorValues = rotatorArrayBlackboard;
				break;
			}
			}
		}
	}
}
