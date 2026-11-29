using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DangoMonopolyPropertyData : IMessage<DangoMonopolyPropertyData>, IMessage, IEquatable<DangoMonopolyPropertyData>, IDeepCloneable<DangoMonopolyPropertyData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PropertyIdFieldNumber = 1;

	private int propertyId_;

	public const int PropertyDataFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_propertyData_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> propertyData_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PropertyId
	{
		get
		{
			return propertyId_;
		}
		set
		{
			propertyId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> PropertyData => propertyData_;

	public static DangoMonopolyPropertyData Create()
	{
		return new DangoMonopolyPropertyData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoMonopolyPropertyData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoMonopolyPropertyData(DangoMonopolyPropertyData other)
		: this()
	{
		propertyId_ = other.propertyId_;
		propertyData_ = other.propertyData_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoMonopolyPropertyData Clone()
	{
		return new DangoMonopolyPropertyData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DangoMonopolyPropertyData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DangoMonopolyPropertyData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PropertyId != other.PropertyId)
		{
			return false;
		}
		if (!propertyData_.Equals(other.propertyData_))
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
		if (PropertyId != 0)
		{
			num ^= PropertyId.GetHashCode();
		}
		num ^= ((object)propertyData_).GetHashCode();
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
		if (PropertyId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(PropertyId);
		}
		propertyData_.WriteTo(ref output, _repeated_propertyData_codec);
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
		if (PropertyId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PropertyId);
		}
		num += propertyData_.CalculateSize(_repeated_propertyData_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DangoMonopolyPropertyData other)
	{
		if (other != null)
		{
			if (other.PropertyId != 0)
			{
				PropertyId = other.PropertyId;
			}
			propertyData_.Add((IEnumerable<int>)other.propertyData_);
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
				PropertyId = input.ReadInt32();
				break;
			case 16u:
			case 18u:
				propertyData_.AddEntriesFrom(ref input, _repeated_propertyData_codec);
				break;
			}
		}
	}
}
