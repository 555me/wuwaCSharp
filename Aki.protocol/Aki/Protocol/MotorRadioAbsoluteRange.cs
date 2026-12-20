using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class MotorRadioAbsoluteRange : IMessage<MotorRadioAbsoluteRange>, IMessage, IEquatable<MotorRadioAbsoluteRange>, IDeepCloneable<MotorRadioAbsoluteRange>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CenterFieldNumber = 1;

	private Vector center_;

	public const int SizeFieldNumber = 2;

	private Vector size_;

	public const int RotatorFieldNumber = 3;

	private Vector rotator_;

	public const int ShapeTypeFieldNumber = 4;

	private int shapeType_;

	public const int ExtraRangeFieldNumber = 5;

	private int extraRange_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector Center
	{
		get
		{
			return center_;
		}
		set
		{
			center_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector Size
	{
		get
		{
			return size_;
		}
		set
		{
			size_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector Rotator
	{
		get
		{
			return rotator_;
		}
		set
		{
			rotator_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ShapeType
	{
		get
		{
			return shapeType_;
		}
		set
		{
			shapeType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ExtraRange
	{
		get
		{
			return extraRange_;
		}
		set
		{
			extraRange_ = value;
		}
	}

	public static MotorRadioAbsoluteRange Create()
	{
		return new MotorRadioAbsoluteRange();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorRadioAbsoluteRange()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorRadioAbsoluteRange(MotorRadioAbsoluteRange other)
		: this()
	{
		center_ = ((other.center_ != null) ? other.center_.Clone() : null);
		size_ = ((other.size_ != null) ? other.size_.Clone() : null);
		rotator_ = ((other.rotator_ != null) ? other.rotator_.Clone() : null);
		shapeType_ = other.shapeType_;
		extraRange_ = other.extraRange_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorRadioAbsoluteRange Clone()
	{
		return new MotorRadioAbsoluteRange(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MotorRadioAbsoluteRange);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MotorRadioAbsoluteRange other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(Center, other.Center))
		{
			return false;
		}
		if (!object.Equals(Size, other.Size))
		{
			return false;
		}
		if (!object.Equals(Rotator, other.Rotator))
		{
			return false;
		}
		if (ShapeType != other.ShapeType)
		{
			return false;
		}
		if (ExtraRange != other.ExtraRange)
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
		if (center_ != null)
		{
			num ^= Center.GetHashCode();
		}
		if (size_ != null)
		{
			num ^= Size.GetHashCode();
		}
		if (rotator_ != null)
		{
			num ^= Rotator.GetHashCode();
		}
		if (ShapeType != 0)
		{
			num ^= ShapeType.GetHashCode();
		}
		if (ExtraRange != 0)
		{
			num ^= ExtraRange.GetHashCode();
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
		if (center_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)Center);
		}
		if (size_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)Size);
		}
		if (rotator_ != null)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)Rotator);
		}
		if (ShapeType != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(ShapeType);
		}
		if (ExtraRange != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(ExtraRange);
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
		if (center_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Center);
		}
		if (size_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Size);
		}
		if (rotator_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Rotator);
		}
		if (ShapeType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ShapeType);
		}
		if (ExtraRange != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExtraRange);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MotorRadioAbsoluteRange other)
	{
		if (other == null)
		{
			return;
		}
		if (other.center_ != null)
		{
			if (center_ == null)
			{
				Center = new Vector();
			}
			Center.MergeFrom(other.Center);
		}
		if (other.size_ != null)
		{
			if (size_ == null)
			{
				Size = new Vector();
			}
			Size.MergeFrom(other.Size);
		}
		if (other.rotator_ != null)
		{
			if (rotator_ == null)
			{
				Rotator = new Vector();
			}
			Rotator.MergeFrom(other.Rotator);
		}
		if (other.ShapeType != 0)
		{
			ShapeType = other.ShapeType;
		}
		if (other.ExtraRange != 0)
		{
			ExtraRange = other.ExtraRange;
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
				if (center_ == null)
				{
					Center = new Vector();
				}
				input.ReadMessage((IMessage)(object)Center);
				break;
			case 18u:
				if (size_ == null)
				{
					Size = new Vector();
				}
				input.ReadMessage((IMessage)(object)Size);
				break;
			case 26u:
				if (rotator_ == null)
				{
					Rotator = new Vector();
				}
				input.ReadMessage((IMessage)(object)Rotator);
				break;
			case 32u:
				ShapeType = input.ReadInt32();
				break;
			case 40u:
				ExtraRange = input.ReadInt32();
				break;
			}
		}
	}
}
