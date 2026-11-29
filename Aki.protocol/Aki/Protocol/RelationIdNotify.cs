using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RelationIdNotify)]
public sealed class RelationIdNotify : IMessage<RelationIdNotify>, IMessage, IEquatable<RelationIdNotify>, IDeepCloneable<RelationIdNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityConfigIdFieldNumber = 13;

	private int entityConfigId_;

	public const int RelationIdFieldNumber = 7;

	private int relationId_;

	public const int IstIdFieldNumber = 14;

	private int istId_;

	public const int MatchIndexFieldNumber = 3;

	private int matchIndex_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EntityConfigId
	{
		get
		{
			return entityConfigId_;
		}
		set
		{
			entityConfigId_ = value;
		}
	}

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
	public int IstId
	{
		get
		{
			return istId_;
		}
		set
		{
			istId_ = value;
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

	public static RelationIdNotify Create()
	{
		return new RelationIdNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RelationIdNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RelationIdNotify(RelationIdNotify other)
		: this()
	{
		entityConfigId_ = other.entityConfigId_;
		relationId_ = other.relationId_;
		istId_ = other.istId_;
		matchIndex_ = other.matchIndex_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RelationIdNotify Clone()
	{
		return new RelationIdNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RelationIdNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RelationIdNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (EntityConfigId != other.EntityConfigId)
		{
			return false;
		}
		if (RelationId != other.RelationId)
		{
			return false;
		}
		if (IstId != other.IstId)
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
		if (EntityConfigId != 0)
		{
			num ^= EntityConfigId.GetHashCode();
		}
		if (RelationId != 0)
		{
			num ^= RelationId.GetHashCode();
		}
		if (IstId != 0)
		{
			num ^= IstId.GetHashCode();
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
		if (MatchIndex != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(MatchIndex);
		}
		if (RelationId != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(RelationId);
		}
		if (EntityConfigId != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(EntityConfigId);
		}
		if (IstId != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(IstId);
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
		if (EntityConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntityConfigId);
		}
		if (RelationId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RelationId);
		}
		if (IstId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IstId);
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
	public void MergeFrom(RelationIdNotify other)
	{
		if (other != null)
		{
			if (other.EntityConfigId != 0)
			{
				EntityConfigId = other.EntityConfigId;
			}
			if (other.RelationId != 0)
			{
				RelationId = other.RelationId;
			}
			if (other.IstId != 0)
			{
				IstId = other.IstId;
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
			case 24u:
				MatchIndex = input.ReadInt32();
				break;
			case 56u:
				RelationId = input.ReadInt32();
				break;
			case 104u:
				EntityConfigId = input.ReadInt32();
				break;
			case 112u:
				IstId = input.ReadInt32();
				break;
			}
		}
	}
}
