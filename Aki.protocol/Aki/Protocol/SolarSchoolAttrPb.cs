using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SolarSchoolAttrPb : IMessage<SolarSchoolAttrPb>, IMessage, IEquatable<SolarSchoolAttrPb>, IDeepCloneable<SolarSchoolAttrPb>, IBufferMessage
{
	private static readonly MessageParser<SolarSchoolAttrPb> _parser = new MessageParser<SolarSchoolAttrPb>((Func<SolarSchoolAttrPb>)(() => new SolarSchoolAttrPb()));

	private UnknownFieldSet _unknownFields;

	public const int AttrTypeFieldNumber = 1;

	private SolarSchoolAttrType attrType_;

	public const int ValueFieldNumber = 2;

	private int value_;

	public const int ImportantFieldNumber = 3;

	private bool important_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SolarSchoolAttrPb> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolAttrType AttrType
	{
		get
		{
			return attrType_;
		}
		set
		{
			attrType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Value
	{
		get
		{
			return value_;
		}
		set
		{
			value_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Important
	{
		get
		{
			return important_;
		}
		set
		{
			important_ = value;
		}
	}

	public static SolarSchoolAttrPb Create()
	{
		return new SolarSchoolAttrPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolAttrPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolAttrPb(SolarSchoolAttrPb other)
		: this()
	{
		attrType_ = other.attrType_;
		value_ = other.value_;
		important_ = other.important_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolAttrPb Clone()
	{
		return new SolarSchoolAttrPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SolarSchoolAttrPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SolarSchoolAttrPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (AttrType != other.AttrType)
		{
			return false;
		}
		if (Value != other.Value)
		{
			return false;
		}
		if (Important != other.Important)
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
		if (AttrType != SolarSchoolAttrType.SolarSchoolAttrUnknown)
		{
			num ^= AttrType.GetHashCode();
		}
		if (Value != 0)
		{
			num ^= Value.GetHashCode();
		}
		if (Important)
		{
			num ^= Important.GetHashCode();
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
		if (AttrType != SolarSchoolAttrType.SolarSchoolAttrUnknown)
		{
			output.WriteRawTag((byte)8);
			output.WriteEnum((int)AttrType);
		}
		if (Value != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Value);
		}
		if (Important)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(Important);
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
		if (AttrType != SolarSchoolAttrType.SolarSchoolAttrUnknown)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)AttrType);
		}
		if (Value != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Value);
		}
		if (Important)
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
	public void MergeFrom(SolarSchoolAttrPb other)
	{
		if (other != null)
		{
			if (other.AttrType != SolarSchoolAttrType.SolarSchoolAttrUnknown)
			{
				AttrType = other.AttrType;
			}
			if (other.Value != 0)
			{
				Value = other.Value;
			}
			if (other.Important)
			{
				Important = other.Important;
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
				AttrType = (SolarSchoolAttrType)input.ReadEnum();
				break;
			case 16u:
				Value = input.ReadInt32();
				break;
			case 24u:
				Important = input.ReadBool();
				break;
			}
		}
	}
}
