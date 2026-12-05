using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class GiantResponsePlayAnimationPb : IMessage<GiantResponsePlayAnimationPb>, IMessage, IEquatable<GiantResponsePlayAnimationPb>, IDeepCloneable<GiantResponsePlayAnimationPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int GiantAnimationIdFieldNumber = 1;

	private int giantAnimationId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GiantAnimationId
	{
		get
		{
			return giantAnimationId_;
		}
		set
		{
			giantAnimationId_ = value;
		}
	}

	public static GiantResponsePlayAnimationPb Create()
	{
		return new GiantResponsePlayAnimationPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GiantResponsePlayAnimationPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GiantResponsePlayAnimationPb(GiantResponsePlayAnimationPb other)
		: this()
	{
		giantAnimationId_ = other.giantAnimationId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GiantResponsePlayAnimationPb Clone()
	{
		return new GiantResponsePlayAnimationPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GiantResponsePlayAnimationPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GiantResponsePlayAnimationPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (GiantAnimationId != other.GiantAnimationId)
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
		if (GiantAnimationId != 0)
		{
			num ^= GiantAnimationId.GetHashCode();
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
		if (GiantAnimationId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(GiantAnimationId);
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
		if (GiantAnimationId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GiantAnimationId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GiantResponsePlayAnimationPb other)
	{
		if (other != null)
		{
			if (other.GiantAnimationId != 0)
			{
				GiantAnimationId = other.GiantAnimationId;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				GiantAnimationId = input.ReadInt32();
			}
		}
	}
}
