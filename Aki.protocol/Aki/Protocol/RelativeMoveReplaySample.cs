using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RelativeMoveReplaySample : IMessage<RelativeMoveReplaySample>, IMessage, IEquatable<RelativeMoveReplaySample>, IDeepCloneable<RelativeMoveReplaySample>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int BaseMovementEntityIdFieldNumber = 1;

	private long baseMovementEntityId_;

	public const int RelativeLocationFieldNumber = 2;

	private Vector relativeLocation_;

	public const int RelativeRotationFieldNumber = 3;

	private Rotator relativeRotation_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long BaseMovementEntityId
	{
		get
		{
			return baseMovementEntityId_;
		}
		set
		{
			baseMovementEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector RelativeLocation
	{
		get
		{
			return relativeLocation_;
		}
		set
		{
			relativeLocation_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Rotator RelativeRotation
	{
		get
		{
			return relativeRotation_;
		}
		set
		{
			relativeRotation_ = value;
		}
	}

	public static RelativeMoveReplaySample Create()
	{
		return new RelativeMoveReplaySample();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RelativeMoveReplaySample()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RelativeMoveReplaySample(RelativeMoveReplaySample other)
		: this()
	{
		baseMovementEntityId_ = other.baseMovementEntityId_;
		relativeLocation_ = ((other.relativeLocation_ != null) ? other.relativeLocation_.Clone() : null);
		relativeRotation_ = ((other.relativeRotation_ != null) ? other.relativeRotation_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RelativeMoveReplaySample Clone()
	{
		return new RelativeMoveReplaySample(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RelativeMoveReplaySample);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RelativeMoveReplaySample other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (BaseMovementEntityId != other.BaseMovementEntityId)
		{
			return false;
		}
		if (!object.Equals(RelativeLocation, other.RelativeLocation))
		{
			return false;
		}
		if (!object.Equals(RelativeRotation, other.RelativeRotation))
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
		if (BaseMovementEntityId != 0L)
		{
			num ^= BaseMovementEntityId.GetHashCode();
		}
		if (relativeLocation_ != null)
		{
			num ^= RelativeLocation.GetHashCode();
		}
		if (relativeRotation_ != null)
		{
			num ^= RelativeRotation.GetHashCode();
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
		if (BaseMovementEntityId != 0L)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt64(BaseMovementEntityId);
		}
		if (relativeLocation_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)RelativeLocation);
		}
		if (relativeRotation_ != null)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)RelativeRotation);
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
		if (BaseMovementEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BaseMovementEntityId);
		}
		if (relativeLocation_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RelativeLocation);
		}
		if (relativeRotation_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RelativeRotation);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RelativeMoveReplaySample other)
	{
		if (other == null)
		{
			return;
		}
		if (other.BaseMovementEntityId != 0L)
		{
			BaseMovementEntityId = other.BaseMovementEntityId;
		}
		if (other.relativeLocation_ != null)
		{
			if (relativeLocation_ == null)
			{
				RelativeLocation = new Vector();
			}
			RelativeLocation.MergeFrom(other.RelativeLocation);
		}
		if (other.relativeRotation_ != null)
		{
			if (relativeRotation_ == null)
			{
				RelativeRotation = new Rotator();
			}
			RelativeRotation.MergeFrom(other.RelativeRotation);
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
			case 8u:
				BaseMovementEntityId = input.ReadInt64();
				break;
			case 18u:
				if (relativeLocation_ == null)
				{
					RelativeLocation = new Vector();
				}
				input.ReadMessage((IMessage)(object)RelativeLocation);
				break;
			case 26u:
				if (relativeRotation_ == null)
				{
					RelativeRotation = new Rotator();
				}
				input.ReadMessage((IMessage)(object)RelativeRotation);
				break;
			}
		}
	}
}
