using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PartInformation : IMessage<PartInformation>, IMessage, IEquatable<PartInformation>, IDeepCloneable<PartInformation>, IBufferMessage
{
	private static readonly MessageParser<PartInformation> _parser = new MessageParser<PartInformation>((Func<PartInformation>)(() => new PartInformation()));

	private UnknownFieldSet _unknownFields;

	public const int PartIdFieldNumber = 1;

	private int partId_;

	public const int LifeValueFieldNumber = 2;

	private float lifeValue_;

	public const int LifeMaxFieldNumber = 3;

	private float lifeMax_;

	public const int ActivatedFieldNumber = 4;

	private bool activated_;

	public const int PartTagFieldNumber = 5;

	private int partTag_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PartInformation> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PartId
	{
		get
		{
			return partId_;
		}
		set
		{
			partId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float LifeValue
	{
		get
		{
			return lifeValue_;
		}
		set
		{
			lifeValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float LifeMax
	{
		get
		{
			return lifeMax_;
		}
		set
		{
			lifeMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Activated
	{
		get
		{
			return activated_;
		}
		set
		{
			activated_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PartTag
	{
		get
		{
			return partTag_;
		}
		set
		{
			partTag_ = value;
		}
	}

	public static PartInformation Create()
	{
		return new PartInformation();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PartInformation()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PartInformation(PartInformation other)
		: this()
	{
		partId_ = other.partId_;
		lifeValue_ = other.lifeValue_;
		lifeMax_ = other.lifeMax_;
		activated_ = other.activated_;
		partTag_ = other.partTag_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PartInformation Clone()
	{
		return new PartInformation(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PartInformation);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PartInformation other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PartId != other.PartId)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(LifeValue, other.LifeValue))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(LifeMax, other.LifeMax))
		{
			return false;
		}
		if (Activated != other.Activated)
		{
			return false;
		}
		if (PartTag != other.PartTag)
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
		if (PartId != 0)
		{
			num ^= PartId.GetHashCode();
		}
		if (LifeValue != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(LifeValue);
		}
		if (LifeMax != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(LifeMax);
		}
		if (Activated)
		{
			num ^= Activated.GetHashCode();
		}
		if (PartTag != 0)
		{
			num ^= PartTag.GetHashCode();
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
		if (PartId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(PartId);
		}
		if (LifeValue != 0f)
		{
			output.WriteRawTag((byte)21);
			output.WriteFloat(LifeValue);
		}
		if (LifeMax != 0f)
		{
			output.WriteRawTag((byte)29);
			output.WriteFloat(LifeMax);
		}
		if (Activated)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(Activated);
		}
		if (PartTag != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(PartTag);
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
		if (PartId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PartId);
		}
		if (LifeValue != 0f)
		{
			num += 5;
		}
		if (LifeMax != 0f)
		{
			num += 5;
		}
		if (Activated)
		{
			num += 2;
		}
		if (PartTag != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PartTag);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PartInformation other)
	{
		if (other != null)
		{
			if (other.PartId != 0)
			{
				PartId = other.PartId;
			}
			if (other.LifeValue != 0f)
			{
				LifeValue = other.LifeValue;
			}
			if (other.LifeMax != 0f)
			{
				LifeMax = other.LifeMax;
			}
			if (other.Activated)
			{
				Activated = other.Activated;
			}
			if (other.PartTag != 0)
			{
				PartTag = other.PartTag;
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
				PartId = input.ReadInt32();
				break;
			case 21u:
				LifeValue = input.ReadFloat();
				break;
			case 29u:
				LifeMax = input.ReadFloat();
				break;
			case 32u:
				Activated = input.ReadBool();
				break;
			case 40u:
				PartTag = input.ReadInt32();
				break;
			}
		}
	}
}
