using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FrontAxleTrackingSplineMovePb : IMessage<FrontAxleTrackingSplineMovePb>, IMessage, IEquatable<FrontAxleTrackingSplineMovePb>, IDeepCloneable<FrontAxleTrackingSplineMovePb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityAxisLengthFieldNumber = 1;

	private float entityAxisLength_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float EntityAxisLength
	{
		get
		{
			return entityAxisLength_;
		}
		set
		{
			entityAxisLength_ = value;
		}
	}

	public static FrontAxleTrackingSplineMovePb Create()
	{
		return new FrontAxleTrackingSplineMovePb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FrontAxleTrackingSplineMovePb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FrontAxleTrackingSplineMovePb(FrontAxleTrackingSplineMovePb other)
		: this()
	{
		entityAxisLength_ = other.entityAxisLength_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FrontAxleTrackingSplineMovePb Clone()
	{
		return new FrontAxleTrackingSplineMovePb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FrontAxleTrackingSplineMovePb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FrontAxleTrackingSplineMovePb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(EntityAxisLength, other.EntityAxisLength))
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
		if (EntityAxisLength != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(EntityAxisLength);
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
		if (EntityAxisLength != 0f)
		{
			output.WriteRawTag((byte)13);
			output.WriteFloat(EntityAxisLength);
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
		if (EntityAxisLength != 0f)
		{
			num += 5;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FrontAxleTrackingSplineMovePb other)
	{
		if (other != null)
		{
			if (other.EntityAxisLength != 0f)
			{
				EntityAxisLength = other.EntityAxisLength;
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
			if (num != 13)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				EntityAxisLength = input.ReadFloat();
			}
		}
	}
}
