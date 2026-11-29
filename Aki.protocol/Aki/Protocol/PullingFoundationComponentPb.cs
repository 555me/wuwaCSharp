using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PullingFoundationComponentPb : IMessage<PullingFoundationComponentPb>, IMessage, IEquatable<PullingFoundationComponentPb>, IDeepCloneable<PullingFoundationComponentPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RelationIdFieldNumber = 1;

	private int relationId_;

	public const int MatchIndexFieldNumber = 2;

	private int matchIndex_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RelationId
	{
		get
		{
			return relationId_;
		}
		set
		{
			relationId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MatchIndex
	{
		get
		{
			return matchIndex_;
		}
		set
		{
			matchIndex_ = value;
		}
	}

	public static PullingFoundationComponentPb Create()
	{
		return new PullingFoundationComponentPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PullingFoundationComponentPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PullingFoundationComponentPb(PullingFoundationComponentPb other)
		: this()
	{
		relationId_ = other.relationId_;
		matchIndex_ = other.matchIndex_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PullingFoundationComponentPb Clone()
	{
		return new PullingFoundationComponentPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PullingFoundationComponentPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PullingFoundationComponentPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RelationId != other.RelationId)
		{
			return false;
		}
		if (MatchIndex != other.MatchIndex)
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
		if (RelationId != 0)
		{
			num ^= RelationId.GetHashCode();
		}
		if (MatchIndex != 0)
		{
			num ^= MatchIndex.GetHashCode();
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
		if (RelationId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(RelationId);
		}
		if (MatchIndex != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(MatchIndex);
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
		if (RelationId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RelationId);
		}
		if (MatchIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MatchIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PullingFoundationComponentPb other)
	{
		if (other != null)
		{
			if (other.RelationId != 0)
			{
				RelationId = other.RelationId;
			}
			if (other.MatchIndex != 0)
			{
				MatchIndex = other.MatchIndex;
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
				RelationId = input.ReadInt32();
				break;
			case 16u:
				MatchIndex = input.ReadInt32();
				break;
			}
		}
	}
}
