using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class AttrChangeSyncDataPb : IMessage<AttrChangeSyncDataPb>, IMessage, IEquatable<AttrChangeSyncDataPb>, IDeepCloneable<AttrChangeSyncDataPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int AttrTypeFieldNumber = 1;

	private SolarSchoolAttrType attrType_;

	public const int DeltaFieldNumber = 2;

	private int delta_;

	public const int AttrCostFieldNumber = 3;

	private int attrCost_;

	public const int AttrAddFieldNumber = 4;

	private int attrAdd_;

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
	public int Delta
	{
		get
		{
			return delta_;
		}
		set
		{
			delta_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AttrCost
	{
		get
		{
			return attrCost_;
		}
		set
		{
			attrCost_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AttrAdd
	{
		get
		{
			return attrAdd_;
		}
		set
		{
			attrAdd_ = value;
		}
	}

	public static AttrChangeSyncDataPb Create()
	{
		return new AttrChangeSyncDataPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AttrChangeSyncDataPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AttrChangeSyncDataPb(AttrChangeSyncDataPb other)
		: this()
	{
		attrType_ = other.attrType_;
		delta_ = other.delta_;
		attrCost_ = other.attrCost_;
		attrAdd_ = other.attrAdd_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AttrChangeSyncDataPb Clone()
	{
		return new AttrChangeSyncDataPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AttrChangeSyncDataPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AttrChangeSyncDataPb other)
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
		if (Delta != other.Delta)
		{
			return false;
		}
		if (AttrCost != other.AttrCost)
		{
			return false;
		}
		if (AttrAdd != other.AttrAdd)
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
		if (Delta != 0)
		{
			num ^= Delta.GetHashCode();
		}
		if (AttrCost != 0)
		{
			num ^= AttrCost.GetHashCode();
		}
		if (AttrAdd != 0)
		{
			num ^= AttrAdd.GetHashCode();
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
		if (Delta != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Delta);
		}
		if (AttrCost != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(AttrCost);
		}
		if (AttrAdd != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(AttrAdd);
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
		if (Delta != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Delta);
		}
		if (AttrCost != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AttrCost);
		}
		if (AttrAdd != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AttrAdd);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AttrChangeSyncDataPb other)
	{
		if (other != null)
		{
			if (other.AttrType != SolarSchoolAttrType.SolarSchoolAttrUnknown)
			{
				AttrType = other.AttrType;
			}
			if (other.Delta != 0)
			{
				Delta = other.Delta;
			}
			if (other.AttrCost != 0)
			{
				AttrCost = other.AttrCost;
			}
			if (other.AttrAdd != 0)
			{
				AttrAdd = other.AttrAdd;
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
				Delta = input.ReadInt32();
				break;
			case 24u:
				AttrCost = input.ReadInt32();
				break;
			case 32u:
				AttrAdd = input.ReadInt32();
				break;
			}
		}
	}
}
