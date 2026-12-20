using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.DissolveCombineRelationRequest)]
public sealed class DissolveCombineRelationRequest : IMessage<DissolveCombineRelationRequest>, IMessage, IEquatable<DissolveCombineRelationRequest>, IDeepCloneable<DissolveCombineRelationRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityAFieldNumber = 10;

	private long entityA_;

	public const int EntityBFieldNumber = 6;

	private long entityB_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long EntityA
	{
		get
		{
			return entityA_;
		}
		set
		{
			entityA_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long EntityB
	{
		get
		{
			return entityB_;
		}
		set
		{
			entityB_ = value;
		}
	}

	public static DissolveCombineRelationRequest Create()
	{
		return new DissolveCombineRelationRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DissolveCombineRelationRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DissolveCombineRelationRequest(DissolveCombineRelationRequest other)
		: this()
	{
		entityA_ = other.entityA_;
		entityB_ = other.entityB_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DissolveCombineRelationRequest Clone()
	{
		return new DissolveCombineRelationRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DissolveCombineRelationRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DissolveCombineRelationRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (EntityA != other.EntityA)
		{
			return false;
		}
		if (EntityB != other.EntityB)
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
		if (EntityA != 0L)
		{
			num ^= EntityA.GetHashCode();
		}
		if (EntityB != 0L)
		{
			num ^= EntityB.GetHashCode();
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
		if (EntityB != 0L)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt64(EntityB);
		}
		if (EntityA != 0L)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt64(EntityA);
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
		if (EntityA != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EntityA);
		}
		if (EntityB != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EntityB);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DissolveCombineRelationRequest other)
	{
		if (other != null)
		{
			if (other.EntityA != 0L)
			{
				EntityA = other.EntityA;
			}
			if (other.EntityB != 0L)
			{
				EntityB = other.EntityB;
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
			case 48u:
				EntityB = input.ReadInt64();
				break;
			case 80u:
				EntityA = input.ReadInt64();
				break;
			}
		}
	}
}
