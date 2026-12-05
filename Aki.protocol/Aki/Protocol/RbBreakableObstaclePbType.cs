using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RbBreakableObstaclePbType : IMessage<RbBreakableObstaclePbType>, IMessage, IEquatable<RbBreakableObstaclePbType>, IDeepCloneable<RbBreakableObstaclePbType>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int LinkPointsFieldNumber = 1;

	private static readonly FieldCodec<Vector> _repeated_linkPoints_codec = FieldCodec.ForMessage<Vector>(10u, Vector.Parser);

	private readonly RepeatedField<Vector> linkPoints_ = new RepeatedField<Vector>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<Vector> LinkPoints => linkPoints_;

	public static RbBreakableObstaclePbType Create()
	{
		return new RbBreakableObstaclePbType();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RbBreakableObstaclePbType()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RbBreakableObstaclePbType(RbBreakableObstaclePbType other)
		: this()
	{
		linkPoints_ = other.linkPoints_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RbBreakableObstaclePbType Clone()
	{
		return new RbBreakableObstaclePbType(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RbBreakableObstaclePbType);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RbBreakableObstaclePbType other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!linkPoints_.Equals(other.linkPoints_))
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
		num ^= ((object)linkPoints_).GetHashCode();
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
		linkPoints_.WriteTo(ref output, _repeated_linkPoints_codec);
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
		num += linkPoints_.CalculateSize(_repeated_linkPoints_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RbBreakableObstaclePbType other)
	{
		if (other != null)
		{
			linkPoints_.Add((IEnumerable<Vector>)other.linkPoints_);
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				linkPoints_.AddEntriesFrom(ref input, _repeated_linkPoints_codec);
			}
		}
	}
}
